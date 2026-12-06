using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Owner-drawn chunky retro button with optional pixel icon and label.</summary>
    public class PixelButton : Button
    {
        private bool _hover;
        private bool _pressed;
        private bool _filled;
        private bool _showText = true;
        private int _iconSize;
        private int _textScale = 2;
        private int _borderWidth = 2;
        private int _shadowOffset = 4;
        private Color _baseColor = PixelTheme.PanelLight;
        private Color _accentColor = PixelTheme.Teal;
        private PixelIcon _icon = PixelIcon.None;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BaseColor
        {
            get => _baseColor;
            set { _baseColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color AccentColor
        {
            get => _accentColor;
            set { _accentColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Filled
        {
            get => _filled;
            set { _filled = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowText
        {
            get => _showText;
            set { _showText = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TextScale
        {
            get => _textScale;
            set { _textScale = Math.Max(1, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IconSize
        {
            get => _iconSize;
            set { _iconSize = Math.Max(0, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderWidth
        {
            get => _borderWidth;
            set { _borderWidth = Math.Max(0, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ShadowOffset
        {
            get => _shadowOffset;
            set { _shadowOffset = Math.Max(0, value); Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PixelIcon Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); }
        }

        public PixelButton()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            TabStop = false;

            BackColor = PixelTheme.Background;
            ForeColor = PixelTheme.Text;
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
            _pressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            int w = Width;
            int h = Height;
            int shadow = Math.Min(_shadowOffset, Math.Min(w, h) / 4);
            int shift = _pressed ? Math.Max(1, shadow / 2) : 0;

            var face = new Rectangle(
                shift,
                shift,
                Math.Max(1, w - shadow - shift),
                Math.Max(1, h - shadow - shift));

            if (shadow > 0)
                PixelSurface.Fill(g, PixelTheme.Shadow, shadow, shadow, face.Width, face.Height);

            Color faceColor = !Enabled
                ? PixelTheme.PanelDark
                : _filled
                    ? (_hover ? PixelSurface.Blend(_accentColor, Color.White, 0.14) : _accentColor)
                    : (_hover ? PixelSurface.Blend(_baseColor, _accentColor, 0.24) : _baseColor);

            Color borderColor = !Enabled
                ? PixelTheme.PanelLight
                : _filled
                    ? PixelSurface.Blend(_accentColor, Color.White, 0.28)
                    : (_hover ? _accentColor : PixelTheme.Border);

            Color contentColor = !Enabled
                ? PixelTheme.TextDim
                : _filled
                    ? PixelTheme.Background
                    : _accentColor;

            PixelSurface.Fill(g, faceColor, face);
            PixelSurface.Border(g, face, borderColor, _borderWidth);

            if (_filled)
            {
                using var highlight = new Pen(Color.FromArgb(90, Color.White), 1f);
                g.DrawLine(highlight, face.X + 3, face.Y + 3, face.Right - 4, face.Y + 3);
                g.DrawLine(highlight, face.X + 3, face.Y + 3, face.X + 3, face.Bottom - 4);
            }

            DrawContent(g, face, contentColor);
        }

        private void DrawContent(Graphics g, Rectangle face, Color color)
        {
            if (_icon != PixelIcon.None && _showText)
            {
                int labelHeight = PixelFont.LineHeight(_textScale);
                int labelY = face.Bottom - labelHeight - 3;
                int iconArea = Math.Max(8, labelY - face.Y - 2);
                int size = _iconSize > 0
                    ? _iconSize
                    : Math.Max(8, (int)(Math.Min(face.Width - 12, iconArea) * 0.62));

                var iconRect = new Rectangle(
                    face.X + (face.Width - size) / 2,
                    face.Y + (iconArea - size) / 2,
                    size,
                    size);

                PixelIcons.Draw(g, _icon, iconRect, color);
                PixelFont.DrawCentered(g, Text, new Rectangle(face.X, labelY, face.Width, labelHeight), _textScale, color);
            }
            else if (_icon != PixelIcon.None)
            {
                int size = _iconSize > 0
                    ? _iconSize
                    : Math.Max(8, Math.Min(face.Width, face.Height) / 2);

                var iconRect = new Rectangle(
                    face.X + (face.Width - size) / 2,
                    face.Y + (face.Height - size) / 2,
                    size,
                    size);

                PixelIcons.Draw(g, _icon, iconRect, color);
            }
            else if (_showText)
            {
                PixelFont.DrawCentered(g, Text, face, _textScale, color);
            }
        }
    }
}
