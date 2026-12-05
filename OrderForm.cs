using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Shoes
{
    public partial class OrderForm : Form
    {
        private const string OrdersQuery =
            "SELECT o.id, o.Code, o.OrderDate, o.DeliveryDate, os.[Name] AS Status, pp.[Address] AS PickupAddress " +
            "FROM Orders o " +
            "JOIN OrderStatus os ON o.StatusId = os.id " +
            "JOIN PickupPoint pp ON o.PickupPointId = pp.id " +
            "ORDER BY o.id";

        private readonly SqlConnection sqlConnection;
        private readonly string role;

        public OrderForm(SqlConnection conn, string role)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            sqlConnection = conn;
            this.role = role;
            buttonAddOrder.Visible = (role == "Администратор");
        }

        private void OrderForm_Load(object sender, EventArgs e) => LoadOrders();

        private void LoadOrders()
        {
            flowLayoutPanelOrders.SuspendLayout();
            flowLayoutPanelOrders.Controls.Clear();

            using (var cmd = new SqlCommand(OrdersQuery, sqlConnection))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var card = new OrderCard(reader["id"].ToString());
                    card.SetOrderData(
                        reader["Code"].ToString(),
                        reader["Status"].ToString(),
                        reader["PickupAddress"].ToString(),
                        Convert.ToDateTime(reader["OrderDate"]),
                        Convert.ToDateTime(reader["DeliveryDate"])
                    );
                    card.Click += OnOrderCardClick;
                    flowLayoutPanelOrders.Controls.Add(card);
                }
            }

            flowLayoutPanelOrders.ResumeLayout();
        }

        private void OnOrderCardClick(object sender, EventArgs e)
        {
            if (role != "Администратор") return;

            var clicked = (OrderCard)sender;
            using (var form = new OrderEditForm(sqlConnection, clicked.GetOrderId()))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void buttonAddOrder_Click(object sender, EventArgs e)
        {
            using (var form = new OrderEditForm(sqlConnection, null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void buttonBack_Click(object sender, EventArgs e) => Close();
    }
}
