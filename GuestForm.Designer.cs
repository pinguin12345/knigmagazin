namespace Shoes
{
    partial class GuestForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelProducts;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.ComboBox comboBoxSort;
        private System.Windows.Forms.ComboBox comboBoxSupplierFilter;
        private System.Windows.Forms.ComboBox comboBoxAvailabilityFilter;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button buttonAddProduct;
        private System.Windows.Forms.Button buttonOrders;
        private System.Windows.Forms.Button buttonUndo;
        private System.Windows.Forms.Button buttonRedo;
        private System.Windows.Forms.Button buttonJournal;
        private System.Windows.Forms.Button buttonReports;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.flowLayoutPanelProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.comboBoxSort = new System.Windows.Forms.ComboBox();
            this.comboBoxSupplierFilter = new System.Windows.Forms.ComboBox();
            this.comboBoxAvailabilityFilter = new System.Windows.Forms.ComboBox();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.buttonAddProduct = new System.Windows.Forms.Button();
            this.buttonOrders = new System.Windows.Forms.Button();
            this.buttonUndo = new System.Windows.Forms.Button();
            this.buttonRedo = new System.Windows.Forms.Button();
            this.buttonJournal = new System.Windows.Forms.Button();
            this.buttonReports = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.flowLayoutPanelProducts.AutoScroll = true;
            this.flowLayoutPanelProducts.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.flowLayoutPanelProducts.Location = new System.Drawing.Point(51, 59);
            this.flowLayoutPanelProducts.Name = "flowLayoutPanelProducts";
            this.flowLayoutPanelProducts.Size = new System.Drawing.Size(1300, 680);
            this.flowLayoutPanelProducts.TabIndex = 0;
            this.flowLayoutPanelProducts.WrapContents = false;

            this.labelWelcome.AutoSize = true;
            this.labelWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelWelcome.Location = new System.Drawing.Point(84, 16);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(263, 25);
            this.labelWelcome.TabIndex = 1;
            this.labelWelcome.Text = "Добро пожаловать, Гость!";

            this.comboBoxSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSort.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.comboBoxSort.FormattingEnabled = true;
            this.comboBoxSort.Location = new System.Drawing.Point(412, 16);
            this.comboBoxSort.Name = "comboBoxSort";
            this.comboBoxSort.Size = new System.Drawing.Size(237, 28);
            this.comboBoxSort.TabIndex = 2;
            this.comboBoxSort.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);

            this.comboBoxSupplierFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSupplierFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.comboBoxSupplierFilter.FormattingEnabled = true;
            this.comboBoxSupplierFilter.Location = new System.Drawing.Point(709, 17);
            this.comboBoxSupplierFilter.Name = "comboBoxSupplierFilter";
            this.comboBoxSupplierFilter.Size = new System.Drawing.Size(301, 28);
            this.comboBoxSupplierFilter.TabIndex = 4;
            this.comboBoxSupplierFilter.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);

            this.comboBoxAvailabilityFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAvailabilityFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.comboBoxAvailabilityFilter.FormattingEnabled = true;
            this.comboBoxAvailabilityFilter.Location = new System.Drawing.Point(1022, 17);
            this.comboBoxAvailabilityFilter.Name = "comboBoxAvailabilityFilter";
            this.comboBoxAvailabilityFilter.Size = new System.Drawing.Size(150, 28);
            this.comboBoxAvailabilityFilter.TabIndex = 5;
            this.comboBoxAvailabilityFilter.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);

            this.textBoxSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.textBoxSearch.Location = new System.Drawing.Point(1185, 20);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(180, 27);
            this.textBoxSearch.TabIndex = 6;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.OnFilterChanged);

            this.buttonAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonAddProduct.Location = new System.Drawing.Point(67, 773);
            this.buttonAddProduct.Name = "buttonAddProduct";
            this.buttonAddProduct.Size = new System.Drawing.Size(177, 43);
            this.buttonAddProduct.TabIndex = 7;
            this.buttonAddProduct.Text = "Добавить товар";
            this.buttonAddProduct.UseVisualStyleBackColor = true;
            this.buttonAddProduct.Click += new System.EventHandler(this.buttonAddProduct_Click);

            this.buttonOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonOrders.Location = new System.Drawing.Point(275, 773);
            this.buttonOrders.Name = "buttonOrders";
            this.buttonOrders.Size = new System.Drawing.Size(177, 43);
            this.buttonOrders.TabIndex = 8;
            this.buttonOrders.Text = "Заказы";
            this.buttonOrders.UseVisualStyleBackColor = true;
            this.buttonOrders.Click += new System.EventHandler(this.buttonOrders_Click);

            this.buttonUndo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonUndo.Location = new System.Drawing.Point(480, 773);
            this.buttonUndo.Name = "buttonUndo";
            this.buttonUndo.Size = new System.Drawing.Size(160, 43);
            this.buttonUndo.TabIndex = 9;
            this.buttonUndo.Text = "Отменить";
            this.buttonUndo.UseVisualStyleBackColor = true;
            this.buttonUndo.Click += new System.EventHandler(this.buttonUndo_Click);

            this.buttonRedo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonRedo.Location = new System.Drawing.Point(650, 773);
            this.buttonRedo.Name = "buttonRedo";
            this.buttonRedo.Size = new System.Drawing.Size(160, 43);
            this.buttonRedo.TabIndex = 10;
            this.buttonRedo.Text = "Повторить";
            this.buttonRedo.UseVisualStyleBackColor = true;
            this.buttonRedo.Click += new System.EventHandler(this.buttonRedo_Click);

            this.buttonJournal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonJournal.Location = new System.Drawing.Point(820, 773);
            this.buttonJournal.Name = "buttonJournal";
            this.buttonJournal.Size = new System.Drawing.Size(160, 43);
            this.buttonJournal.TabIndex = 11;
            this.buttonJournal.Text = "Журнал";
            this.buttonJournal.UseVisualStyleBackColor = true;
            this.buttonJournal.Click += new System.EventHandler(this.buttonJournal_Click);

            this.buttonReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonReports.Location = new System.Drawing.Point(990, 773);
            this.buttonReports.Name = "buttonReports";
            this.buttonReports.Size = new System.Drawing.Size(160, 43);
            this.buttonReports.TabIndex = 12;
            this.buttonReports.Text = "Отчёты";
            this.buttonReports.UseVisualStyleBackColor = true;
            this.buttonReports.Click += new System.EventHandler(this.buttonReports_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1382, 853);
            this.Controls.Add(this.buttonReports);
            this.Controls.Add(this.buttonJournal);
            this.Controls.Add(this.buttonRedo);
            this.Controls.Add(this.buttonUndo);
            this.Controls.Add(this.buttonOrders);
            this.Controls.Add(this.buttonAddProduct);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.comboBoxAvailabilityFilter);
            this.Controls.Add(this.comboBoxSupplierFilter);
            this.Controls.Add(this.comboBoxSort);
            this.Controls.Add(this.labelWelcome);
            this.Controls.Add(this.flowLayoutPanelProducts);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GuestForm";
            this.Text = "Магазин обуви";
            this.Load += new System.EventHandler(this.GuestForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
