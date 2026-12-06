using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Small glowing status dot.</summary>
    public class PixelDot : Control
    {
        private Color _dotColor = PixelTheme.Sage;
        private int _dotSize = 10;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color DotColor
        {
            get => _dotColor;
            set { _dotColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int DotSize
        {
            get => _dotSize;
            set { _dotSize = System.Math.Max(2, value); Invalidate(); }
        }

        public PixelDot()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Panel;
            Size = new Size(10, 10);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            int x = (Width - _dotSize) / 2;
            int y = (Height - _dotSize) / 2;

            using (var glow = new SolidBrush(Color.FromArgb(60, _dotColor)))
                g.FillEllipse(glow, x - 2, y - 2, _dotSize + 4, _dotSize + 4);

            using (var dot = new SolidBrush(_dotColor))
                g.FillEllipse(dot, x, y, _dotSize, _dotSize);
        }
    }
}
