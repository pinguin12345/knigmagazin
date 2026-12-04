using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Shoes
{
    public partial class ProductCard : UserControl
    {
        private const int DiscountHighlightThreshold = 20;
        private const string DiscountHighlightColor = "#66CDAA";
        private const string OutOfStockColor = "#B0E0E6";

        private readonly string sku;
        private readonly string id;

        public ProductCard(string sku, string id)
        {
            InitializeComponent();
            this.sku = sku;
            this.id = id;

            string imgPath = Path.Combine(Application.StartupPath, "resources", "assets", "picture.png");
            if (File.Exists(imgPath))
            {
                shoeImage.Image = Image.FromFile(imgPath);
            }
            labelNewPriceData.Text = "";
            EnableClickForwarding();
        }

        public string GetId() => id;
        public void SetCategory(string data) => labelCategory.Text = data;
        public void SetProductName(string data) => labelProductName.Text = data;
        public void SetPrice(string data) => labelPriceData.Text = data;
        public void SetManufacturer(string data) => labelManufacturerData.Text = data;
        public void SetSupplier(string data) => labelSupplierData.Text = data;
        public void SetUnits(string data) => labelUnitsData.Text = data;
        public void SetQuantity(string data) => labelQuantityData.Text = data;
        public void SetDescription(string data) => labelDescriptionData.Text = data;
        public void SetDiscount(string data) => labelDiscount.Text = data + "%";

        public void SetImage(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename)) return;
            string imgPath = Path.Combine(Application.StartupPath, "resources", "img", filename);
            if (File.Exists(imgPath))
            {
                shoeImage.Image = Image.FromFile(imgPath);
            }
        }

        public void ApplyRules(double price, int discount, int stock)
        {
            if (stock == 0)
                BackColor = ColorTranslator.FromHtml(OutOfStockColor);
            else if (discount > DiscountHighlightThreshold)
                BackColor = ColorTranslator.FromHtml(DiscountHighlightColor);
            else
                BackColor = Color.White;

            if (discount > 0)
            {
                double finalPrice = Math.Round(price * (100.0 - discount) / 100.0, 2, MidpointRounding.AwayFromZero);
                labelPriceData.Text = price.ToString("F2") + " руб.";
                labelPriceData.ForeColor = Color.Red;
                labelPriceData.Font = new Font(labelPriceData.Font, FontStyle.Strikeout);

                labelNewPriceData.Text = finalPrice.ToString("F2") + " руб.";
                labelNewPriceData.ForeColor = Color.Black;
                labelNewPriceData.Location = new Point(labelPriceData.Location.X + labelPriceData.Width + 8, labelPriceData.Location.Y);
                labelNewPriceData.Visible = true;
            }
            else
            {
                labelPriceData.Text = price.ToString("F2") + " руб.";
                labelPriceData.ForeColor = Color.Black;
                labelPriceData.Font = new Font(labelPriceData.Font, FontStyle.Regular);
                labelNewPriceData.Visible = false;
            }
        }

        private void EnableClickForwarding()
        {
            foreach (Control control in Controls)
            {
                control.Click += (s, e) => OnClick(e);
            }
        }
    }
}
