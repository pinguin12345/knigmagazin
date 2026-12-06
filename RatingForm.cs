using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace Shoes
{
    public partial class RatingForm : Form
    {
        private readonly SqlConnection sqlConnection;

        public RatingForm(SqlConnection conn)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            sqlConnection = conn;
            dateTimePickerFrom.Value = DateTime.Today.AddDays(-30);
            dateTimePickerTo.Value = DateTime.Today;
        }

        private List<OrderRecord> LoadOrders(DateTime from, DateTime to)
        {
            List<OrderRecord> orders = new List<OrderRecord>();
            Dictionary<int, OrderRecord> map = new Dictionary<int, OrderRecord>();

            string query =
                "SELECT o.id AS OrderId, o.OrderDate, oi.ProductId, p.SKU AS Sku, p.Name AS ProductName, " +
                "oi.Quantity, p.Price, p.Discount " +
                "FROM Orders o " +
                "JOIN OrderItem oi ON oi.OrderId = o.id " +
                "JOIN Product p ON p.id = oi.ProductId " +
                "WHERE o.OrderDate >= @from AND o.OrderDate <= @to " +
                "ORDER BY o.id";

            using (var command = new SqlCommand(query, sqlConnection))
            {
                command.Parameters.AddWithValue("@from", from.Date);
                command.Parameters.AddWithValue("@to", to.Date);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int orderId = Convert.ToInt32(reader["OrderId"]);
                        OrderRecord order;
                        if (!map.TryGetValue(orderId, out order))
                        {
                            order = new OrderRecord();
                            order.Date = Convert.ToDateTime(reader["OrderDate"]);
                            map.Add(orderId, order);
                            orders.Add(order);
                        }

                        OrderLine line = new OrderLine();
                        line.ProductId = Convert.ToInt32(reader["ProductId"]);
                        line.Sku = reader["Sku"].ToString();
                        line.Name = reader["ProductName"].ToString();
                        line.Quantity = Convert.ToInt64(reader["Quantity"]);
                        line.Price = Convert.ToDecimal(reader["Price"]);
                        line.Discount = Convert.ToInt32(reader["Discount"]);
                        order.Lines.Add(line);
                    }
                }
            }

            return orders;
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            if (dateTimePickerTo.Value.Date < dateTimePickerFrom.Value.Date)
            {
                MessageBox.Show("Дата конца периода не может быть раньше даты начала.", "Период",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                DateTime from = dateTimePickerFrom.Value.Date;
                DateTime to = dateTimePickerTo.Value.Date;

                List<OrderRecord> orders = LoadOrders(from, to);
                Stopwatch watch = Stopwatch.StartNew();
                List<RatingItem> rating = RatingCalculator.Calculate(orders, from, to, (int)numericUpDownN.Value);
                watch.Stop();

                listViewRating.Items.Clear();
                for (int i = 0; i < rating.Count; i++)
                {
                    RatingItem item = rating[i];
                    ListViewItem row = new ListViewItem((i + 1).ToString());
                    row.SubItems.Add(item.Sku);
                    row.SubItems.Add(item.Name);
                    row.SubItems.Add(item.Quantity.ToString());
                    row.SubItems.Add(item.Revenue.ToString("0.00"));
                    listViewRating.Items.Add(row);
                }

                labelCalcTime.Text = "Заказов: " + orders.Count + ", время расчёта: " + watch.ElapsedMilliseconds + " мс";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось рассчитать рейтинг: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void buttonBenchmark_Click(object sender, EventArgs e)
        {
            int[] sizes = { 1000, 10000, 50000, 100000 };
            DateTime from = DateTime.Today.AddDays(-365);
            DateTime to = DateTime.Today;

            try
            {
                Cursor = Cursors.WaitCursor;
                listViewBench.Items.Clear();

                foreach (int size in sizes)
                {
                    List<OrderRecord> data = TestDataGenerator.Generate(size, 5000, 42);
                    Stopwatch watch = Stopwatch.StartNew();
                    List<RatingItem> rating = RatingCalculator.Calculate(data, from, to, 10);
                    watch.Stop();

                    ListViewItem row = new ListViewItem(size.ToString());
                    row.SubItems.Add(watch.ElapsedMilliseconds.ToString());
                    row.SubItems.Add(watch.ElapsedMilliseconds <= 1000 ? "в норме" : "превышение");
                    listViewBench.Items.Add(row);
                    Application.DoEvents();
                }

                labelBenchResult.Text = "Замеры выполнены. Ограничение ТЗ: не более 1000 мс.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось выполнить замеры: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void buttonTests_Click(object sender, EventArgs e)
        {
            List<string> results = RatingTests.Run();
            int passed = 0;
            foreach (string line in results)
            {
                if (line.StartsWith("OK")) passed++;
            }

            textBoxTests.Text = "Пройдено " + passed + " из " + results.Count + Environment.NewLine +
                string.Join(Environment.NewLine, results);
        }
    }
}
