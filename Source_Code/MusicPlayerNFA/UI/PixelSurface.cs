using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MusicPlayerNFA.UI
{
    /// <summary>Low-level drawing helpers shared by every pixel control.</summary>
    public static class PixelSurface
    {
        public static void Fill(Graphics g, Color color, Rectangle r)
            => Fill(g, color, r.X, r.Y, r.Width, r.Height);

        public static void Fill(Graphics g, Color color, int x, int y, int w, int h)
        {
            if (w <= 0 || h <= 0)
                return;

            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, x, y, w, h);
        }

        public static Color Blend(Color a, Color b, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return Color.FromArgb(
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        public static void Border(Graphics g, Rectangle r, Color color, int thickness)
        {
            if (thickness <= 0 || r.Width <= 0 || r.Height <= 0)
                return;

            using var pen = new Pen(color, thickness);
            g.DrawRectangle(pen, r.X, r.Y, Math.Max(1, r.Width - 1), Math.Max(1, r.Height - 1));
        }

        public static void Panel(
            Graphics g,
            Rectangle r,
            Color? face = null,
            Color? border = null,
            int shadow = 5,
            bool innerBorder = true)
        {
            Color fill = face ?? PixelTheme.Panel;
            Color edge = border ?? PixelTheme.Border;

            if (shadow > 0)
                Fill(g, PixelTheme.Shadow, r.X + shadow, r.Y + shadow, r.Width, r.Height);

            Fill(g, fill, r);
            Border(g, r, edge, 2);

            if (innerBorder)
            {
                var inner = new Rectangle(r.X + 4, r.Y + 4, r.Width - 9, r.Height - 9);
                if (inner.Width > 0 && inner.Height > 0)
                    Border(g, inner, Blend(fill, edge, 0.35), 1);
            }
        }

        public static void Inset(Graphics g, Rectangle r)
        {
            Fill(g, PixelTheme.PanelDark, r);
            Border(g, r, PixelTheme.Border, 2);
        }

        public static void Scanlines(Graphics g, Rectangle r, int alpha = 12, int spacing = 3)
        {
            if (alpha <= 0 || spacing <= 0)
                return;

            using var brush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0));
            for (int y = r.Y; y < r.Bottom; y += spacing)
                g.FillRectangle(brush, r.X, y, r.Width, 1);
        }

        public static GraphicsPath NotchedPath(int width, int height, int cut)
        {
            var path = new GraphicsPath();
            cut = Math.Max(0, Math.Min(cut, Math.Min(width, height) / 2));

            path.AddPolygon(new[]
            {
                new Point(cut, 0),
                new Point(width - cut, 0),
                new Point(width, cut),
                new Point(width, height - cut),
                new Point(width - cut, height),
                new Point(cut, height),
                new Point(0, height - cut),
                new Point(0, cut)
            });

            path.CloseFigure();
            return path;
        }
    }
}
