namespace Shoes
{
    partial class SystemForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button buttonSystemInfo;
        private System.Windows.Forms.Button buttonPrint;
        private System.Windows.Forms.Button buttonScanner;
        private System.Windows.Forms.Button buttonFiles;
        private System.Windows.Forms.Button buttonProcesses;
        private System.Windows.Forms.Button buttonClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.buttonSystemInfo = new System.Windows.Forms.Button();
            this.buttonPrint = new System.Windows.Forms.Button();
            this.buttonScanner = new System.Windows.Forms.Button();
            this.buttonFiles = new System.Windows.Forms.Button();
            this.buttonProcesses = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(38, 24);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(260, 31);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Системный модуль";

            this.buttonSystemInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.buttonSystemInfo.Location = new System.Drawing.Point(40, 90);
            this.buttonSystemInfo.Name = "buttonSystemInfo";
            this.buttonSystemInfo.Size = new System.Drawing.Size(290, 70);
            this.buttonSystemInfo.TabIndex = 1;
            this.buttonSystemInfo.Text = "Опрос системы\r\n(процессор, диски, принтеры)";
            this.buttonSystemInfo.UseVisualStyleBackColor = true;
            this.buttonSystemInfo.Click += new System.EventHandler(this.buttonSystemInfo_Click);

            this.buttonPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.buttonPrint.Location = new System.Drawing.Point(370, 90);
            this.buttonPrint.Name = "buttonPrint";
            this.buttonPrint.Size = new System.Drawing.Size(290, 70);
            this.buttonPrint.TabIndex = 2;
            this.buttonPrint.Text = "Печать документа\r\n(в том числе в PDF)";
            this.buttonPrint.UseVisualStyleBackColor = true;
            this.buttonPrint.Click += new System.EventHandler(this.buttonPrint_Click);

            this.buttonScanner.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.buttonScanner.Location = new System.Drawing.Point(40, 190);
            this.buttonScanner.Name = "buttonScanner";
            this.buttonScanner.Size = new System.Drawing.Size(290, 70);
            this.buttonScanner.TabIndex = 3;
            this.buttonScanner.Text = "Сканер штрихкодов ISBN\r\n(эмуляция устройства)";
            this.buttonScanner.UseVisualStyleBackColor = true;
            this.buttonScanner.Click += new System.EventHandler(this.buttonScanner_Click);

            this.buttonFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.buttonFiles.Location = new System.Drawing.Point(370, 190);
            this.buttonFiles.Name = "buttonFiles";
            this.buttonFiles.Size = new System.Drawing.Size(290, 70);
            this.buttonFiles.TabIndex = 4;
            this.buttonFiles.Text = "Файлы и каталоги\r\n(файлы, атрибуты, папки)";
            this.buttonFiles.UseVisualStyleBackColor = true;
            this.buttonFiles.Click += new System.EventHandler(this.buttonFiles_Click);

            this.buttonProcesses.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.buttonProcesses.Location = new System.Drawing.Point(40, 290);
            this.buttonProcesses.Name = "buttonProcesses";
            this.buttonProcesses.Size = new System.Drawing.Size(290, 70);
            this.buttonProcesses.TabIndex = 5;
            this.buttonProcesses.Text = "Процессы\r\n(список, запуск, завершение)";
            this.buttonProcesses.UseVisualStyleBackColor = true;
            this.buttonProcesses.Click += new System.EventHandler(this.buttonProcesses_Click);

            this.buttonClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.buttonClose.Location = new System.Drawing.Point(370, 290);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(290, 70);
            this.buttonClose.TabIndex = 6;
            this.buttonClose.Text = "Закрыть";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 395);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonProcesses);
            this.Controls.Add(this.buttonFiles);
            this.Controls.Add(this.buttonScanner);
            this.Controls.Add(this.buttonPrint);
            this.Controls.Add(this.buttonSystemInfo);
            this.Controls.Add(this.labelTitle);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SystemForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Книжный магазин — Системный модуль";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
