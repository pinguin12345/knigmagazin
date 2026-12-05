using System;
using System.Windows.Forms;

namespace Shoes
{
    public partial class SystemForm : Form
    {
        public SystemForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private void buttonSystemInfo_Click(object sender, EventArgs e)
        {
            using (var form = new SystemInfoForm())
            {
                form.ShowDialog();
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            using (var form = new PrintForm())
            {
                form.ShowDialog();
            }
        }

        private void buttonScanner_Click(object sender, EventArgs e)
        {
            using (var form = new ScannerForm())
            {
                form.ShowDialog();
            }
        }

        private void buttonFiles_Click(object sender, EventArgs e)
        {
            using (var form = new FileForm())
            {
                form.ShowDialog();
            }
        }

        private void buttonProcesses_Click(object sender, EventArgs e)
        {
            using (var form = new ProcessForm())
            {
                form.ShowDialog();
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
