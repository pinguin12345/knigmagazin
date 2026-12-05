using System;
using System.Drawing;
using System.Windows.Forms;

namespace Shoes
{
    public partial class ScannerForm : Form
    {
        private static readonly string[] L = { "0001101", "0011001", "0010011", "0111101", "0100011", "0110001", "0101111", "0111011", "0110111", "0001011" };
        private static readonly string[] G = { "0100111", "0110011", "0011011", "0100001", "0011101", "0111001", "0000101", "0010001", "0001001", "0010111" };
        private static readonly string[] R = { "1110010", "1100110", "1101100", "1000010", "1011100", "1001110", "1010000", "1000100", "1001000", "1110100" };
        private static readonly string[] Parity = { "LLLLLL", "LLGLGG", "LLGGLG", "LLGGGL", "LGLLGG", "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL" };

        private string scanBuffer = "";
        private int scanPosition;

        public ScannerForm()
        {
            InitializeComponent();
            AppIcon.Apply(this);
        }

        private static int CheckDigit(string first12)
        {
            int sum = 0;
            for (int i = 0; i < 12; i++)
            {
                sum += (first12[i] - '0') * (i % 2 == 0 ? 1 : 3);
            }
            return (10 - sum % 10) % 10;
        }

        private static bool IsValidIsbn(string code)
        {
            if (code.Length != 13) return false;
            for (int i = 0; i < 13; i++)
            {
                if (!char.IsDigit(code[i])) return false;
            }
            return CheckDigit(code.Substring(0, 12)) == code[12] - '0';
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            string code = "978";
            for (int i = 0; i < 9; i++)
            {
                code += random.Next(10);
            }
            code += CheckDigit(code);
            textBoxIsbn.Text = code;
        }

        private void buttonScan_Click(object sender, EventArgs e)
        {
            string code = textBoxIsbn.Text.Trim();
            if (!IsValidIsbn(code))
            {
                MessageBox.Show("Сначала сгенерируйте корректный ISBN.", "Сканер", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            scanBuffer = code;
            scanPosition = 0;
            textBoxIsbn.Clear();
            labelResult.Text = "Сканирование...";
            labelResult.ForeColor = Color.Black;
            timerScan.Start();
        }

        private void timerScan_Tick(object sender, EventArgs e)
        {
            if (scanPosition < scanBuffer.Length)
            {
                textBoxIsbn.AppendText(scanBuffer[scanPosition].ToString());
                scanPosition++;
                return;
            }
            timerScan.Stop();
            CheckCode();
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            CheckCode();
        }

        private void CheckCode()
        {
            string code = textBoxIsbn.Text.Trim();
            if (IsValidIsbn(code))
            {
                labelResult.Text = "ISBN " + code + " — корректен";
                labelResult.ForeColor = Color.Green;
            }
            else
            {
                labelResult.Text = "ISBN " + code + " — неверный код";
                labelResult.ForeColor = Color.Red;
            }
        }

        private void textBoxIsbn_TextChanged(object sender, EventArgs e)
        {
            DrawBarcode();
        }

        private void DrawBarcode()
        {
            if (pictureBoxBarcode.Image != null)
            {
                Image old = pictureBoxBarcode.Image;
                pictureBoxBarcode.Image = null;
                old.Dispose();
            }

            string code = textBoxIsbn.Text.Trim();
            if (code.Length != 13) return;
            for (int i = 0; i < 13; i++)
            {
                if (!char.IsDigit(code[i])) return;
            }

            Bitmap bitmap = new Bitmap(pictureBoxBarcode.Width, pictureBoxBarcode.Height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.White);

                string bits = "101";
                for (int i = 1; i <= 6; i++)
                {
                    int digit = code[i] - '0';
                    bits += Parity[code[0] - '0'][i - 1] == 'L' ? L[digit] : G[digit];
                }
                bits += "01010";
                for (int i = 7; i <= 12; i++)
                {
                    bits += R[code[i] - '0'];
                }
                bits += "101";

                float module = 600f / (bits.Length + 18);
                float left = 30 + 9 * module;
                for (int i = 0; i < bits.Length; i++)
                {
                    if (bits[i] == '1')
                    {
                        g.FillRectangle(Brushes.Black, left + i * module, 12, module, 104);
                    }
                }

                using (Font font = new Font("Consolas", 10))
                {
                    SizeF size = g.MeasureString(code, font);
                    g.DrawString(code, font, Brushes.Black, (bitmap.Width - size.Width) / 2, 124);
                }
            }

            pictureBoxBarcode.Image = bitmap;
        }
    }
}
