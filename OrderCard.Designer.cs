namespace Shoes
{
    partial class OrderCard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelCode;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Label labelAddress;
        private System.Windows.Forms.Label labelDateOrder;
        private System.Windows.Forms.Label labelDateDelivery;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelCode = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.labelAddress = new System.Windows.Forms.Label();
            this.labelDateOrder = new System.Windows.Forms.Label();
            this.labelDateDelivery = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.labelCode.AutoSize = true;
            this.labelCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.labelCode.Location = new System.Drawing.Point(21, 14);
            this.labelCode.Name = "labelCode";
            this.labelCode.Size = new System.Drawing.Size(151, 20);
            this.labelCode.TabIndex = 0;
            this.labelCode.Text = "Артикул заказа";

            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(21, 52);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(134, 20);
            this.labelStatus.TabIndex = 1;
            this.labelStatus.Text = "Статус заказа";

            this.labelAddress.AutoSize = true;
            this.labelAddress.Location = new System.Drawing.Point(21, 90);
            this.labelAddress.Name = "labelAddress";
            this.labelAddress.Size = new System.Drawing.Size(193, 20);
            this.labelAddress.TabIndex = 2;
            this.labelAddress.Text = "Адрес пункта выдачи";

            this.labelDateOrder.AutoSize = true;
            this.labelDateOrder.Location = new System.Drawing.Point(21, 129);
            this.labelDateOrder.Name = "labelDateOrder";
            this.labelDateOrder.Size = new System.Drawing.Size(113, 20);
            this.labelDateOrder.TabIndex = 3;
            this.labelDateOrder.Text = "Дата заказа";

            this.labelDateDelivery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelDateDelivery.Location = new System.Drawing.Point(703, 14);
            this.labelDateDelivery.Name = "labelDateDelivery";
            this.labelDateDelivery.Size = new System.Drawing.Size(155, 136);
            this.labelDateDelivery.TabIndex = 4;
            this.labelDateDelivery.Text = "Дата доставки";
            this.labelDateDelivery.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.labelDateDelivery);
            this.Controls.Add(this.labelDateOrder);
            this.Controls.Add(this.labelAddress);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.labelCode);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.Name = "OrderCard";
            this.Size = new System.Drawing.Size(876, 168);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
