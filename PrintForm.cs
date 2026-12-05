using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Shoes
{
    public partial class PrintForm : Form
    {
        private List<string> lines = new List<string>();
        private int lineIndex;

        public PrintForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
            textBoxText.Text =
                "КНИЖНЫЙ МАГАЗИН «СТРАНИЦА»" + Environment.NewLine +
                Environment.NewLine +
                "Документ для печати" + Environment.NewLine +
                Environment.NewLine +
                "Этот текст можно изменить перед печатью." + Environment.NewLine +
                "Документ выводится на принтер или сохраняется в файл PDF." + Environment.NewLine +
                Environment.NewLine +
                "Дата: " + DateTime.Now.ToString("dd.MM.yyyy");
        }

        private void printDocument1_BeginPrint(object sender, PrintEventArgs e)
        {
            lines.Clear();
            lines.AddRange(textBoxText.Text.Replace("\r\n", "\n").Split('\n'));
            lineIndex = 0;
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Times New Roman", 12);
            float lineHeight = font.GetHeight(e.Graphics) + 4;
            float y = e.MarginBounds.Top;

            while (lineIndex < lines.Count && y + lineHeight < e.MarginBounds.Bottom)
            {
                e.Graphics.DrawString(lines[lineIndex], font, Brushes.Black, e.MarginBounds.Left, y);
                y += lineHeight;
                lineIndex++;
            }

            e.HasMorePages = lineIndex < lines.Count;
        }

        private void buttonPreview_Click(object sender, EventArgs e)
        {
            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = printDocument1;
                preview.Width = 900;
                preview.Height = 700;
                preview.ShowDialog();
            }
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            try
            {
                printDocument1.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось напечатать документ: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonPdf_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                printDocument1.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!printDocument1.PrinterSettings.IsValid)
                {
                    MessageBox.Show("Принтер «Microsoft Print to PDF» не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                printDocument1.PrinterSettings.PrintToFile = true;
                printDocument1.PrinterSettings.PrintFileName = saveFileDialog1.FileName;
                printDocument1.PrintController = new StandardPrintController();
                printDocument1.Print();

                MessageBox.Show("Документ сохранён: " + saveFileDialog1.FileName, "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить PDF: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
