namespace Shoes
{
    partial class ScannerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelIsbn;
        private System.Windows.Forms.TextBox textBoxIsbn;
        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.Button buttonScan;
        private System.Windows.Forms.Button buttonCheck;
        private System.Windows.Forms.PictureBox pictureBoxBarcode;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Timer timerScan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelIsbn = new System.Windows.Forms.Label();
            this.textBoxIsbn = new System.Windows.Forms.TextBox();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.buttonScan = new System.Windows.Forms.Button();
            this.buttonCheck = new System.Windows.Forms.Button();
            this.pictureBoxBarcode = new System.Windows.Forms.PictureBox();
            this.labelResult = new System.Windows.Forms.Label();
            this.timerScan = new System.Windows.Forms.Timer();
            this.SuspendLayout();

            this.labelIsbn.AutoSize = true;
            this.labelIsbn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.labelIsbn.Location = new System.Drawing.Point(30, 25);
            this.labelIsbn.Name = "labelIsbn";
            this.labelIsbn.Size = new System.Drawing.Size(61, 25);
            this.labelIsbn.TabIndex = 0;
            this.labelIsbn.Text = "ISBN:";

            this.textBoxIsbn.Font = new System.Drawing.Font("Consolas", 14F);
            this.textBoxIsbn.Location = new System.Drawing.Point(100, 20);
            this.textBoxIsbn.Name = "textBoxIsbn";
            this.textBoxIsbn.Size = new System.Drawing.Size(250, 35);
            this.textBoxIsbn.TabIndex = 1;
            this.textBoxIsbn.TextChanged += new System.EventHandler(this.textBoxIsbn_TextChanged);

            this.buttonGenerate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonGenerate.Location = new System.Drawing.Point(370, 18);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(170, 38);
            this.buttonGenerate.TabIndex = 2;
            this.buttonGenerate.Text = "Сгенерировать";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);

            this.buttonScan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonScan.Location = new System.Drawing.Point(550, 18);
            this.buttonScan.Name = "buttonScan";
            this.buttonScan.Size = new System.Drawing.Size(130, 38);
            this.buttonScan.TabIndex = 3;
            this.buttonScan.Text = "Сканировать";
            this.buttonScan.UseVisualStyleBackColor = true;
            this.buttonScan.Click += new System.EventHandler(this.buttonScan_Click);

            this.buttonCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonCheck.Location = new System.Drawing.Point(690, 18);
            this.buttonCheck.Name = "buttonCheck";
            this.buttonCheck.Size = new System.Drawing.Size(120, 38);
            this.buttonCheck.TabIndex = 4;
            this.buttonCheck.Text = "Проверить";
            this.buttonCheck.UseVisualStyleBackColor = true;
            this.buttonCheck.Click += new System.EventHandler(this.buttonCheck_Click);

            this.pictureBoxBarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxBarcode.Location = new System.Drawing.Point(40, 80);
            this.pictureBoxBarcode.Name = "pictureBoxBarcode";
            this.pictureBoxBarcode.Size = new System.Drawing.Size(660, 150);
            this.pictureBoxBarcode.TabIndex = 5;
            this.pictureBoxBarcode.TabStop = false;

            this.labelResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.labelResult.Location = new System.Drawing.Point(40, 245);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(660, 30);
            this.labelResult.TabIndex = 6;
            this.labelResult.Text = "Введите или сгенерируйте ISBN";

            this.timerScan.Interval = 40;
            this.timerScan.Tick += new System.EventHandler(this.timerScan_Tick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 300);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.pictureBoxBarcode);
            this.Controls.Add(this.buttonCheck);
            this.Controls.Add(this.buttonScan);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.textBoxIsbn);
            this.Controls.Add(this.labelIsbn);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ScannerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Эмуляция сканера штрихкодов ISBN";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
