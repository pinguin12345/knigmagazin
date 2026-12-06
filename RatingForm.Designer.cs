namespace Shoes
{
    partial class RatingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxRating;
        private System.Windows.Forms.Label labelPeriod;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.Label labelDash;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.Label labelTopN;
        private System.Windows.Forms.NumericUpDown numericUpDownN;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.ListView listViewRating;
        private System.Windows.Forms.ColumnHeader columnHeaderPlace;
        private System.Windows.Forms.ColumnHeader columnHeaderSku;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderQuantity;
        private System.Windows.Forms.ColumnHeader columnHeaderRevenue;
        private System.Windows.Forms.Label labelCalcTime;
        private System.Windows.Forms.GroupBox groupBoxTests;
        private System.Windows.Forms.Button buttonTests;
        private System.Windows.Forms.TextBox textBoxTests;
        private System.Windows.Forms.GroupBox groupBoxBench;
        private System.Windows.Forms.Label labelBenchInfo;
        private System.Windows.Forms.Button buttonBenchmark;
        private System.Windows.Forms.ListView listViewBench;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.ColumnHeader columnHeaderTime;
        private System.Windows.Forms.ColumnHeader columnHeaderStatus;
        private System.Windows.Forms.Label labelBenchResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxRating = new System.Windows.Forms.GroupBox();
            this.labelPeriod = new System.Windows.Forms.Label();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.labelDash = new System.Windows.Forms.Label();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.labelTopN = new System.Windows.Forms.Label();
            this.numericUpDownN = new System.Windows.Forms.NumericUpDown();
            this.buttonCalculate = new System.Windows.Forms.Button();
            this.listViewRating = new System.Windows.Forms.ListView();
            this.columnHeaderPlace = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderSku = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderName = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderQuantity = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderRevenue = new System.Windows.Forms.ColumnHeader();
            this.labelCalcTime = new System.Windows.Forms.Label();
            this.groupBoxTests = new System.Windows.Forms.GroupBox();
            this.buttonTests = new System.Windows.Forms.Button();
            this.textBoxTests = new System.Windows.Forms.TextBox();
            this.groupBoxBench = new System.Windows.Forms.GroupBox();
            this.labelBenchInfo = new System.Windows.Forms.Label();
            this.buttonBenchmark = new System.Windows.Forms.Button();
            this.listViewBench = new System.Windows.Forms.ListView();
            this.columnHeaderSize = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderTime = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderStatus = new System.Windows.Forms.ColumnHeader();
            this.labelBenchResult = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownN)).BeginInit();
            this.groupBoxRating.SuspendLayout();
            this.groupBoxTests.SuspendLayout();
            this.groupBoxBench.SuspendLayout();
            this.SuspendLayout();

            this.groupBoxRating.Controls.Add(this.labelPeriod);
            this.groupBoxRating.Controls.Add(this.dateTimePickerFrom);
            this.groupBoxRating.Controls.Add(this.labelDash);
            this.groupBoxRating.Controls.Add(this.dateTimePickerTo);
            this.groupBoxRating.Controls.Add(this.labelTopN);
            this.groupBoxRating.Controls.Add(this.numericUpDownN);
            this.groupBoxRating.Controls.Add(this.buttonCalculate);
            this.groupBoxRating.Controls.Add(this.listViewRating);
            this.groupBoxRating.Controls.Add(this.labelCalcTime);
            this.groupBoxRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.groupBoxRating.Location = new System.Drawing.Point(18, 12);
            this.groupBoxRating.Name = "groupBoxRating";
            this.groupBoxRating.Size = new System.Drawing.Size(620, 370);
            this.groupBoxRating.TabIndex = 0;
            this.groupBoxRating.TabStop = false;
            this.groupBoxRating.Text = "Рейтинг востребованных позиций";

            this.labelPeriod.AutoSize = true;
            this.labelPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.labelPeriod.Location = new System.Drawing.Point(12, 32);
            this.labelPeriod.Name = "labelPeriod";
            this.labelPeriod.Size = new System.Drawing.Size(62, 20);
            this.labelPeriod.TabIndex = 0;
            this.labelPeriod.Text = "Период:";

            this.dateTimePickerFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dateTimePickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerFrom.Location = new System.Drawing.Point(82, 29);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(140, 24);
            this.dateTimePickerFrom.TabIndex = 1;

            this.labelDash.AutoSize = true;
            this.labelDash.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.labelDash.Location = new System.Drawing.Point(228, 32);
            this.labelDash.Name = "labelDash";
            this.labelDash.Size = new System.Drawing.Size(16, 20);
            this.labelDash.TabIndex = 2;
            this.labelDash.Text = "—";

            this.dateTimePickerTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dateTimePickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerTo.Location = new System.Drawing.Point(248, 29);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(140, 24);
            this.dateTimePickerTo.TabIndex = 3;

            this.labelTopN.AutoSize = true;
            this.labelTopN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.labelTopN.Location = new System.Drawing.Point(402, 32);
            this.labelTopN.Name = "labelTopN";
            this.labelTopN.Size = new System.Drawing.Size(27, 20);
            this.labelTopN.TabIndex = 4;
            this.labelTopN.Text = "N:";

            this.numericUpDownN.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.numericUpDownN.Location = new System.Drawing.Point(432, 29);
            this.numericUpDownN.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericUpDownN.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericUpDownN.Name = "numericUpDownN";
            this.numericUpDownN.Size = new System.Drawing.Size(70, 24);
            this.numericUpDownN.TabIndex = 5;
            this.numericUpDownN.Value = new decimal(new int[] { 10, 0, 0, 0 });

            this.buttonCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonCalculate.Location = new System.Drawing.Point(515, 27);
            this.buttonCalculate.Name = "buttonCalculate";
            this.buttonCalculate.Size = new System.Drawing.Size(90, 28);
            this.buttonCalculate.TabIndex = 6;
            this.buttonCalculate.Text = "Найти";
            this.buttonCalculate.UseVisualStyleBackColor = true;
            this.buttonCalculate.Click += new System.EventHandler(this.buttonCalculate_Click);

            this.listViewRating.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.columnHeaderPlace, this.columnHeaderSku, this.columnHeaderName, this.columnHeaderQuantity, this.columnHeaderRevenue});
            this.listViewRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.listViewRating.FullRowSelect = true;
            this.listViewRating.GridLines = true;
            this.listViewRating.HideSelection = false;
            this.listViewRating.Location = new System.Drawing.Point(15, 65);
            this.listViewRating.Name = "listViewRating";
            this.listViewRating.Size = new System.Drawing.Size(590, 260);
            this.listViewRating.TabIndex = 7;
            this.listViewRating.UseCompatibleStateImageBehavior = false;
            this.listViewRating.View = System.Windows.Forms.View.Details;

            this.columnHeaderPlace.Text = "№";
            this.columnHeaderPlace.Width = 35;
            this.columnHeaderSku.Text = "Артикул";
            this.columnHeaderSku.Width = 75;
            this.columnHeaderName.Text = "Наименование";
            this.columnHeaderName.Width = 215;
            this.columnHeaderQuantity.Text = "Количество";
            this.columnHeaderQuantity.Width = 90;
            this.columnHeaderRevenue.Text = "Выручка, руб.";
            this.columnHeaderRevenue.Width = 105;

            this.labelCalcTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            this.labelCalcTime.Location = new System.Drawing.Point(15, 333);
            this.labelCalcTime.Name = "labelCalcTime";
            this.labelCalcTime.Size = new System.Drawing.Size(590, 24);
            this.labelCalcTime.TabIndex = 8;
            this.labelCalcTime.Text = "Выберите период и нажмите «Найти»";

            this.groupBoxTests.Controls.Add(this.buttonTests);
            this.groupBoxTests.Controls.Add(this.textBoxTests);
            this.groupBoxTests.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.groupBoxTests.Location = new System.Drawing.Point(18, 392);
            this.groupBoxTests.Name = "groupBoxTests";
            this.groupBoxTests.Size = new System.Drawing.Size(620, 315);
            this.groupBoxTests.TabIndex = 1;
            this.groupBoxTests.TabStop = false;
            this.groupBoxTests.Text = "Модульные тесты";

            this.buttonTests.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonTests.Location = new System.Drawing.Point(15, 25);
            this.buttonTests.Name = "buttonTests";
            this.buttonTests.Size = new System.Drawing.Size(230, 34);
            this.buttonTests.TabIndex = 0;
            this.buttonTests.Text = "Запустить тесты";
            this.buttonTests.UseVisualStyleBackColor = true;
            this.buttonTests.Click += new System.EventHandler(this.buttonTests_Click);

            this.textBoxTests.Font = new System.Drawing.Font("Consolas", 9F);
            this.textBoxTests.Location = new System.Drawing.Point(15, 68);
            this.textBoxTests.Multiline = true;
            this.textBoxTests.Name = "textBoxTests";
            this.textBoxTests.ReadOnly = true;
            this.textBoxTests.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxTests.Size = new System.Drawing.Size(590, 232);
            this.textBoxTests.TabIndex = 1;

            this.groupBoxBench.Controls.Add(this.labelBenchInfo);
            this.groupBoxBench.Controls.Add(this.buttonBenchmark);
            this.groupBoxBench.Controls.Add(this.listViewBench);
            this.groupBoxBench.Controls.Add(this.labelBenchResult);
            this.groupBoxBench.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold);
            this.groupBoxBench.Location = new System.Drawing.Point(655, 12);
            this.groupBoxBench.Name = "groupBoxBench";
            this.groupBoxBench.Size = new System.Drawing.Size(330, 695);
            this.groupBoxBench.TabIndex = 2;
            this.groupBoxBench.TabStop = false;
            this.groupBoxBench.Text = "Замеры";

            this.labelBenchInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.labelBenchInfo.Location = new System.Drawing.Point(12, 25);
            this.labelBenchInfo.Name = "labelBenchInfo";
            this.labelBenchInfo.Size = new System.Drawing.Size(300, 80);
            this.labelBenchInfo.TabIndex = 0;
            this.labelBenchInfo.Text = "Генератор данных с фиксированным начальным значением 42. Сложность алгоритма: O(M + P log P), память O(P). Ограничение ТЗ: не более 1000 мс.";

            this.buttonBenchmark.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonBenchmark.Location = new System.Drawing.Point(15, 110);
            this.buttonBenchmark.Name = "buttonBenchmark";
            this.buttonBenchmark.Size = new System.Drawing.Size(295, 38);
            this.buttonBenchmark.TabIndex = 1;
            this.buttonBenchmark.Text = "Выполнить замеры";
            this.buttonBenchmark.UseVisualStyleBackColor = true;
            this.buttonBenchmark.Click += new System.EventHandler(this.buttonBenchmark_Click);

            this.listViewBench.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.columnHeaderSize, this.columnHeaderTime, this.columnHeaderStatus});
            this.listViewBench.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.listViewBench.FullRowSelect = true;
            this.listViewBench.GridLines = true;
            this.listViewBench.HideSelection = false;
            this.listViewBench.Location = new System.Drawing.Point(15, 160);
            this.listViewBench.Name = "listViewBench";
            this.listViewBench.Size = new System.Drawing.Size(295, 450);
            this.listViewBench.TabIndex = 2;
            this.listViewBench.UseCompatibleStateImageBehavior = false;
            this.listViewBench.View = System.Windows.Forms.View.Details;

            this.columnHeaderSize.Text = "Заказов";
            this.columnHeaderSize.Width = 75;
            this.columnHeaderTime.Text = "Время, мс";
            this.columnHeaderTime.Width = 90;
            this.columnHeaderStatus.Text = "Оценка";
            this.columnHeaderStatus.Width = 85;

            this.labelBenchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.labelBenchResult.Location = new System.Drawing.Point(12, 625);
            this.labelBenchResult.Name = "labelBenchResult";
            this.labelBenchResult.Size = new System.Drawing.Size(300, 55);
            this.labelBenchResult.TabIndex = 3;
            this.labelBenchResult.Text = "Нажмите «Выполнить замеры»";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.groupBoxBench);
            this.Controls.Add(this.groupBoxTests);
            this.Controls.Add(this.groupBoxRating);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RatingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Рейтинг востребованных позиций";
            this.groupBoxRating.ResumeLayout(false);
            this.groupBoxRating.PerformLayout();
            this.groupBoxTests.ResumeLayout(false);
            this.groupBoxTests.PerformLayout();
            this.groupBoxBench.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownN)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
