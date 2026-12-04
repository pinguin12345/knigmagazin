using System;
using System.Windows.Forms;

namespace Shoes
{
    public partial class OrderCard : UserControl
    {
        private readonly string orderId;

        public OrderCard(string id)
        {
            InitializeComponent();
            orderId = id;
            EnableClickForwarding();
        }

        public string GetOrderId() => orderId;

        public void SetOrderData(string code, string status, string address, DateTime orderDate, DateTime deliveryDate)
        {
            labelCode.Text = "Артикул заказа: " + code;
            labelStatus.Text = "Статус заказа: " + status;
            labelAddress.Text = "Адрес пункта выдачи: " + address;
            labelDateOrder.Text = "Дата заказа: " + orderDate.ToString("dd.MM.yyyy");
            labelDateDelivery.Text = "Дата доставки:\n" + deliveryDate.ToString("dd.MM.yyyy");
        }

        private void EnableClickForwarding()
        {
            foreach (Control ctrl in Controls)
            {
                ctrl.Click += (s, e) => OnClick(e);
                foreach (Control sub in ctrl.Controls)
                {
                    sub.Click += (s, e) => OnClick(e);
                }
            }
        }
    }
}
