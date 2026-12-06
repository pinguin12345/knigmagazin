using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Shoes
{
    public partial class GuestForm : Form
    {
        private const string CatalogQuery =
            "SELECT p.id, p.SKU, p.[Name], p.[Description], p.Photo, p.Price, p.Discount, p.Stock, p.Unit, " +
            "c.[Name] AS Category, m.[Name] AS Manufacturer, s.[Name] AS Supplier " +
            "FROM Product p " +
            "JOIN Category c ON p.CategoryId = c.id " +
            "JOIN Manufacturer m ON p.ManufacturerId = m.id " +
            "JOIN Supplier s ON p.SupplierId = s.id";

        private readonly SqlConnection sqlConnection;
        private readonly string role;
        private DataTable catalog;

        public GuestForm(SqlConnection conn, string username, string role)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            sqlConnection = conn;
            this.role = role;
            labelWelcome.Text = "Добро пожаловать, " + username;
        }

        private void GuestForm_Load(object sender, EventArgs e)
        {
            ConfigureAccessByRole();
            LoadCatalogFromDatabase();
            InitFilters();
            ApplyFiltersAndRender();
            UpdateHistoryButtons();
        }

        private void ConfigureAccessByRole()
        {
            bool canSearchAndFilter = (role == "Менеджер" || role == "Администратор");
            comboBoxSort.Visible = canSearchAndFilter;
            comboBoxSupplierFilter.Visible = canSearchAndFilter;
            comboBoxAvailabilityFilter.Visible = canSearchAndFilter;
            textBoxSearch.Visible = canSearchAndFilter;
            buttonAddProduct.Visible = (role == "Администратор");
            buttonOrders.Visible = (role == "Менеджер" || role == "Администратор");
            buttonReports.Visible = (role == "Менеджер" || role == "Администратор");
            buttonRating.Visible = (role == "Менеджер" || role == "Администратор");
            buttonUndo.Visible = (role == "Администратор");
            buttonRedo.Visible = (role == "Администратор");
            buttonJournal.Visible = (role == "Администратор");
            buttonSystem.Visible = (role == "Администратор");
        }

        private void UpdateHistoryButtons()
        {
            buttonUndo.Enabled = ActionHistory.CanUndo;
            buttonRedo.Enabled = ActionHistory.CanRedo;
        }

        private void ReloadCatalog()
        {
            LoadCatalogFromDatabase();
            InitFilters();
            ApplyFiltersAndRender();
        }

        private void LoadCatalogFromDatabase()
        {
            catalog = new DataTable();
            using (var adapter = new SqlDataAdapter(CatalogQuery, sqlConnection))
            {
                adapter.Fill(catalog);
            }
        }

        private void InitFilters()
        {
            int sortIndex = comboBoxSort.SelectedIndex;
            comboBoxSort.Items.Clear();
            comboBoxSort.Items.Add("Без сортировки");
            comboBoxSort.Items.Add("Количество: по возрастанию");
            comboBoxSort.Items.Add("Количество: по убыванию");
            comboBoxSort.Items.Add("Скидка: по возрастанию");
            comboBoxSort.Items.Add("Скидка: по убыванию");
            comboBoxSort.SelectedIndex = sortIndex >= 0 ? sortIndex : 0;

            int availabilityIndex = comboBoxAvailabilityFilter.SelectedIndex;
            comboBoxAvailabilityFilter.Items.Clear();
            comboBoxAvailabilityFilter.Items.Add("Все");
            comboBoxAvailabilityFilter.Items.Add("В наличии");
            comboBoxAvailabilityFilter.Items.Add("Нет в наличии");
            comboBoxAvailabilityFilter.SelectedIndex = availabilityIndex >= 0 ? availabilityIndex : 0;

            int supplierIndex = comboBoxSupplierFilter.SelectedIndex;
            comboBoxSupplierFilter.Items.Clear();
            comboBoxSupplierFilter.Items.Add("Все поставщики");
            using (var cmd = new SqlCommand("SELECT [Name] FROM Supplier", sqlConnection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    comboBoxSupplierFilter.Items.Add(reader["Name"].ToString());
                }
            }
            comboBoxSupplierFilter.SelectedIndex = supplierIndex >= 0 && supplierIndex < comboBoxSupplierFilter.Items.Count ? supplierIndex : 0;
        }

        private void ApplyFiltersAndRender()
        {
            if (catalog == null) return;
            var view = new DataView(catalog);
            var conditions = new List<string>();

            if (comboBoxSupplierFilter.SelectedIndex > 0)
            {
                string selectedSupplier = comboBoxSupplierFilter.SelectedItem.ToString().Replace("'", "''");
                conditions.Add($"Supplier = '{selectedSupplier}'");
            }

            if (comboBoxAvailabilityFilter.SelectedIndex == 1)
                conditions.Add("Stock > 0");
            else if (comboBoxAvailabilityFilter.SelectedIndex == 2)
                conditions.Add("Stock = 0");

            string searchText = textBoxSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                string[] words = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in words)
                {
                    string safeWord = word.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
                    conditions.Add($"(Name LIKE '%{safeWord}%' OR Category LIKE '%{safeWord}%' OR Description LIKE '%{safeWord}%' OR Manufacturer LIKE '%{safeWord}%' OR Supplier LIKE '%{safeWord}%' OR Unit LIKE '%{safeWord}%')");
                }
            }

            if (conditions.Count > 0)
                view.RowFilter = string.Join(" AND ", conditions);

            switch (comboBoxSort.SelectedIndex)
            {
                case 1: view.Sort = "Stock ASC"; break;
                case 2: view.Sort = "Stock DESC"; break;
                case 3: view.Sort = "Discount ASC"; break;
                case 4: view.Sort = "Discount DESC"; break;
            }

            flowLayoutPanelProducts.SuspendLayout();
            flowLayoutPanelProducts.Controls.Clear();

            foreach (DataRowView rowView in view)
            {
                DataRow row = rowView.Row;
                var item = new ProductCard(row["SKU"].ToString(), row["id"].ToString());
                double price = Convert.ToDouble(row["Price"]);
                int discount = Convert.ToInt32(row["Discount"]);
                int stock = Convert.ToInt32(row["Stock"]);

                item.SetCategory(row["Category"].ToString());
                item.SetProductName(row["Name"].ToString());
                item.SetDescription(row["Description"].ToString());
                item.SetManufacturer(row["Manufacturer"].ToString());
                item.SetSupplier(row["Supplier"].ToString());
                item.SetUnits(row["Unit"].ToString());
                item.SetQuantity(stock.ToString());
                item.SetDiscount(discount.ToString());
                item.SetImage(row["Photo"].ToString());
                item.ApplyRules(price, discount, stock);
                item.Click += OnCardClick;

                flowLayoutPanelProducts.Controls.Add(item);
            }

            flowLayoutPanelProducts.ResumeLayout();
        }

        private void OnFilterChanged(object sender, EventArgs e) => ApplyFiltersAndRender();

        private void OnCardClick(object sender, EventArgs e)
        {
            if (role != "Администратор") return;
            var clickedCard = (ProductCard)sender;
            using (var form = new ProductEditForm(sqlConnection, clickedCard.GetId()))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    ReloadCatalog();
                    UpdateHistoryButtons();
                }
            }
        }

        private void buttonAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductEditForm(sqlConnection, null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    ReloadCatalog();
                    UpdateHistoryButtons();
                }
            }
        }

        private void buttonOrders_Click(object sender, EventArgs e)
        {
            Hide();
            using (var orderForm = new OrderForm(sqlConnection, role))
            {
                orderForm.ShowDialog();
            }
            ReloadCatalog();
            UpdateHistoryButtons();
            Show();
        }

        private void buttonUndo_Click(object sender, EventArgs e)
        {
            try
            {
                string description = ActionHistory.UndoLast(sqlConnection);
                if (description == null)
                {
                    MessageBox.Show("Нет операций для отмены.", "Отмена", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ReloadCatalog();
                UpdateHistoryButtons();
                MessageBox.Show("Отменена операция: " + description, "Отмена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось отменить операцию: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonRedo_Click(object sender, EventArgs e)
        {
            try
            {
                string description = ActionHistory.RedoLast(sqlConnection);
                if (description == null)
                {
                    MessageBox.Show("Нет операций для повтора.", "Повтор", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ReloadCatalog();
                UpdateHistoryButtons();
                MessageBox.Show("Повторена операция: " + description, "Повтор", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось повторить операцию: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonJournal_Click(object sender, EventArgs e)
        {
            using (var journal = new JournalForm(sqlConnection))
            {
                journal.ShowDialog();
            }
        }

        private void buttonReports_Click(object sender, EventArgs e)
        {
            using (var reports = new ReportForm(sqlConnection))
            {
                reports.ShowDialog();
            }
        }

        private void buttonRating_Click(object sender, EventArgs e)
        {
            using (var rating = new RatingForm(sqlConnection))
            {
                rating.ShowDialog();
            }
        }

        private void buttonSystem_Click(object sender, EventArgs e)
        {
            Hide();
            using (var systemForm = new SystemForm())
            {
                systemForm.ShowDialog();
            }
            Show();
        }
    }
}
