using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>Five compact LED chips showing which NFA states are active.</summary>
    public class PixelLedStrip : Control
    {
        private static readonly string[] States = { "Stop", "Play", "Pause", "Rewind", "Fast Forward" };
        private static readonly string[] Labels = { "STOP", "PLAY", "PAUSE", "REW", "FWD" };

        private readonly HashSet<string> _active = new(StringComparer.Ordinal);

        public PixelLedStrip()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.Panel;
            Size = new Size(498, 44);
        }

        public void SetStates(IEnumerable<string> states)
        {
            _active.Clear();
            foreach (string state in states)
                _active.Add(state);

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            const int chipWidth = 88;
            const int gap = 8;
            int total = States.Length * chipWidth + (States.Length - 1) * gap;
            int startX = (Width - total) / 2;

            for (int i = 0; i < States.Length; i++)
            {
                var chip = new Rectangle(startX + i * (chipWidth + gap), 0, chipWidth, Height);
                bool on = _active.Contains(States[i]);

                if (on)
                {
                    PixelSurface.Fill(g, PixelTheme.Sage, chip);
                    PixelSurface.Border(g, chip, PixelSurface.Blend(PixelTheme.Sage, Color.White, 0.22), 2);
                    PixelFont.DrawCentered(g, Labels[i], chip, 2, PixelTheme.Background);
                }
                else
                {
                    PixelSurface.Fill(g, PixelTheme.PanelLight, chip);
                    PixelSurface.Border(g, chip, PixelTheme.Border, 2);
                    PixelFont.DrawCentered(g, Labels[i], chip, 2, PixelTheme.TextDim);
                }
            }
        }
    }
}
