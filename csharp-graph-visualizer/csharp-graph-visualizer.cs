using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace GraphVariant7
{
    public partial class Form1 : Form
    {
        Bitmap bmp;

        double a = 1;
        double b = -2;
        double c = 1;

        int scale = 30;

        public Form1()
        {
            InitializeComponent();

            buttonDraw.Click += buttonDraw_Click;
            buttonPrint.Click += buttonPrint_Click;
        }

        private void buttonDraw_Click(object sender, EventArgs e)
        {
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            int w = bmp.Width;
            int h = bmp.Height;

            int x0 = 40;
            int y0 = h - 40;

            Pen axisPen = new Pen(Color.Black, 2);
            Pen graphPen = new Pen(Color.Red, 2);

            g.DrawLine(axisPen, x0, y0, w - 10, y0);
            g.DrawLine(axisPen, x0, y0, x0, 10);

            g.DrawString("X", Font, Brushes.Black, w - 30, y0 + 5);
            g.DrawString("Y", Font, Brushes.Black, x0 - 20, 10);

            Point? prev = null;

            for (int x = 1; x <= 10; x++)
            {
                double y = a * x * x + b * x + c;

                int px = x0 + x * scale;
                int py = y0 - (int)(y * scale);

                if (prev != null)
                    g.DrawLine(graphPen, prev.Value, new Point(px, py));

                prev = new Point(px, py);
            }

            g.DrawString($"f(x) = {a}x² + {b}x + {c}", Font, Brushes.Blue, 50, 20);
            pictureBox1.Image = bmp;
        }

        private void buttonPrint_Click(object sender, EventArgs e)
        {
            if (bmp == null)
            {
                MessageBox.Show("Сначала постройте график!");
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += PrintPage;

            PrintPreviewDialog dlg = new PrintPreviewDialog();
            dlg.Document = pd;
            dlg.ShowDialog();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            if (bmp != null)
                e.Graphics.DrawImage(bmp, 0, 0);
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose(); 
                pictureBox1.Image = null;
            }

            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            pictureBox1.Image = bmp;
        }
    }
}