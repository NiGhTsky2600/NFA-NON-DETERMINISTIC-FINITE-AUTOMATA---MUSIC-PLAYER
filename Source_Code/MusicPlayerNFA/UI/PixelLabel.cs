using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Label drawn with the built-in 5x7 pixel font.</summary>
    public class PixelLabel : Control
    {
        private Color _textColor = PixelTheme.Text;
        private int _textScale = 2;
        private ContentAlignment _textAlign = ContentAlignment.MiddleLeft;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TextColor
        {
            get => _textColor;
            set { _textColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TextScale
        {
            get => _textScale;
            set { _textScale = Math.Max(1, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ContentAlignment TextAlign
        {
            get => _textAlign;
            set { _textAlign = value; Invalidate(); }
        }

        public PixelLabel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor, true);

            BackColor = PixelTheme.Background;
            ForeColor = PixelTheme.Text;
            Size = new Size(120, 20);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

            if (BackColor.A >= 255)
                g.Clear(BackColor);
            else if (Parent != null && Parent.BackColor.A >= 255)
                g.Clear(Parent.BackColor);

            int w = PixelFont.Measure(Text, _textScale);
            int h = PixelFont.LineHeight(_textScale);

            int x = _textAlign switch
            {
                ContentAlignment.TopCenter or ContentAlignment.MiddleCenter or ContentAlignment.BottomCenter
                    => (Width - w) / 2,
                ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight
                    => Width - w,
                _ => 0
            };

            int y = _textAlign switch
            {
                ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight
                    => Height - h,
                ContentAlignment.MiddleLeft or ContentAlignment.MiddleCenter or ContentAlignment.MiddleRight
                    => (Height - h) / 2,
                _ => 0
            };

            PixelFont.Draw(g, Text, x, y, _textScale, _textColor);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            _textColor = ForeColor;
            Invalidate();
            base.OnForeColorChanged(e);
        }
    }
}
