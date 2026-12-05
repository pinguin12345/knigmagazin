using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Shoes
{
    public partial class FileForm : Form
    {
        public FileForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
            LoadFolder(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
        }

        private void LoadFolder(string path)
        {
            try
            {
                listViewFiles.Items.Clear();
                DirectoryInfo directory = new DirectoryInfo(path);

                foreach (DirectoryInfo folder in directory.GetDirectories())
                {
                    ListViewItem item = new ListViewItem(folder.Name);
                    item.SubItems.Add("Папка");
                    item.SubItems.Add("");
                    item.SubItems.Add(folder.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    item.SubItems.Add(folder.Attributes.ToString());
                    item.Tag = folder.FullName;
                    listViewFiles.Items.Add(item);
                }

                foreach (FileInfo file in directory.GetFiles())
                {
                    ListViewItem item = new ListViewItem(file.Name);
                    item.SubItems.Add(file.Extension);
                    item.SubItems.Add((file.Length / 1024) + " КБ");
                    item.SubItems.Add(file.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    item.SubItems.Add(file.Attributes.ToString());
                    item.Tag = file.FullName;
                    listViewFiles.Items.Add(item);
                }

                textBoxPath.Text = path;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть папку: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadFolder(dialog.SelectedPath);
                }
            }
        }

        private void buttonUp_Click(object sender, EventArgs e)
        {
            DirectoryInfo parent = Directory.GetParent(textBoxPath.Text);
            if (parent != null)
            {
                LoadFolder(parent.FullName);
            }
        }

        private void buttonGo_Click(object sender, EventArgs e)
        {
            LoadFolder(textBoxPath.Text);
        }

        private void buttonCreateFolder_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Имя папки:", "Создание папки", "Новая папка");
            if (string.IsNullOrWhiteSpace(name)) return;

            try
            {
                Directory.CreateDirectory(Path.Combine(textBoxPath.Text, name));
                LoadFolder(textBoxPath.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось создать папку: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCreateFile_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Имя файла:", "Создание файла", "Новый файл.txt");
            if (string.IsNullOrWhiteSpace(name)) return;

            try
            {
                File.WriteAllText(Path.Combine(textBoxPath.Text, name), "");
                LoadFolder(textBoxPath.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось создать файл: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonRename_Click(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            string path = listViewFiles.SelectedItems[0].Tag.ToString();
            string oldName = Path.GetFileName(path);
            string newName = Microsoft.VisualBasic.Interaction.InputBox("Новое имя:", "Переименование", oldName);
            if (string.IsNullOrWhiteSpace(newName) || newName == oldName) return;

            string newPath = Path.Combine(Path.GetDirectoryName(path), newName);
            try
            {
                if (Directory.Exists(path)) Directory.Move(path, newPath);
                else File.Move(path, newPath);
                LoadFolder(textBoxPath.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось переименовать: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            string path = listViewFiles.SelectedItems[0].Tag.ToString();
            if (MessageBox.Show("Удалить «" + Path.GetFileName(path) + "»?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                if (Directory.Exists(path)) Directory.Delete(path, true);
                else File.Delete(path);
                LoadFolder(textBoxPath.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static FileAttributes SetFlag(FileAttributes attributes, FileAttributes flag, bool enabled)
        {
            return enabled ? attributes | flag : attributes & ~flag;
        }

        private void buttonApplyAttributes_Click(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите файл или папку.", "Атрибуты", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string path = listViewFiles.SelectedItems[0].Tag.ToString();
            try
            {
                FileAttributes attributes = File.GetAttributes(path);
                attributes = SetFlag(attributes, FileAttributes.ReadOnly, checkBoxReadOnly.Checked);
                attributes = SetFlag(attributes, FileAttributes.Hidden, checkBoxHidden.Checked);
                attributes = SetFlag(attributes, FileAttributes.Archive, checkBoxArchive.Checked);
                attributes = SetFlag(attributes, FileAttributes.System, checkBoxSystem.Checked);
                File.SetAttributes(path, attributes);
                LoadFolder(textBoxPath.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить атрибуты: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listViewFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            string path = listViewFiles.SelectedItems[0].Tag.ToString();
            try
            {
                FileAttributes attributes = File.GetAttributes(path);
                checkBoxReadOnly.Checked = (attributes & FileAttributes.ReadOnly) != 0;
                checkBoxHidden.Checked = (attributes & FileAttributes.Hidden) != 0;
                checkBoxArchive.Checked = (attributes & FileAttributes.Archive) != 0;
                checkBoxSystem.Checked = (attributes & FileAttributes.System) != 0;
            }
            catch (Exception)
            {
                return;
            }
        }

        private void listViewFiles_DoubleClick(object sender, EventArgs e)
        {
            if (listViewFiles.SelectedItems.Count == 0) return;

            string path = listViewFiles.SelectedItems[0].Tag.ToString();
            if (Directory.Exists(path))
            {
                LoadFolder(path);
                return;
            }

            try
            {
                Process.Start(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть файл: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
