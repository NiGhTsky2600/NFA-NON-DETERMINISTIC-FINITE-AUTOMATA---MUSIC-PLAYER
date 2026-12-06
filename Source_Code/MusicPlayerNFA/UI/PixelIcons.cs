using System;
using System.Drawing;

namespace MusicPlayerNFA.UI
{
    public enum PixelIcon
    {
        None,
        Play,
        Pause,
        Stop,
        Rewind,
        FastForward,
        Speaker,
        Minimize,
        Close
    }

    /// <summary>Chunky vector icons so no image assets are required.</summary>
    public static class PixelIcons
    {
        public static void Draw(Graphics g, PixelIcon icon, Rectangle r, Color color)
        {
            if (icon == PixelIcon.None || r.Width <= 0 || r.Height <= 0)
                return;

            using var brush = new SolidBrush(color);

            switch (icon)
            {
                case PixelIcon.Play:
                    g.FillPolygon(brush, new[]
                    {
                        new Point(r.Left, r.Top),
                        new Point(r.Left, r.Bottom),
                        new Point(r.Right, r.Top + r.Height / 2)
                    });
                    break;

                case PixelIcon.Pause:
                    g.FillRectangle(brush, r.Left, r.Top, Math.Max(2, r.Width / 3), r.Height);
                    g.FillRectangle(brush, r.Right - Math.Max(2, r.Width / 3), r.Top, Math.Max(2, r.Width / 3), r.Height);
                    break;

                case PixelIcon.Stop:
                    int m = Math.Max(1, r.Width / 6);
                    g.FillRectangle(brush, r.Left + m, r.Top + m, Math.Max(1, r.Width - m * 2), Math.Max(1, r.Height - m * 2));
                    break;

                case PixelIcon.Rewind:
                    g.FillPolygon(brush, new[]
                    {
                        new Point(r.Left + r.Width / 2, r.Top),
                        new Point(r.Left + r.Width / 2, r.Bottom),
                        new Point(r.Left, r.Top + r.Height / 2)
                    });
                    g.FillPolygon(brush, new[]
                    {
                        new Point(r.Right, r.Top),
                        new Point(r.Right, r.Bottom),
                        new Point(r.Left + r.Width / 2, r.Top + r.Height / 2)
                    });
                    break;

                case PixelIcon.FastForward:
                    g.FillPolygon(brush, new[]
                    {
                        new Point(r.Left, r.Top),
                        new Point(r.Left, r.Bottom),
                        new Point(r.Left + r.Width / 2, r.Top + r.Height / 2)
                    });
                    g.FillPolygon(brush, new[]
                    {
                        new Point(r.Left + r.Width / 2, r.Top),
                        new Point(r.Left + r.Width / 2, r.Bottom),
                        new Point(r.Right, r.Top + r.Height / 2)
                    });
                    break;

                case PixelIcon.Speaker:
                    g.FillRectangle(brush, r.X, r.Y + 7, 6, 8);
                    g.FillPolygon(brush, new[]
                    {
                        new Point(r.X + 6, r.Y + 7),
                        new Point(r.X + 14, r.Y),
                        new Point(r.X + 14, r.Y + 22),
                        new Point(r.X + 6, r.Y + 15)
                    });
                    using (var pen = new Pen(color, 2f))
                    {
                        g.DrawArc(pen, r.X + 12, r.Y + 2, 8, 18, -60, 120);
                        g.DrawArc(pen, r.X + 15, r.Y - 1, 12, 24, -60, 120);
                    }
                    break;

                case PixelIcon.Minimize:
                    int thickness = Math.Max(2, r.Height / 8);
                    g.FillRectangle(brush, r.X + 3, r.Y + (r.Height - thickness) / 2, Math.Max(1, r.Width - 6), thickness);
                    break;

                case PixelIcon.Close:
                    using (var pen = new Pen(color, Math.Max(2, r.Width / 8)))
                    {
                        g.DrawLine(pen, r.X + 3, r.Y + 3, r.Right - 4, r.Bottom - 4);
                        g.DrawLine(pen, r.Right - 4, r.Y + 3, r.X + 3, r.Bottom - 4);
                    }
                    break;
            }
        }
    }
}
