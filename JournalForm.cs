using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Shoes
{
    public partial class JournalForm : Form
    {
        private readonly SqlConnection sqlConnection;

        public JournalForm(SqlConnection conn)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            sqlConnection = conn;
        }

        private void JournalForm_Load(object sender, EventArgs e)
        {
            comboBoxUser.Items.Add("Все пользователи");
            foreach (string user in ActionJournal.LoadUsers(sqlConnection))
            {
                comboBoxUser.Items.Add(user);
            }
            comboBoxUser.SelectedIndex = 0;

            comboBoxOperation.Items.Add("Все операции");
            comboBoxOperation.Items.Add("Добавление");
            comboBoxOperation.Items.Add("Изменение");
            comboBoxOperation.Items.Add("Удаление");
            comboBoxOperation.Items.Add("Отмена");
            comboBoxOperation.Items.Add("Повтор");
            comboBoxOperation.SelectedIndex = 0;

            dateTimePickerFrom.Value = DateTime.Today.AddDays(-30);
            dateTimePickerTo.Value = DateTime.Today;

            LoadJournal();
        }

        private void LoadJournal()
        {
            string user = comboBoxUser.SelectedIndex > 0 ? comboBoxUser.SelectedItem.ToString() : null;
            string operation = comboBoxOperation.SelectedIndex > 0 ? comboBoxOperation.SelectedItem.ToString() : null;

            try
            {
                DataTable table = ActionJournal.Load(sqlConnection, user, operation,
                    dateTimePickerFrom.Value.Date, dateTimePickerTo.Value.Date.AddDays(1));

                dataGridViewJournal.DataSource = table;

                if (dataGridViewJournal.Columns.Contains("Time"))
                    dataGridViewJournal.Columns["Time"].HeaderText = "Время";
                if (dataGridViewJournal.Columns.Contains("User"))
                    dataGridViewJournal.Columns["User"].HeaderText = "Пользователь";
                if (dataGridViewJournal.Columns.Contains("Operation"))
                    dataGridViewJournal.Columns["Operation"].HeaderText = "Операция";
                if (dataGridViewJournal.Columns.Contains("Entity"))
                    dataGridViewJournal.Columns["Entity"].HeaderText = "Объект";
                if (dataGridViewJournal.Columns.Contains("EntityId"))
                    dataGridViewJournal.Columns["EntityId"].HeaderText = "ID";
                if (dataGridViewJournal.Columns.Contains("Details"))
                    dataGridViewJournal.Columns["Details"].HeaderText = "Описание";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить журнал: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonApply_Click(object sender, EventArgs e) => LoadJournal();

        private void buttonBack_Click(object sender, EventArgs e) => Close();
    }
}
