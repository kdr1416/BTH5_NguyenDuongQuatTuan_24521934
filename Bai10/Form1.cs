using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bai10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadComboBox();
            cboDaskStyle.SelectedIndexChanged += ReDraw;
            cboDashCap.SelectedIndexChanged += ReDraw;
            cboLineJoin.SelectedIndexChanged += ReDraw;
            cboStartCap.SelectedIndexChanged += ReDraw;
            cboEndCap.SelectedIndexChanged += ReDraw;
            cboWidth.SelectedIndexChanged += ReDraw;
        }

        private void LoadComboBox()
        {
            cboDaskStyle.DataSource = Enum.GetValues(typeof(DashStyle));
            cboDashCap.DataSource = Enum.GetValues(typeof(DashCap));
            cboLineJoin.DataSource = Enum.GetValues(typeof(LineJoin));
            cboStartCap.DataSource = Enum.GetValues(typeof(LineCap));
            cboEndCap.DataSource = Enum.GetValues(typeof(LineCap));
            for(int i = 1; i <= 20; i++)
            {
                cboWidth.Items.Add(i);
            }
            cboWidth.SelectedIndex = 0;
        }


        private void ReDraw(object sender, EventArgs e)
        {
            panelPaint.Invalidate();
        }

        private void panelDraw_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.Red);
            pen.DashStyle = (DashStyle)cboDaskStyle.SelectedItem;
            pen.DashCap = (DashCap)cboDashCap.SelectedItem;
            pen.LineJoin = (LineJoin)cboLineJoin.SelectedItem;
            pen.StartCap = (LineCap)cboStartCap.SelectedItem;
            pen.EndCap = (LineCap)cboEndCap.SelectedItem;
            pen.Width = Convert.ToSingle(cboWidth.SelectedItem);

            int w = panelPaint.ClientSize.Width;
            int h = panelPaint.ClientSize.Height;
            int pad = 50;
            if (w < pad * 2 || h < pad * 2) return;

            Point p1 = new Point(pad, h/2);           // Góc trái trên
            Point p2 = new Point(w / 2, h - pad);     // Đỉnh nhọn ở giữa dưới
            Point p3 = new Point(w - pad, h/2);       // Góc phải trên

            Point[] points = { p1, p2, p3 };
            g.DrawLines(pen, points);

            Point pStart = new Point(pad, pad);
            Point pEnd = new Point(w/2 - pad, h/2 - pad);

            g.DrawLine(pen, pStart, pEnd);
        }
    }
}
