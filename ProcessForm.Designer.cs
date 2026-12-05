namespace Shoes
{
    partial class ProcessForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView listViewProcesses;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderId;
        private System.Windows.Forms.ColumnHeader columnHeaderMemory;
        private System.Windows.Forms.ColumnHeader columnHeaderStarted;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonKill;
        private System.Windows.Forms.Button buttonStart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listViewProcesses = new System.Windows.Forms.ListView();
            this.columnHeaderName = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderId = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderMemory = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderStarted = new System.Windows.Forms.ColumnHeader();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonKill = new System.Windows.Forms.Button();
            this.buttonStart = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.listViewProcesses.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.columnHeaderName, this.columnHeaderId, this.columnHeaderMemory, this.columnHeaderStarted});
            this.listViewProcesses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.listViewProcesses.FullRowSelect = true;
            this.listViewProcesses.GridLines = true;
            this.listViewProcesses.HideSelection = false;
            this.listViewProcesses.Location = new System.Drawing.Point(20, 20);
            this.listViewProcesses.Name = "listViewProcesses";
            this.listViewProcesses.Size = new System.Drawing.Size(780, 450);
            this.listViewProcesses.TabIndex = 0;
            this.listViewProcesses.UseCompatibleStateImageBehavior = false;
            this.listViewProcesses.View = System.Windows.Forms.View.Details;

            this.columnHeaderName.Text = "Имя процесса";
            this.columnHeaderName.Width = 320;
            this.columnHeaderId.Text = "PID";
            this.columnHeaderId.Width = 100;
            this.columnHeaderMemory.Text = "Память";
            this.columnHeaderMemory.Width = 120;
            this.columnHeaderStarted.Text = "Запущен";
            this.columnHeaderStarted.Width = 180;

            this.buttonRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonRefresh.Location = new System.Drawing.Point(20, 490);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(190, 42);
            this.buttonRefresh.TabIndex = 1;
            this.buttonRefresh.Text = "Обновить";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);

            this.buttonKill.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonKill.Location = new System.Drawing.Point(230, 490);
            this.buttonKill.Name = "buttonKill";
            this.buttonKill.Size = new System.Drawing.Size(190, 42);
            this.buttonKill.TabIndex = 2;
            this.buttonKill.Text = "Завершить";
            this.buttonKill.UseVisualStyleBackColor = true;
            this.buttonKill.Click += new System.EventHandler(this.buttonKill_Click);

            this.buttonStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.buttonStart.Location = new System.Drawing.Point(440, 490);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(190, 42);
            this.buttonStart.TabIndex = 3;
            this.buttonStart.Text = "Запустить";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 550);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.buttonKill);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.listViewProcesses);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProcessForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Управление процессами";
            this.Load += new System.EventHandler(this.ProcessForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
