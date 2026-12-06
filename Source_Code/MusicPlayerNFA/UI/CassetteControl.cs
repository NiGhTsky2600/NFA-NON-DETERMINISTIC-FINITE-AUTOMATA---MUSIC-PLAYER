using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Decorative pixel cassette whose reels spin while audio is playing.</summary>
    public class CassetteControl : Control
    {
        private readonly System.Windows.Forms.Timer _timer;
        private bool _spinning;
        private double _angle;
        private double _speed = 1;
        private int _direction = 1;
        private string _title = "NFA MIXTAPE";
        private string _subtitle = "SIDE A";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Spinning
        {
            get => _spinning;
            set
            {
                if (_spinning == value)
                    return;

                _spinning = value;
                if (_spinning)
                    _timer.Start();
                else
                    _timer.Stop();

                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double SpinSpeed
        {
            get => _speed;
            set { _speed = Math.Clamp(value, 0, 8); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SpinDirection
        {
            get => _direction;
            set => _direction = value < 0 ? -1 : 1;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title
        {
            get => _title;
            set { _title = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Subtitle
        {
            get => _subtitle;
            set { _subtitle = value; Invalidate(); }
        }

        public CassetteControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Panel;
            Size = new Size(360, 250);

            _timer = new System.Windows.Forms.Timer { Interval = 60 };
            _timer.Tick += (_, _) =>
            {
                _angle += 0.18 * _speed * _direction;
                Invalidate();
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _timer.Dispose();

            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            var body = new Rectangle(0, 0, Width, Height);
            PixelSurface.Fill(g, PixelTheme.PanelLight, body);
            PixelSurface.Border(g, body, PixelTheme.Border, 3);

            using (var highlight = new Pen(Color.FromArgb(90, Color.White), 1f))
            {
                g.DrawLine(highlight, body.X + 5, body.Y + 5, body.Right - 6, body.Y + 5);
                g.DrawLine(highlight, body.X + 5, body.Y + 5, body.X + 5, body.Bottom - 6);
            }

            var window = new Rectangle(20, 16, 320, 150);
            PixelSurface.Fill(g, PixelTheme.PanelDark, window);
            PixelSurface.Border(g, window, PixelTheme.Border, 2);

            using (var tape = new Pen(Color.FromArgb(40, 40, 60), 10f))
                g.DrawLine(tape, 92, 91, 268, 91);

            DrawReel(g, 92, 91, 36, PixelTheme.Teal, PixelTheme.TextDim, _angle);
            DrawReel(g, 268, 91, 36, PixelTheme.Rose, PixelTheme.TextDim, _angle);

            var label = new Rectangle(20, 174, 320, 56);
            PixelSurface.Fill(g, PixelTheme.PanelDark, label);
            PixelSurface.Border(g, label, PixelTheme.Border, 2);

            PixelFont.DrawCentered(g, _title, new Rectangle(label.X, label.Y + 9, label.Width, 14), 2, PixelTheme.Text);
            PixelFont.DrawCentered(g, _subtitle, new Rectangle(label.X, label.Y + 31, label.Width, 14), 2, PixelTheme.TextDim);

            PixelSurface.Fill(g, Color.FromArgb(50, 53, 92), 9, 238, 8, 8);
            PixelSurface.Fill(g, Color.FromArgb(50, 53, 92), 343, 238, 8, 8);

            PixelSurface.Scanlines(g, body, 10, 3);
        }

        private static void DrawReel(Graphics g, int cx, int cy, int radius, Color rim, Color hub, double angle)
        {
            using (var dark = new SolidBrush(Color.FromArgb(16, 16, 28)))
                g.FillEllipse(dark, cx - radius, cy - radius, radius * 2, radius * 2);

            using (var pen = new Pen(rim, 4f))
                g.DrawEllipse(pen, cx - radius, cy - radius, radius * 2, radius * 2);

            using (var pen = new Pen(Color.FromArgb(90, rim), 2f))
                g.DrawEllipse(pen, cx - radius + 9, cy - radius + 9, (radius - 9) * 2, (radius - 9) * 2);

            using (var spoke = new Pen(Color.FromArgb(150, rim), 2f))
            {
                for (int i = 0; i < 6; i++)
                {
                    double a = i * Math.PI / 3 + angle + 0.35;
                    int x = cx + (int)(Math.Cos(a) * (radius - 12));
                    int y = cy + (int)(Math.Sin(a) * (radius - 12));
                    g.DrawLine(spoke, cx, cy, x, y);
                }
            }

            using (var tooth = new SolidBrush(rim))
            {
                for (int i = 0; i < 8; i++)
                {
                    double a = i * Math.PI / 4 + angle;
                    int x = cx + (int)(Math.Cos(a) * (radius + 3));
                    int y = cy + (int)(Math.Sin(a) * (radius + 3));
                    g.FillRectangle(tooth, x - 2, y - 2, 4, 4);
                }
            }

            using (var brush = new SolidBrush(hub))
                g.FillEllipse(brush, cx - 8, cy - 8, 16, 16);

            using (var brush = new SolidBrush(PixelTheme.Background))
                g.FillEllipse(brush, cx - 3, cy - 3, 6, 6);
        }
    }
}
