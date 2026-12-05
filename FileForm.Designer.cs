namespace Shoes
{
    partial class FileForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBoxPath;
        private System.Windows.Forms.Button buttonBrowse;
        private System.Windows.Forms.Button buttonUp;
        private System.Windows.Forms.Button buttonGo;
        private System.Windows.Forms.ListView listViewFiles;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderType;
        private System.Windows.Forms.ColumnHeader columnHeaderSize;
        private System.Windows.Forms.ColumnHeader columnHeaderModified;
        private System.Windows.Forms.ColumnHeader columnHeaderAttributes;
        private System.Windows.Forms.Button buttonCreateFolder;
        private System.Windows.Forms.Button buttonCreateFile;
        private System.Windows.Forms.Button buttonRename;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.CheckBox checkBoxReadOnly;
        private System.Windows.Forms.CheckBox checkBoxHidden;
        private System.Windows.Forms.CheckBox checkBoxArchive;
        private System.Windows.Forms.CheckBox checkBoxSystem;
        private System.Windows.Forms.Button buttonApplyAttributes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxPath = new System.Windows.Forms.TextBox();
            this.buttonBrowse = new System.Windows.Forms.Button();
            this.buttonUp = new System.Windows.Forms.Button();
            this.buttonGo = new System.Windows.Forms.Button();
            this.listViewFiles = new System.Windows.Forms.ListView();
            this.columnHeaderName = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderType = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderSize = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderModified = new System.Windows.Forms.ColumnHeader();
            this.columnHeaderAttributes = new System.Windows.Forms.ColumnHeader();
            this.buttonCreateFolder = new System.Windows.Forms.Button();
            this.buttonCreateFile = new System.Windows.Forms.Button();
            this.buttonRename = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.checkBoxReadOnly = new System.Windows.Forms.CheckBox();
            this.checkBoxHidden = new System.Windows.Forms.CheckBox();
            this.checkBoxArchive = new System.Windows.Forms.CheckBox();
            this.checkBoxSystem = new System.Windows.Forms.CheckBox();
            this.buttonApplyAttributes = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.textBoxPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.textBoxPath.Location = new System.Drawing.Point(20, 15);
            this.textBoxPath.Name = "textBoxPath";
            this.textBoxPath.Size = new System.Drawing.Size(660, 27);
            this.textBoxPath.TabIndex = 0;

            this.buttonBrowse.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonBrowse.Location = new System.Drawing.Point(690, 13);
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.Size = new System.Drawing.Size(100, 31);
            this.buttonBrowse.TabIndex = 1;
            this.buttonBrowse.Text = "Обзор";
            this.buttonBrowse.UseVisualStyleBackColor = true;
            this.buttonBrowse.Click += new System.EventHandler(this.buttonBrowse_Click);

            this.buttonUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonUp.Location = new System.Drawing.Point(800, 13);
            this.buttonUp.Name = "buttonUp";
            this.buttonUp.Size = new System.Drawing.Size(100, 31);
            this.buttonUp.TabIndex = 2;
            this.buttonUp.Text = "Вверх";
            this.buttonUp.UseVisualStyleBackColor = true;
            this.buttonUp.Click += new System.EventHandler(this.buttonUp_Click);

            this.buttonGo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonGo.Location = new System.Drawing.Point(20, 50);
            this.buttonGo.Name = "buttonGo";
            this.buttonGo.Size = new System.Drawing.Size(120, 30);
            this.buttonGo.TabIndex = 3;
            this.buttonGo.Text = "Перейти";
            this.buttonGo.UseVisualStyleBackColor = true;
            this.buttonGo.Click += new System.EventHandler(this.buttonGo_Click);

            this.listViewFiles.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.columnHeaderName, this.columnHeaderType, this.columnHeaderSize, this.columnHeaderModified, this.columnHeaderAttributes});
            this.listViewFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.listViewFiles.FullRowSelect = true;
            this.listViewFiles.GridLines = true;
            this.listViewFiles.HideSelection = false;
            this.listViewFiles.Location = new System.Drawing.Point(20, 90);
            this.listViewFiles.Name = "listViewFiles";
            this.listViewFiles.Size = new System.Drawing.Size(880, 380);
            this.listViewFiles.TabIndex = 4;
            this.listViewFiles.UseCompatibleStateImageBehavior = false;
            this.listViewFiles.View = System.Windows.Forms.View.Details;
            this.listViewFiles.SelectedIndexChanged += new System.EventHandler(this.listViewFiles_SelectedIndexChanged);
            this.listViewFiles.DoubleClick += new System.EventHandler(this.listViewFiles_DoubleClick);

            this.columnHeaderName.Text = "Имя";
            this.columnHeaderName.Width = 300;
            this.columnHeaderType.Text = "Тип";
            this.columnHeaderType.Width = 90;
            this.columnHeaderSize.Text = "Размер";
            this.columnHeaderSize.Width = 100;
            this.columnHeaderModified.Text = "Изменён";
            this.columnHeaderModified.Width = 160;
            this.columnHeaderAttributes.Text = "Атрибуты";
            this.columnHeaderAttributes.Width = 210;

            this.buttonCreateFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonCreateFolder.Location = new System.Drawing.Point(20, 485);
            this.buttonCreateFolder.Name = "buttonCreateFolder";
            this.buttonCreateFolder.Size = new System.Drawing.Size(160, 36);
            this.buttonCreateFolder.TabIndex = 5;
            this.buttonCreateFolder.Text = "Создать папку";
            this.buttonCreateFolder.UseVisualStyleBackColor = true;
            this.buttonCreateFolder.Click += new System.EventHandler(this.buttonCreateFolder_Click);

            this.buttonCreateFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonCreateFile.Location = new System.Drawing.Point(190, 485);
            this.buttonCreateFile.Name = "buttonCreateFile";
            this.buttonCreateFile.Size = new System.Drawing.Size(160, 36);
            this.buttonCreateFile.TabIndex = 6;
            this.buttonCreateFile.Text = "Создать файл";
            this.buttonCreateFile.UseVisualStyleBackColor = true;
            this.buttonCreateFile.Click += new System.EventHandler(this.buttonCreateFile_Click);

            this.buttonRename.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonRename.Location = new System.Drawing.Point(360, 485);
            this.buttonRename.Name = "buttonRename";
            this.buttonRename.Size = new System.Drawing.Size(160, 36);
            this.buttonRename.TabIndex = 7;
            this.buttonRename.Text = "Переименовать";
            this.buttonRename.UseVisualStyleBackColor = true;
            this.buttonRename.Click += new System.EventHandler(this.buttonRename_Click);

            this.buttonDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonDelete.Location = new System.Drawing.Point(530, 485);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(160, 36);
            this.buttonDelete.TabIndex = 8;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);

            this.checkBoxReadOnly.AutoSize = true;
            this.checkBoxReadOnly.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.checkBoxReadOnly.Location = new System.Drawing.Point(20, 540);
            this.checkBoxReadOnly.Name = "checkBoxReadOnly";
            this.checkBoxReadOnly.Size = new System.Drawing.Size(145, 24);
            this.checkBoxReadOnly.TabIndex = 9;
            this.checkBoxReadOnly.Text = "Только чтение";
            this.checkBoxReadOnly.UseVisualStyleBackColor = true;

            this.checkBoxHidden.AutoSize = true;
            this.checkBoxHidden.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.checkBoxHidden.Location = new System.Drawing.Point(190, 540);
            this.checkBoxHidden.Name = "checkBoxHidden";
            this.checkBoxHidden.Size = new System.Drawing.Size(100, 24);
            this.checkBoxHidden.TabIndex = 10;
            this.checkBoxHidden.Text = "Скрытый";
            this.checkBoxHidden.UseVisualStyleBackColor = true;

            this.checkBoxArchive.AutoSize = true;
            this.checkBoxArchive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.checkBoxArchive.Location = new System.Drawing.Point(310, 540);
            this.checkBoxArchive.Name = "checkBoxArchive";
            this.checkBoxArchive.Size = new System.Drawing.Size(110, 24);
            this.checkBoxArchive.TabIndex = 11;
            this.checkBoxArchive.Text = "Архивный";
            this.checkBoxArchive.UseVisualStyleBackColor = true;

            this.checkBoxSystem.AutoSize = true;
            this.checkBoxSystem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.checkBoxSystem.Location = new System.Drawing.Point(440, 540);
            this.checkBoxSystem.Name = "checkBoxSystem";
            this.checkBoxSystem.Size = new System.Drawing.Size(110, 24);
            this.checkBoxSystem.TabIndex = 12;
            this.checkBoxSystem.Text = "Системный";
            this.checkBoxSystem.UseVisualStyleBackColor = true;

            this.buttonApplyAttributes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.buttonApplyAttributes.Location = new System.Drawing.Point(570, 533);
            this.buttonApplyAttributes.Name = "buttonApplyAttributes";
            this.buttonApplyAttributes.Size = new System.Drawing.Size(220, 36);
            this.buttonApplyAttributes.TabIndex = 13;
            this.buttonApplyAttributes.Text = "Применить атрибуты";
            this.buttonApplyAttributes.UseVisualStyleBackColor = true;
            this.buttonApplyAttributes.Click += new System.EventHandler(this.buttonApplyAttributes_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 585);
            this.Controls.Add(this.buttonApplyAttributes);
            this.Controls.Add(this.checkBoxSystem);
            this.Controls.Add(this.checkBoxArchive);
            this.Controls.Add(this.checkBoxHidden);
            this.Controls.Add(this.checkBoxReadOnly);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonRename);
            this.Controls.Add(this.buttonCreateFile);
            this.Controls.Add(this.buttonCreateFolder);
            this.Controls.Add(this.listViewFiles);
            this.Controls.Add(this.buttonGo);
            this.Controls.Add(this.buttonUp);
            this.Controls.Add(this.buttonBrowse);
            this.Controls.Add(this.textBoxPath);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Файлы, атрибуты и каталоги";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
