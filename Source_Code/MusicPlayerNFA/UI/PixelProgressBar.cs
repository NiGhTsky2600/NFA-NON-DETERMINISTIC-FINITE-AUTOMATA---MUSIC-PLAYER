using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Segmented retro seek bar; click or drag to seek.</summary>
    public class PixelProgressBar : Control
    {
        private double _value;
        private bool _hover;
        private Color _fillColor = PixelTheme.Teal;
        private Color _thumbColor = PixelTheme.Rose;
        private Color _borderColor = PixelTheme.Border;

        public event EventHandler<double>? SeekRequested;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Value
        {
            get => _value;
            set
            {
                _value = Math.Clamp(value, 0, 1);
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ThumbColor
        {
            get => _thumbColor;
            set { _thumbColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public PixelProgressBar()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Panel;
            Height = 26;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left)
                RequestSeek(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (e.Button == MouseButtons.Left)
                RequestSeek(e.X);
        }

        private void RequestSeek(int x)
        {
            var bar = BarRectangle();
            int inner = Math.Max(1, bar.Width - 6);
            double fraction = (x - bar.X - 3) / (double)inner;
            SeekRequested?.Invoke(this, Math.Clamp(fraction, 0, 1));
        }

        private Rectangle BarRectangle()
        {
            int inset = Math.Min(4, Math.Max(0, Height / 4));
            return new Rectangle(0, inset, Width, Math.Max(1, Height - inset * 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            Rectangle bar = BarRectangle();
            PixelSurface.Fill(g, PixelTheme.PanelDark, bar);
            PixelSurface.Border(g, bar, _hover ? _fillColor : _borderColor, 2);

            int innerX = bar.X + 3;
            int innerY = bar.Y + 3;
            int innerW = Math.Max(1, bar.Width - 6);
            int innerH = Math.Max(1, bar.Height - 6);
            int filled = (int)Math.Round(innerW * _value);

            if (filled > 0)
            {
                PixelSurface.Fill(g, _fillColor, innerX, innerY, filled, innerH);

                for (int x = innerX + 10; x < innerX + filled; x += 10)
                    PixelSurface.Fill(g, PixelTheme.PanelDark, x, innerY, 2, innerH);
            }

            int thumbX = innerX + filled;
            PixelSurface.Fill(g, _thumbColor, thumbX - 3, 0, 7, Height);
        }
    }
}
