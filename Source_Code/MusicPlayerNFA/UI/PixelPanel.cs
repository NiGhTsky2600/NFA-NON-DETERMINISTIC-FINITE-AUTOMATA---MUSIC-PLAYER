using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>A beveled pixel panel with a hard border and drop shadow.</summary>
    public class PixelPanel : Panel
    {
        private Color _fillColor = PixelTheme.Panel;
        private Color _borderColor = PixelTheme.Border;
        private int _borderThickness = 2;
        private bool _showShadow = true;
        private bool _showInnerBorder = true;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderThickness
        {
            get => _borderThickness;
            set { _borderThickness = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowShadow
        {
            get => _showShadow;
            set { _showShadow = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowInnerBorder
        {
            get => _showInnerBorder;
            set { _showInnerBorder = value; Invalidate(); }
        }

        public PixelPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Background;
            Padding = new Padding(6);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            int shadow = _showShadow ? 5 : 0;
            var face = new Rectangle(
                0,
                0,
                System.Math.Max(1, Width - shadow),
                System.Math.Max(1, Height - shadow));

            PixelSurface.Panel(g, face, _fillColor, _borderColor, shadow, _showInnerBorder);

            if (_borderThickness > 2)
                PixelSurface.Border(g, face, _borderColor, _borderThickness);
        }
    }
}
