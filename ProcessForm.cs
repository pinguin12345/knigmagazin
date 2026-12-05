using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace Shoes
{
    public partial class ProcessForm : Form
    {
        public ProcessForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private void ProcessForm_Load(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void LoadProcesses()
        {
            listViewProcesses.Items.Clear();

            foreach (Process process in Process.GetProcesses().OrderBy(p => p.ProcessName))
            {
                ListViewItem item = new ListViewItem(process.ProcessName);
                item.SubItems.Add(process.Id.ToString());
                item.SubItems.Add((process.WorkingSet64 / 1048576) + " МБ");

                string started = "-";
                try
                {
                    started = process.StartTime.ToString("dd.MM.yyyy HH:mm");
                }
                catch (Exception)
                {
                }
                item.SubItems.Add(started);
                item.Tag = process.Id;
                listViewProcesses.Items.Add(item);
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void buttonKill_Click(object sender, EventArgs e)
        {
            if (listViewProcesses.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите процесс.", "Процессы", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = (int)listViewProcesses.SelectedItems[0].Tag;
            string name = listViewProcesses.SelectedItems[0].Text;
            if (MessageBox.Show("Завершить процесс «" + name + "»?", "Завершение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                Process.GetProcessById(id).Kill();
                LoadProcesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось завершить процесс: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Программы (*.exe)|*.exe";
                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Process.Start(dialog.FileName);
                    LoadProcesses();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось запустить программу: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
