using System;
using System.Drawing;
using System.IO;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bai11
{
    public partial class Form1 : Form
    {
        Color currentColor = Color.Black;
        string filePath = "dhuit.jpg";
        public Form1()
        {
            InitializeComponent();
            radLine.Checked = true;
            txtWid.Text = "5";
        }

        private Brush GetBrush()
        {
            if(radHatch.Checked)
            {
                return new HatchBrush(HatchStyle.BackwardDiagonal, currentColor, Color.White);
            }
            else if(radTexture.Checked)
            {
                if(File.Exists(filePath))
                {
                    Image img = Image.FromFile(filePath);
                    return new TextureBrush(img);
                }
                else
                {
                    MessageBox.Show("Texture file not found. Using solid brush instead.");
                    return new SolidBrush(currentColor);
                }
            }
            else // Solid
            {
                return new SolidBrush(currentColor);
            }
        }
        private void panelPaint_MouseClick(object sender, MouseEventArgs e)
        {
            Graphics g = panelPaint.CreateGraphics();
            if(!float.TryParse(txtWid.Text, out float width) || width <= 0)
            {
                MessageBox.Show("Invalid width value. Please enter a positive number.");
                return;
            }
            Pen pen = new Pen(currentColor, width);
            Brush brush = GetBrush();
            if (radLine.Checked)
            {
                g.DrawLine(pen, e.X - 20, e.Y - 20, e.X + 20, e.Y + 20);
                
            }
            else if (radRec.Checked)
            {
                g.DrawRectangle(pen, e.X - 20, e.Y - 20, 40, 40);
                g.FillRectangle(brush, e.X - 20, e.Y - 20, 40, 40);
            }
            else if (radEllipse.Checked)
            {
                g.DrawEllipse(pen, e.X - 20, e.Y - 20, 40, 40);
                g.FillEllipse(brush, e.X - 20, e.Y - 20, 40, 40);
            }
        }

        private void btnColor_Click_1(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                currentColor = cd.Color;
                btnColor.BackColor = currentColor;
            }
        }
    }
}
