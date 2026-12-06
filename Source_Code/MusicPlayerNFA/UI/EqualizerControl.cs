using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Animated two-tone pixel equalizer (decorative).</summary>
    public class EqualizerControl : Control
    {
        private static readonly int[] BaseHeights =
        {
            42, 68, 104, 80, 120, 92, 54, 128, 110, 72,
            136, 96, 60, 118, 88, 132, 70, 46
        };

        private readonly System.Windows.Forms.Timer _timer;
        private double _phase;
        private bool _active = true;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Active
        {
            get => _active;
            set
            {
                if (_active == value)
                    return;

                _active = value;
                if (_active)
                    _timer.Start();
                else
                    _timer.Stop();

                Invalidate();
            }
        }

        public EqualizerControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Panel;
            Size = new Size(360, 128);

            _timer = new System.Windows.Forms.Timer { Interval = 90 };
            _timer.Tick += (_, _) =>
            {
                _phase += 0.35;
                Invalidate();
            };
            _timer.Start();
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

            var area = new Rectangle(0, 0, Width, Height);
            PixelSurface.Fill(g, PixelTheme.PanelDark, area);
            PixelSurface.Border(g, area, PixelTheme.Border, 2);

            int baseline = area.Bottom - 12;
            const int barWidth = 12;
            const int gap = 7;
            int total = BaseHeights.Length * barWidth + (BaseHeights.Length - 1) * gap;
            int startX = area.X + (area.Width - total) / 2;
            int maxHeight = area.Height - 18;

            using var teal = new SolidBrush(PixelTheme.Teal);
            using var rose = new SolidBrush(PixelTheme.Rose);

            for (int i = 0; i < BaseHeights.Length; i++)
            {
                int x = startX + i * (barWidth + gap);
                int height = Math.Min(BaseHeights[i], maxHeight);

                if (_active)
                {
                    height += (int)(Math.Sin(_phase + i * 0.55) * 7);
                    height = Math.Clamp(height, 10, maxHeight);
                }

                int levels = Math.Max(1, height / 7);
                for (int level = 0; level < levels; level++)
                {
                    int y = baseline - (level + 1) * 7;
                    double fraction = levels <= 1 ? 0 : (double)level / (levels - 1);
                    g.FillRectangle(fraction < 0.5 ? teal : rose, x, y, barWidth, 5);
                }
            }

            using (var pen = new Pen(Color.FromArgb(70, PixelTheme.Border), 1f))
                g.DrawLine(pen, area.X + 8, baseline + 2, area.Right - 8, baseline + 2);

            PixelSurface.Scanlines(g, area, 10, 3);
        }
    }
}
