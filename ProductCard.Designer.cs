namespace Shoes
{
    partial class ProductCard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox shoeImage;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.Label labelProductName;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Label labelManufacturer;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelUnits;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.Label labelDiscount;
        private System.Windows.Forms.Label labelDescriptionData;
        private System.Windows.Forms.Label labelManufacturerData;
        private System.Windows.Forms.Label labelSupplierData;
        private System.Windows.Forms.Label labelPriceData;
        private System.Windows.Forms.Label labelUnitsData;
        private System.Windows.Forms.Label labelQuantityData;
        private System.Windows.Forms.Label labelNewPriceData;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.shoeImage = new System.Windows.Forms.PictureBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.labelProductName = new System.Windows.Forms.Label();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelManufacturer = new System.Windows.Forms.Label();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelUnits = new System.Windows.Forms.Label();
            this.labelQuantity = new System.Windows.Forms.Label();
            this.labelDiscount = new System.Windows.Forms.Label();
            this.labelDescriptionData = new System.Windows.Forms.Label();
            this.labelManufacturerData = new System.Windows.Forms.Label();
            this.labelSupplierData = new System.Windows.Forms.Label();
            this.labelPriceData = new System.Windows.Forms.Label();
            this.labelUnitsData = new System.Windows.Forms.Label();
            this.labelQuantityData = new System.Windows.Forms.Label();
            this.labelNewPriceData = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.shoeImage)).BeginInit();
            this.SuspendLayout();

            this.shoeImage.Location = new System.Drawing.Point(18, 17);
            this.shoeImage.Name = "shoeImage";
            this.shoeImage.Size = new System.Drawing.Size(300, 200);
            this.shoeImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.shoeImage.TabIndex = 0;
            this.shoeImage.TabStop = false;

            this.labelCategory.AutoSize = true;
            this.labelCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.labelCategory.Location = new System.Drawing.Point(339, 17);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(179, 20);
            this.labelCategory.TabIndex = 1;
            this.labelCategory.Text = "Категория товара";

            this.labelProductName.AutoSize = true;
            this.labelProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.labelProductName.Location = new System.Drawing.Point(524, 17);
            this.labelProductName.Name = "labelProductName";
            this.labelProductName.Size = new System.Drawing.Size(218, 20);
            this.labelProductName.TabIndex = 2;
            this.labelProductName.Text = "Наименование товара";

            this.labelDescription.AutoSize = true;
            this.labelDescription.Location = new System.Drawing.Point(339, 51);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(161, 20);
            this.labelDescription.TabIndex = 3;
            this.labelDescription.Text = "Описание товара:";

            this.labelManufacturer.AutoSize = true;
            this.labelManufacturer.Location = new System.Drawing.Point(339, 91);
            this.labelManufacturer.Name = "labelManufacturer";
            this.labelManufacturer.Size = new System.Drawing.Size(148, 20);
            this.labelManufacturer.TabIndex = 4;
            this.labelManufacturer.Text = "Производитель:";

            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Location = new System.Drawing.Point(339, 111);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(109, 20);
            this.labelSupplier.TabIndex = 5;
            this.labelSupplier.Text = "Поставщик:";

            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(339, 131);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(57, 20);
            this.labelPrice.TabIndex = 6;
            this.labelPrice.Text = "Цена:";

            this.labelUnits.AutoSize = true;
            this.labelUnits.Location = new System.Drawing.Point(339, 151);
            this.labelUnits.Name = "labelUnits";
            this.labelUnits.Size = new System.Drawing.Size(184, 20);
            this.labelUnits.TabIndex = 7;
            this.labelUnits.Text = "Единица измерения:";

            this.labelQuantity.AutoSize = true;
            this.labelQuantity.Location = new System.Drawing.Point(339, 171);
            this.labelQuantity.Name = "labelQuantity";
            this.labelQuantity.Size = new System.Drawing.Size(204, 20);
            this.labelQuantity.TabIndex = 8;
            this.labelQuantity.Text = "Количество на складе:";

            this.labelDiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F);
            this.labelDiscount.Location = new System.Drawing.Point(770, 17);
            this.labelDiscount.Name = "labelDiscount";
            this.labelDiscount.Size = new System.Drawing.Size(125, 200);
            this.labelDiscount.TabIndex = 9;
            this.labelDiscount.Text = "Действующая скидка";
            this.labelDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.labelDescriptionData.Location = new System.Drawing.Point(546, 51);
            this.labelDescriptionData.Name = "labelDescriptionData";
            this.labelDescriptionData.Size = new System.Drawing.Size(215, 40);
            this.labelDescriptionData.TabIndex = 10;
            this.labelDescriptionData.Text = "Текст описания";

            this.labelManufacturerData.AutoSize = true;
            this.labelManufacturerData.Location = new System.Drawing.Point(546, 91);
            this.labelManufacturerData.Name = "labelManufacturerData";
            this.labelManufacturerData.Size = new System.Drawing.Size(42, 20);
            this.labelManufacturerData.TabIndex = 11;
            this.labelManufacturerData.Text = "Nike";

            this.labelSupplierData.AutoSize = true;
            this.labelSupplierData.Location = new System.Drawing.Point(546, 111);
            this.labelSupplierData.Name = "labelSupplierData";
            this.labelSupplierData.Size = new System.Drawing.Size(141, 20);
            this.labelSupplierData.TabIndex = 12;
            this.labelSupplierData.Text = "ООО \"Ромашка\"";

            this.labelPriceData.AutoSize = true;
            this.labelPriceData.Location = new System.Drawing.Point(546, 131);
            this.labelPriceData.Name = "labelPriceData";
            this.labelPriceData.Size = new System.Drawing.Size(58, 20);
            this.labelPriceData.TabIndex = 13;
            this.labelPriceData.Text = "100.00";

            this.labelUnitsData.AutoSize = true;
            this.labelUnitsData.Location = new System.Drawing.Point(546, 152);
            this.labelUnitsData.Name = "labelUnitsData";
            this.labelUnitsData.Size = new System.Drawing.Size(37, 20);
            this.labelUnitsData.TabIndex = 14;
            this.labelUnitsData.Text = "шт.";

            this.labelQuantityData.AutoSize = true;
            this.labelQuantityData.Location = new System.Drawing.Point(546, 171);
            this.labelQuantityData.Name = "labelQuantityData";
            this.labelQuantityData.Size = new System.Drawing.Size(27, 20);
            this.labelQuantityData.TabIndex = 15;
            this.labelQuantityData.Text = "15";

            this.labelNewPriceData.AutoSize = true;
            this.labelNewPriceData.Location = new System.Drawing.Point(641, 131);
            this.labelNewPriceData.Name = "labelNewPriceData";
            this.labelNewPriceData.Size = new System.Drawing.Size(58, 20);
            this.labelNewPriceData.TabIndex = 16;
            this.labelNewPriceData.Text = "100.00";

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.labelNewPriceData);
            this.Controls.Add(this.labelQuantityData);
            this.Controls.Add(this.labelUnitsData);
            this.Controls.Add(this.labelPriceData);
            this.Controls.Add(this.labelSupplierData);
            this.Controls.Add(this.labelManufacturerData);
            this.Controls.Add(this.labelDescriptionData);
            this.Controls.Add(this.labelDiscount);
            this.Controls.Add(this.labelQuantity);
            this.Controls.Add(this.labelUnits);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.labelSupplier);
            this.Controls.Add(this.labelManufacturer);
            this.Controls.Add(this.labelDescription);
            this.Controls.Add(this.labelProductName);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.shoeImage);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(898, 238);
            ((System.ComponentModel.ISupportInitialize)(this.shoeImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
