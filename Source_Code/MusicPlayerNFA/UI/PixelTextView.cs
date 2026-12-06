using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Scrollable pixel text view with simple word wrapping.</summary>
    public class PixelTextView : Control
    {
        private sealed class Line
        {
            public string Text = string.Empty;
            public int Scale = 1;
            public Color Color;
        }

        private readonly List<Line> _lines = new();
        private int _scroll;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int WrapWidth { get; set; }

        public PixelTextView()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.PanelDark;
        }

        public void Clear()
        {
            _lines.Clear();
            _scroll = 0;
            Invalidate();
        }

        public void AddLine(string text, int scale, Color color, bool wrap = true)
        {
            scale = Math.Max(1, scale);
            int width = WrapWidth > 0 ? WrapWidth : Math.Max(40, Width - 16);
            int maxChars = Math.Max(1, width / (PixelFont.Advance * scale));

            if (!wrap || text.Length <= maxChars)
            {
                _lines.Add(new Line { Text = text, Scale = scale, Color = color });
                return;
            }

            var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string current = string.Empty;

            foreach (string word in words)
            {
                string candidate = current.Length == 0 ? word : current + " " + word;

                if (candidate.Length <= maxChars)
                {
                    current = candidate;
                    continue;
                }

                if (current.Length > 0)
                    _lines.Add(new Line { Text = current, Scale = scale, Color = color });

                string remaining = word;
                while (remaining.Length > maxChars)
                {
                    _lines.Add(new Line { Text = remaining.Substring(0, maxChars), Scale = scale, Color = color });
                    remaining = remaining.Substring(maxChars);
                }

                current = remaining;
            }

            if (current.Length > 0)
                _lines.Add(new Line { Text = current, Scale = scale, Color = color });
        }

        private int MeasureContent()
        {
            int height = 8;
            foreach (Line line in _lines)
                height += PixelFont.LineHeight(line.Scale) + 4;

            return height;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            int max = Math.Max(0, MeasureContent() - Height);
            _scroll = Math.Clamp(_scroll + (e.Delta > 0 ? -28 : 28), 0, max);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            int contentHeight = MeasureContent();
            int maxScroll = Math.Max(0, contentHeight - Height + 8);
            _scroll = Math.Clamp(_scroll, 0, maxScroll);

            int y = 4 - _scroll;
            foreach (Line line in _lines)
            {
                int lineHeight = PixelFont.LineHeight(line.Scale);

                if (y + lineHeight >= 0 && y < Height)
                    PixelFont.Draw(g, line.Text, 8, y, line.Scale, line.Color);

                y += lineHeight + 4;
            }

            if (maxScroll > 0)
            {
                int trackX = Width - 6;
                PixelSurface.Fill(g, PixelTheme.PanelDark, trackX, 0, 6, Height);
                int thumbHeight = Math.Max(20, Height * Height / contentHeight);
                int thumbY = (Height - thumbHeight) * _scroll / maxScroll;
                PixelSurface.Fill(g, PixelTheme.PanelLight, trackX, thumbY, 6, thumbHeight);
            }
        }
    }
}
