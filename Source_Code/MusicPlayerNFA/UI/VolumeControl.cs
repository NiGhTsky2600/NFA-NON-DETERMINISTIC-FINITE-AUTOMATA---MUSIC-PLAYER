using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Pixel speaker + clickable volume slider.</summary>
    public class VolumeControl : Control
    {
        private double _value = 0.65;
        private bool _dragging;
        private Color _fillColor = PixelTheme.Teal;
        private Color _thumbColor = PixelTheme.Rose;

        public event EventHandler<double>? VolumeChanged;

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

        public VolumeControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Panel;
            Size = new Size(480, 22);
            Cursor = Cursors.Hand;
        }

        private Rectangle BarRectangle() => new(34, 3, 380, 16);

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                Capture = true;
                SetFromX(e.X);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _dragging = false;
            Capture = false;
            base.OnMouseUp(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_dragging)
                SetFromX(e.X);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Value = _value + (e.Delta > 0 ? 0.05 : -0.05);
            VolumeChanged?.Invoke(this, _value);
        }

        private void SetFromX(int x)
        {
            Rectangle bar = BarRectangle();
            double fraction = (x - bar.X - 3) / (double)Math.Max(1, bar.Width - 6);
            Value = Math.Clamp(fraction, 0, 1);
            VolumeChanged?.Invoke(this, _value);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            PixelIcons.Draw(g, PixelIcon.Speaker, new Rectangle(0, 0, 22, 22), _fillColor);

            Rectangle bar = BarRectangle();
            PixelSurface.Fill(g, PixelTheme.PanelDark, bar);
            PixelSurface.Border(g, bar, PixelTheme.Border, 2);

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
            PixelSurface.Fill(g, _thumbColor, thumbX - 2, 0, 5, Height);

            string percent = ((int)Math.Round(_value * 100)).ToString();
            PixelFont.Draw(g, percent, 426, 4, 2, PixelTheme.TextDim);
        }
    }
}
