using System;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Shoes
{
    public partial class SystemInfoForm : Form
    {
        public SystemInfoForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private void SystemInfoForm_Load(object sender, EventArgs e)
        {
            RefreshInfo();
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            RefreshInfo();
        }

        private void RefreshInfo()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("КОМПЬЮТЕР");
                sb.AppendLine("Имя: " + Environment.MachineName);
                sb.AppendLine("Пользователь: " + Environment.UserName);
                sb.AppendLine("Система: " + Environment.OSVersion.VersionString);
                sb.AppendLine("64-разрядная: " + (Environment.Is64BitOperatingSystem ? "да" : "нет"));
                sb.AppendLine();

                sb.AppendLine("ПРОЦЕССОР");
                object cpuName = Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString", null);
                sb.AppendLine("Модель: " + (cpuName == null ? "не определена" : cpuName.ToString().Trim()));
                sb.AppendLine("Ядер: " + Environment.ProcessorCount);
                sb.AppendLine();

                sb.AppendLine("ДИСКИ");
                foreach (DriveInfo drive in DriveInfo.GetDrives())
                {
                    if (!drive.IsReady) continue;
                    double total = drive.TotalSize / 1073741824.0;
                    double free = drive.AvailableFreeSpace / 1073741824.0;
                    sb.AppendLine(drive.Name + "  " + drive.DriveType + "  " + drive.DriveFormat +
                        "  всего " + total.ToString("0.0") + " ГБ, свободно " + free.ToString("0.0") + " ГБ");
                }
                sb.AppendLine();

                sb.AppendLine("ПРИНТЕРЫ");
                PrinterSettings printer = new PrinterSettings();
                foreach (string name in PrinterSettings.InstalledPrinters)
                {
                    sb.AppendLine(name + (name == printer.PrinterName ? "  (по умолчанию)" : ""));
                }

                textBoxInfo.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось опросить систему: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
