using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Shoes
{
    public partial class LoginForm : Form
    {
        private const int MaxAttempts = 3;
        private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(3);

        private static readonly Dictionary<string, int> FailedAttempts =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, DateTime> LockedUntil =
            new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

        private SqlConnection sqlConnection;

        public LoginForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=(local);Initial Catalog=Shoes;Integrated Security=True";
            try
            {
                sqlConnection = new SqlConnection(connectionString);
                sqlConnection.Open();
                try
                {
                    ActionJournal.EnsureTable(sqlConnection);
                }
                catch (Exception journalEx)
                {
                    MessageBox.Show("Не удалось подготовить журнал действий: " + journalEx.Message, "Журнал", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (checkBoxGuest.Checked)
            {
                labelUsername.Text = "Гость";
                AppSession.CurrentUser = "Гость";
                Hide();
                using (var guestForm = new GuestForm(sqlConnection, "Гость", "Гость"))
                {
                    guestForm.ShowDialog();
                }
                Show();
                return;
            }

            string login = textBoxLogin.Text.Trim();
            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (LockedUntil.TryGetValue(login, out DateTime unlockTime) && unlockTime > DateTime.Now)
            {
                int secondsLeft = Math.Max(1, (int)Math.Ceiling((unlockTime - DateTime.Now).TotalSeconds));
                MessageBox.Show("Вход для этого логина временно заблокирован. Повторите попытку через " + secondsLeft + " с.",
                    "Блокировка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT u.[FullName], r.[Name] AS Role FROM Users u JOIN [Roles] r ON u.RoleId = r.id " +
                           "WHERE u.[Login] = @login AND u.[Password] = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @password), 2)";
            using (var cmd = new SqlCommand(query, sqlConnection))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", textBoxPassword.Text);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        reader.Read();
                        string fullname = reader["FullName"].ToString();
                        string role = reader["Role"].ToString();
                        reader.Close();

                        FailedAttempts.Remove(login);
                        LockedUntil.Remove(login);

                        labelUsername.Text = fullname;
                        AppSession.CurrentUser = fullname;
                        Hide();
                        using (var guestForm = new GuestForm(sqlConnection, fullname, role))
                        {
                            guestForm.ShowDialog();
                        }
                        textBoxPassword.Clear();
                        Show();
                        return;
                    }
                }
            }

            RegisterFailedAttempt(login);
            MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void RegisterFailedAttempt(string login)
        {
            FailedAttempts.TryGetValue(login, out int attempts);
            attempts++;
            if (attempts >= MaxAttempts)
            {
                FailedAttempts.Remove(login);
                LockedUntil[login] = DateTime.Now.Add(LockDuration);
                MessageBox.Show("Превышено число попыток входа. Вход заблокирован на 3 мин.",
                    "Блокировка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                FailedAttempts[login] = attempts;
            }
        }

        private void checkBoxGuest_CheckedChanged(object sender, EventArgs e)
        {
            textBoxLogin.Enabled = !checkBoxGuest.Checked;
            textBoxPassword.Enabled = !checkBoxGuest.Checked;
        }

        private void labelLogin_Click(object sender, EventArgs e)
        {

        }
    }
}
