using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Full-bleed transition history overlay shown above the deck.</summary>
    public class HistoryOverlay : Control
    {
        private sealed class Entry
        {
            public string Command = string.Empty;
            public string Text = string.Empty;
        }

        private const int RowHeight = 26;
        private const int HeaderHeight = 48;
        private const int FirstRowY = 78;

        private readonly List<Entry> _entries = new();
        private Rectangle _extraCloseArea = Rectangle.Empty;

        public event EventHandler? CloseRequested;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle ExtraCloseArea
        {
            get => _extraCloseArea;
            set => _extraCloseArea = value;
        }

        public HistoryOverlay()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Background;
            Size = new Size(992, 548);
            Visible = false;
        }

        public void Clear()
        {
            _entries.Clear();
            if (Visible)
                Invalidate();
        }

        public void AddEntry(string command, string text)
        {
            _entries.Add(new Entry { Command = command, Text = text });
            if (_entries.Count > 200)
                _entries.RemoveAt(0);

            if (Visible)
                Invalidate();
        }

        private Rectangle CloseRectangle() => new(Width - 52, 12, 28, 28);

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button != MouseButtons.Left)
                return;

            if (CloseRectangle().Contains(e.Location) ||
                (!_extraCloseArea.IsEmpty && _extraCloseArea.Contains(e.Location)))
            {
                CloseRequested?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            var r = new Rectangle(0, 0, Width, Height);
            PixelSurface.Fill(g, Color.FromArgb(13, 13, 24), r);
            PixelSurface.Border(g, r, PixelTheme.Rose, 3);

            PixelSurface.Fill(g, PixelTheme.PanelLight, r.X + 3, r.Y + 3, r.Width - 6, HeaderHeight);
            using (var pen = new Pen(PixelTheme.Border, 1f))
                g.DrawLine(pen, r.X + 3, r.Y + HeaderHeight + 3, r.Right - 3, r.Y + HeaderHeight + 3);

            PixelFont.Draw(g, "TRANSITION LOG", r.X + 24, r.Y + 18, 3, PixelTheme.Rose);

            Rectangle close = CloseRectangle();
            PixelSurface.Fill(g, PixelTheme.PanelDark, close);
            PixelSurface.Border(g, close, PixelTheme.Brick, 2);
            PixelIcons.Draw(g, PixelIcon.Close, new Rectangle(close.X + 6, close.Y + 6, close.Width - 12, close.Height - 12), PixelTheme.Brick);

            int maxRows = Math.Max(1, (Height - FirstRowY - 40) / RowHeight);
            int start = Math.Max(0, _entries.Count - maxRows);
            int count = Math.Min(maxRows, _entries.Count - start);
            int y = FirstRowY;
            int endY = y + count * RowHeight;

            using (var separator = new Pen(PixelTheme.Border, 1f))
                g.DrawLine(separator, r.X + 144, r.Y + 72, r.X + 144, endY - 6);

            for (int i = 0; i < count; i++)
            {
                Entry entry = _entries[start + i];

                if (i % 2 == 0)
                    PixelSurface.Fill(g, Color.FromArgb(18, 18, 32), r.X + 12, y - 4, r.Width - 24, 22);

                PixelFont.Draw(g, entry.Command, r.X + 24, y, 2, PixelTheme.Teal);
                PixelFont.Draw(g, PixelFont.Fit(entry.Text, Math.Max(0, r.Width - 180), 2), r.X + 156, y, 2, PixelTheme.Text);
                y += RowHeight;
            }

            PixelSurface.Fill(g, PixelTheme.Rose, r.X + 24, endY + 4, 80, 2);
            PixelFont.Draw(g, "CLICK LOG AGAIN TO CLOSE", r.X + 24, r.Bottom - 36, 2, PixelTheme.TextDim);

            PixelSurface.Scanlines(g, r, 12, 3);
        }
    }
}
