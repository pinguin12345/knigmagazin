using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace Shoes
{
    public partial class ReportForm : Form
    {
        private readonly SqlConnection sqlConnection;
        private DataTable currentTable;
        private string currentTitle = "Отчёт";

        public ReportForm(SqlConnection conn)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            sqlConnection = conn;
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            comboBoxReport.Items.Add("Остатки и позиции");
            comboBoxReport.Items.Add("Заказы за период");
            comboBoxReport.Items.Add("Пользователи");
            comboBoxReport.Items.Add("Пункты выдачи");
            comboBoxReport.SelectedIndex = 0;

            dateTimePickerFrom.Value = DateTime.Today.AddDays(-30);
            dateTimePickerTo.Value = DateTime.Today;

            BuildReport();
        }

        private void comboBoxReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool periodOnly = comboBoxReport.SelectedIndex == 1;
            dateTimePickerFrom.Enabled = periodOnly;
            dateTimePickerTo.Enabled = periodOnly;
            if (currentTable != null)
                BuildReport();
        }

        private void buttonBuild_Click(object sender, EventArgs e) => BuildReport();

        private void BuildReport()
        {
            try
            {
                DataTable table;
                switch (comboBoxReport.SelectedIndex)
                {
                    case 0:
                        currentTitle = "Остатки и позиции";
                        table = Fill(
                            "SELECT p.SKU AS SKU, p.[Name] AS Name, c.[Name] AS Category, m.[Name] AS Manufacturer, " +
                            "s.[Name] AS Supplier, p.Unit AS Unit, p.Price AS Price, p.Discount AS Discount, p.Stock AS Stock " +
                            "FROM Product p " +
                            "JOIN Category c ON p.CategoryId = c.id " +
                            "JOIN Manufacturer m ON p.ManufacturerId = m.id " +
                            "JOIN Supplier s ON p.SupplierId = s.id " +
                            "ORDER BY p.Stock", null);
                        SetHeaders(table, new[] { "Артикул", "Наименование", "Категория", "Производитель", "Поставщик", "Ед. изм.", "Цена", "Скидка, %", "Остаток" });
                        break;

                    case 1:
                        currentTitle = "Заказы за период";
                        table = Fill(
                            "SELECT o.Code AS Code, os.[Name] AS Status, u.FullName AS Client, pp.[Address] AS Address, " +
                            "o.OrderDate AS OrderDate, o.DeliveryDate AS DeliveryDate " +
                            "FROM Orders o " +
                            "JOIN OrderStatus os ON o.StatusId = os.id " +
                            "JOIN Users u ON o.UserId = u.id " +
                            "JOIN PickupPoint pp ON o.PickupPointId = pp.id " +
                            "WHERE o.OrderDate >= @from AND o.OrderDate <= @to " +
                            "ORDER BY o.OrderDate",
                            cmd =>
                            {
                                cmd.Parameters.AddWithValue("@from", dateTimePickerFrom.Value.Date);
                                cmd.Parameters.AddWithValue("@to", dateTimePickerTo.Value.Date);
                            });
                        SetHeaders(table, new[] { "Номер", "Статус", "Клиент", "Пункт выдачи", "Дата заказа", "Дата доставки" });
                        break;

                    case 2:
                        currentTitle = "Пользователи";
                        table = Fill(
                            "SELECT u.FullName AS FullName, u.[Login] AS Login, r.[Name] AS Role " +
                            "FROM Users u JOIN [Roles] r ON u.RoleId = r.id ORDER BY u.FullName", null);
                        SetHeaders(table, new[] { "ФИО", "Логин", "Роль" });
                        break;

                    default:
                        currentTitle = "Пункты выдачи";
                        table = Fill(
                            "SELECT pp.[Address] AS Address, COUNT(o.id) AS OrdersCount " +
                            "FROM PickupPoint pp LEFT JOIN Orders o ON o.PickupPointId = pp.id " +
                            "GROUP BY pp.[Address] ORDER BY pp.[Address]", null);
                        SetHeaders(table, new[] { "Адрес", "Количество заказов" });
                        break;
                }

                currentTable = table;
                dataGridViewReport.DataSource = table;
                foreach (DataColumn column in table.Columns)
                {
                    if (!string.IsNullOrEmpty(column.Caption) && dataGridViewReport.Columns.Contains(column.ColumnName))
                        dataGridViewReport.Columns[column.ColumnName].HeaderText = column.Caption;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сформировать отчёт: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable Fill(string query, Action<SqlCommand> addParameters)
        {
            var table = new DataTable();
            using (var cmd = new SqlCommand(query, sqlConnection))
            {
                addParameters?.Invoke(cmd);
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        private void SetHeaders(DataTable table, string[] headers)
        {
            for (int i = 0; i < table.Columns.Count && i < headers.Length; i++)
            {
                table.Columns[i].Caption = headers[i];
                if (dataGridViewReport.Columns.Contains(table.Columns[i].ColumnName))
                    dataGridViewReport.Columns[table.Columns[i].ColumnName].HeaderText = headers[i];
            }
        }

        private void buttonExportTxt_Click(object sender, EventArgs e)
        {
            if (!EnsureReport()) return;

            try
            {
                string path = BuildExportPath(".txt");
                var builder = new StringBuilder();

                for (int i = 0; i < currentTable.Columns.Count; i++)
                {
                    if (i > 0) builder.Append('\t');
                    builder.Append(currentTable.Columns[i].Caption);
                }
                builder.AppendLine();

                foreach (DataRow row in currentTable.Rows)
                {
                    for (int i = 0; i < currentTable.Columns.Count; i++)
                    {
                        if (i > 0) builder.Append('\t');
                        builder.Append(FormatValue(row[i]));
                    }
                    builder.AppendLine();
                }

                File.WriteAllText(path, builder.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Отчёт сохранён: " + path, "Выгрузка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выгрузить отчёт: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonExportXml_Click(object sender, EventArgs e)
        {
            if (!EnsureReport()) return;

            try
            {
                string path = BuildExportPath(".xml");
                var settings = new XmlWriterSettings { Indent = true, Encoding = new UTF8Encoding(false) };

                using (var writer = XmlWriter.Create(path, settings))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("Report");
                    writer.WriteAttributeString("title", currentTitle);
                    writer.WriteAttributeString("created", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    foreach (DataRow row in currentTable.Rows)
                    {
                        writer.WriteStartElement("Row");
                        foreach (DataColumn column in currentTable.Columns)
                        {
                            writer.WriteElementString(column.ColumnName, FormatValue(row[column]));
                        }
                        writer.WriteEndElement();
                    }

                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                }

                MessageBox.Show("Отчёт сохранён: " + path, "Выгрузка", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выгрузить отчёт: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool EnsureReport()
        {
            if (currentTable == null || currentTable.Rows.Count == 0)
            {
                MessageBox.Show("Сначала сформируйте отчёт с непустым результатом.", "Выгрузка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private string BuildExportPath(string extension)
        {
            string dir = Path.Combine(Application.StartupPath, "export");
            Directory.CreateDirectory(dir);

            string name = currentTitle + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(invalid, '_');
            }

            return Path.Combine(dir, name + extension);
        }

        private static string FormatValue(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is DateTime date) return date.ToString("dd.MM.yyyy");
            return value.ToString().Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
        }

        private void buttonBack_Click(object sender, EventArgs e) => Close();
    }
}
