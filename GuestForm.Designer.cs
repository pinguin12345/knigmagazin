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
        private System.Windows.Forms.Button buttonRating;
        private System.Windows.Forms.Button buttonSystem;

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
            this.buttonRating = new System.Windows.Forms.Button();
            this.buttonSystem = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // flowLayoutPanelProducts
            // 
            this.flowLayoutPanelProducts.AutoScroll = true;
            this.flowLayoutPanelProducts.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.flowLayoutPanelProducts.Location = new System.Drawing.Point(38, 48);
            this.flowLayoutPanelProducts.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.flowLayoutPanelProducts.Name = "flowLayoutPanelProducts";
            this.flowLayoutPanelProducts.Size = new System.Drawing.Size(975, 552);
            this.flowLayoutPanelProducts.TabIndex = 0;
            this.flowLayoutPanelProducts.WrapContents = false;
            // 
            // labelWelcome
            // 
            this.labelWelcome.AutoSize = true;
            this.labelWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelWelcome.Location = new System.Drawing.Point(63, 13);
            this.labelWelcome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(210, 20);
            this.labelWelcome.TabIndex = 1;
            this.labelWelcome.Text = "Добро пожаловать, Гость!";
            // 
            // comboBoxSort
            // 
            this.comboBoxSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSort.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.comboBoxSort.FormattingEnabled = true;
            this.comboBoxSort.Location = new System.Drawing.Point(349, 14);
            this.comboBoxSort.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBoxSort.Name = "comboBoxSort";
            this.comboBoxSort.Size = new System.Drawing.Size(179, 25);
            this.comboBoxSort.TabIndex = 2;
            this.comboBoxSort.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);
            // 
            // comboBoxSupplierFilter
            // 
            this.comboBoxSupplierFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSupplierFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.comboBoxSupplierFilter.FormattingEnabled = true;
            this.comboBoxSupplierFilter.Location = new System.Drawing.Point(532, 14);
            this.comboBoxSupplierFilter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBoxSupplierFilter.Name = "comboBoxSupplierFilter";
            this.comboBoxSupplierFilter.Size = new System.Drawing.Size(227, 25);
            this.comboBoxSupplierFilter.TabIndex = 4;
            this.comboBoxSupplierFilter.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);
            // 
            // comboBoxAvailabilityFilter
            // 
            this.comboBoxAvailabilityFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAvailabilityFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.comboBoxAvailabilityFilter.FormattingEnabled = true;
            this.comboBoxAvailabilityFilter.Location = new System.Drawing.Point(766, 14);
            this.comboBoxAvailabilityFilter.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBoxAvailabilityFilter.Name = "comboBoxAvailabilityFilter";
            this.comboBoxAvailabilityFilter.Size = new System.Drawing.Size(114, 25);
            this.comboBoxAvailabilityFilter.TabIndex = 5;
            this.comboBoxAvailabilityFilter.SelectedIndexChanged += new System.EventHandler(this.OnFilterChanged);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.textBoxSearch.Location = new System.Drawing.Point(889, 16);
            this.textBoxSearch.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(136, 23);
            this.textBoxSearch.TabIndex = 6;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.OnFilterChanged);
            // 
            // buttonAddProduct
            // 
            this.buttonAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonAddProduct.Location = new System.Drawing.Point(50, 628);
            this.buttonAddProduct.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonAddProduct.Name = "buttonAddProduct";
            this.buttonAddProduct.Size = new System.Drawing.Size(133, 35);
            this.buttonAddProduct.TabIndex = 7;
            this.buttonAddProduct.Text = "Добавить товар";
            this.buttonAddProduct.UseVisualStyleBackColor = true;
            this.buttonAddProduct.Click += new System.EventHandler(this.buttonAddProduct_Click);
            // 
            // buttonOrders
            // 
            this.buttonOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonOrders.Location = new System.Drawing.Point(191, 628);
            this.buttonOrders.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonOrders.Name = "buttonOrders";
            this.buttonOrders.Size = new System.Drawing.Size(110, 35);
            this.buttonOrders.TabIndex = 8;
            this.buttonOrders.Text = "Заказы";
            this.buttonOrders.UseVisualStyleBackColor = true;
            this.buttonOrders.Click += new System.EventHandler(this.buttonOrders_Click);
            // 
            // buttonUndo
            // 
            this.buttonUndo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonUndo.Location = new System.Drawing.Point(309, 628);
            this.buttonUndo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonUndo.Name = "buttonUndo";
            this.buttonUndo.Size = new System.Drawing.Size(100, 35);
            this.buttonUndo.TabIndex = 9;
            this.buttonUndo.Text = "Отменить";
            this.buttonUndo.UseVisualStyleBackColor = true;
            this.buttonUndo.Click += new System.EventHandler(this.buttonUndo_Click);
            // 
            // buttonRedo
            // 
            this.buttonRedo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonRedo.Location = new System.Drawing.Point(417, 628);
            this.buttonRedo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonRedo.Name = "buttonRedo";
            this.buttonRedo.Size = new System.Drawing.Size(100, 35);
            this.buttonRedo.TabIndex = 10;
            this.buttonRedo.Text = "Повторить";
            this.buttonRedo.UseVisualStyleBackColor = true;
            this.buttonRedo.Click += new System.EventHandler(this.buttonRedo_Click);
            // 
            // buttonJournal
            // 
            this.buttonJournal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonJournal.Location = new System.Drawing.Point(525, 628);
            this.buttonJournal.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonJournal.Name = "buttonJournal";
            this.buttonJournal.Size = new System.Drawing.Size(100, 35);
            this.buttonJournal.TabIndex = 11;
            this.buttonJournal.Text = "Журнал";
            this.buttonJournal.UseVisualStyleBackColor = true;
            this.buttonJournal.Click += new System.EventHandler(this.buttonJournal_Click);
            // 
            // buttonReports
            // 
            this.buttonReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonReports.Location = new System.Drawing.Point(633, 628);
            this.buttonReports.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonReports.Name = "buttonReports";
            this.buttonReports.Size = new System.Drawing.Size(100, 35);
            this.buttonReports.TabIndex = 12;
            this.buttonReports.Text = "Отчёты";
            this.buttonReports.UseVisualStyleBackColor = true;
            this.buttonReports.Click += new System.EventHandler(this.buttonReports_Click);
            // 
            // buttonRating
            // 
            this.buttonRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonRating.Location = new System.Drawing.Point(741, 628);
            this.buttonRating.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonRating.Name = "buttonRating";
            this.buttonRating.Size = new System.Drawing.Size(100, 35);
            this.buttonRating.TabIndex = 13;
            this.buttonRating.Text = "Рейтинг";
            this.buttonRating.UseVisualStyleBackColor = true;
            this.buttonRating.Click += new System.EventHandler(this.buttonRating_Click);
            // 
            // buttonSystem
            // 
            this.buttonSystem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonSystem.Location = new System.Drawing.Point(849, 628);
            this.buttonSystem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonSystem.Name = "buttonSystem";
            this.buttonSystem.Size = new System.Drawing.Size(140, 35);
            this.buttonSystem.TabIndex = 14;
            this.buttonSystem.Text = "Системный модуль";
            this.buttonSystem.UseVisualStyleBackColor = true;
            this.buttonSystem.Click += new System.EventHandler(this.buttonSystem_Click);
            // 
            // GuestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1036, 693);
            this.Controls.Add(this.buttonSystem);
            this.Controls.Add(this.buttonRating);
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
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GuestForm";
            this.Text = "Книжный магазин — Каталог";
            this.Load += new System.EventHandler(this.GuestForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
