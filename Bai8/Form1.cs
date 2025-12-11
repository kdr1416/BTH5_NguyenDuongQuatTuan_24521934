using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bai8
{
    public partial class frmClock : Form
    {
        public frmClock()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void frmClock_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.Black;
        }

        private void frmClock_Paint(object sender, PaintEventArgs e)
        {

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; // Chống răng cưa

            // Vùng vẽ hình tròn lớn nhất với margin
            int margin = 24;
            float d = Math.Min(ClientSize.Width, ClientSize.Height) - 2 * margin;
            if (d <= 0) return;

            float cx = ClientSize.Width / 2f;
            float cy = ClientSize.Height / 2f;
            float R = d / 2f;

            // Hàm vẽ n chấm đều quanh vòng tròn (bắt đầu tại 12h)
            Action<int, float, Brush> drawDots = (dots, dotDiameter, brush) =>
            {
                for (int k = 0; k < dots; k++)
                {
                    // Góc k: 0..(dots-1) — bắt đầu tại 12h (trên đỉnh) => -90°
                    double theta = (2 * Math.PI * k / dots) - Math.PI / 2.0;
                    float x = cx + R * (float)Math.Cos(theta);
                    float y = cy + R * (float)Math.Sin(theta);
                    g.FillEllipse(brush, x - dotDiameter / 2f, y - dotDiameter / 2f, dotDiameter, dotDiameter);
                }
            };

            // Kích thước chấm: tỉ lệ theo chu vi để nhìn cân đối ở mọi size
            float C = (float)(Math.PI * d);
            float secDot = Math.Max(2f, (C / 60f) * 0.25f);  // chấm giây (nhỏ hơn)
            float minDot = Math.Max(secDot * 3f, 4f);      // chấm phút (to hơn)

            using (var secBrush = new SolidBrush(Color.White)) // xanh nhạt
            using (var minBrush = new SolidBrush(Color.White)) // vàng ấm
            {
                drawDots(60, secDot, secBrush);  // vòng 60 chấm (giây)
                drawDots(12, minDot, minBrush);  // vòng 12 chấm (phút)
            }

            //Kim giây
            DateTime now = DateTime.Now;
            float secAngle = (now.Second / 60f) * 360f - 90f; //bắt đầu từ 12h
            float secLength = R * 0.8f; // độ dài kim giây
            float secX = cx + secLength * (float)Math.Cos(secAngle * Math.PI / 180f);
            float secY = cy + secLength * (float)Math.Sin(secAngle * Math.PI / 180f);
            using (Pen secPen = new Pen(Color.Red, Math.Max(1f, C / 500f)))
            {
                secPen.StartCap = LineCap.Round;
                secPen.EndCap = LineCap.Round;
                g.DrawLine(secPen, cx, cy, secX, secY);
            }
            //Kim phút            
            float minAngle = (now.Minute / 60f) * 360f - 90f; //bắt đầu từ 12h
            float minLength = R * 0.7f; // độ dài kim phút
            using (Pen minPen = new Pen(Color.White, Math.Max(2f, C / 500f)))
            {
                DrawHand(g, cx, cy, minAngle, minLength, minPen);
            }
            //Kim giờ
            float hourAngle = ((now.Hour % 12) / 12f) * 360f + (now.Minute / 60f) * 30f - 90f; //bắt đầu từ 12h
            float hourLength = R * 0.5f; // độ dài kim giờ
            using (Pen hourPen = new Pen(Color.White, Math.Max(3f, C / 500f)))
            {
                DrawHand(g, cx, cy, hourAngle, hourLength, hourPen);
            }
        }

        private static void DrawHand(Graphics g, float cx, float cy, float angleDeg, float length, Pen pen)
        {
            var sv = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(angleDeg);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            Point[] points = new Point[]
            {
                new Point(- (int)(length/10), 0),
                new Point(0, (int)length),
                new Point((int)(length/10), 0),
                new Point(0, -(int)length/8)
            };
            g.DrawPolygon(pen, points);
            g.Restore(sv);
        }



        private void frmClock_Resize(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                Invalidate();
            }
        }
    }
}
