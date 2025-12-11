using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadComboBoxShape();
        }
        private void LoadComboBoxShape()
        {
            cboShape.Items.AddRange(new string[]{
                "Circle",
                "Square",
                "Ellipse",
                "Pie",
                "Filled Circle",
                "Filled Square",
                "Filled Ellipse",
                "Filled Pie"});
            cboShape.SelectedIndex = 0;
        }

        private void cboShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Vùng vẽ hình (ở giữa form)
            int ClientW = this.ClientSize.Width;
            int ClientH = this.ClientSize.Height;
            Rectangle rect = new Rectangle(ClientH / 4, ClientH / 4, ClientW / 2, ClientH / 2);

            // Màu cho hình tô
            Brush fillBrush = new SolidBrush(Color.Maroon);
            Pen drawPen = new Pen(Color.Black, 2);

            string shape = cboShape.SelectedItem as string;
            if (string.IsNullOrEmpty(shape)) return;
            int side = Math.Min(rect.Width, rect.Height);
            Rectangle square = new Rectangle(rect.X, rect.Y, side, side);
            switch (shape)
            {
                case "Circle":
                    g.DrawEllipse(drawPen, square);
                    break;

                case "Square":
                    g.DrawRectangle(drawPen, square);
                    break;

                case "Ellipse":
                    g.DrawEllipse(drawPen, rect);
                    break;

                case "Pie":
                    g.DrawPie(drawPen, rect, 0, 270);
                    break;

                case "Filled Circle":
                    g.FillEllipse(fillBrush, square);
                    break;

                case "Filled Square":
                    g.FillRectangle(fillBrush, square);
                    break;

                case "Filled Ellipse":
                    g.FillEllipse(fillBrush, rect);
                    break;

                case "Filled Pie":
                    g.FillPie(fillBrush, rect, 0, 270);
                    break;
            }            
            fillBrush.Dispose();
            drawPen.Dispose();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}
