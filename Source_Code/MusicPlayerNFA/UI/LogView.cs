using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Scrolling pixel transition log used by the live window.</summary>
    public class LogView : Control
    {
        private sealed class Entry
        {
            public string Command = string.Empty;
            public string Text = string.Empty;
        }

        private const int RowHeight = 22;
        private readonly List<Entry> _entries = new();
        private int _scroll;

        public LogView()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.PanelDark;
        }

        public void AddEntry(string command, string text)
        {
            _entries.Add(new Entry { Command = command, Text = text });
            if (_entries.Count > 500)
                _entries.RemoveAt(0);

            _scroll = 0;
            Invalidate();
        }

        public void Clear()
        {
            _entries.Clear();
            _scroll = 0;
            Invalidate();
        }

        private int VisibleRows() => Math.Max(1, Height / RowHeight);

        private int MaxScroll() => Math.Max(0, _entries.Count - VisibleRows());

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            _scroll = Math.Clamp(_scroll + (e.Delta > 0 ? 1 : -1), 0, MaxScroll());
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            if (_entries.Count == 0)
            {
                PixelFont.Draw(g, "NO TRANSITIONS YET", 8, 8, 1, PixelTheme.TextDim);
                return;
            }

            int rows = VisibleRows();
            _scroll = Math.Clamp(_scroll, 0, MaxScroll());
            int start = Math.Max(0, _entries.Count - rows - _scroll);
            int count = Math.Min(rows, _entries.Count - start);

            for (int i = 0; i < count; i++)
            {
                Entry entry = _entries[start + i];
                int y = i * RowHeight;

                if (i % 2 == 0)
                    PixelSurface.Fill(g, PixelSurface.Blend(PixelTheme.PanelDark, PixelTheme.Border, 0.10), 0, y, Width, RowHeight);

                PixelFont.Draw(g, entry.Command, 4, y + 7, 1, PixelTheme.Teal);
                PixelFont.Draw(g, PixelFont.Fit(entry.Text, Math.Max(0, Width - 112), 1), 108, y + 7, 1, PixelTheme.Text);
            }

            int max = MaxScroll();
            if (max > 0)
            {
                int trackX = Width - 5;
                PixelSurface.Fill(g, PixelTheme.PanelDark, trackX, 0, 5, Height);
                int thumbHeight = Math.Max(18, Height * rows / _entries.Count);
                int thumbY = (Height - thumbHeight) * (max - _scroll) / max;
                PixelSurface.Fill(g, PixelTheme.PanelLight, trackX, thumbY, 5, thumbHeight);
            }
        }
    }
}
