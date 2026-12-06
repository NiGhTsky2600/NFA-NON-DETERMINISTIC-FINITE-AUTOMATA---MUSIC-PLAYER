using System;
using System.Collections.Generic;
using System.Drawing;

namespace MusicPlayerNFA.UI
{
    /// <summary>
    /// Hand-built 5x7 bitmap font. No external font file is needed, so the deck looks
    /// identical on every Windows machine.
    /// </summary>
    public static class PixelFont
    {
        public const int GlyphWidth = 5;
        public const int GlyphHeight = 7;
        public const int Advance = 6;

        private static readonly Dictionary<char, string[]> Glyphs = BuildGlyphs();

        public static int Measure(string? text, int scale)
        {
            if (string.IsNullOrEmpty(text) || scale <= 0)
                return 0;

            return text.Length * Advance * scale - scale;
        }

        public static int LineHeight(int scale) => GlyphHeight * scale;

        public static void Draw(Graphics g, string? text, int x, int y, int scale, Color color)
        {
            if (string.IsNullOrEmpty(text) || scale <= 0)
                return;

            using var brush = new SolidBrush(color);
            int cx = x;

            foreach (char raw in text)
            {
                char ch = char.ToUpperInvariant(raw);
                if (ch != ' ' && Glyphs.TryGetValue(ch, out string[]? rows))
                {
                    for (int row = 0; row < GlyphHeight; row++)
                    {
                        string line = rows[row];
                        for (int col = 0; col < GlyphWidth && col < line.Length; col++)
                        {
                            if (line[col] == '#')
                                g.FillRectangle(brush, cx + col * scale, y + row * scale, scale, scale);
                        }
                    }
                }

                cx += Advance * scale;
            }
        }

        public static void DrawCentered(Graphics g, string? text, Rectangle bounds, int scale, Color color)
        {
            int w = Measure(text, scale);
            int h = LineHeight(scale);
            Draw(g, text, bounds.X + (bounds.Width - w) / 2, bounds.Y + (bounds.Height - h) / 2, scale, color);
        }

        public static void DrawRight(Graphics g, string? text, int right, int y, int scale, Color color)
            => Draw(g, text, right - Measure(text, scale), y, scale, color);

        public static string Fit(string text, int maxWidth, int scale)
        {
            if (string.IsNullOrEmpty(text) || Measure(text, scale) <= maxWidth)
                return text;

            const string ellipsis = "...";
            if (text.Length <= ellipsis.Length)
                return text;

            int keep = text.Length;
            while (keep > 0 && Measure(text.Substring(0, keep) + ellipsis, scale) > maxWidth)
                keep--;

            return keep == 0 ? ellipsis : text.Substring(0, keep) + ellipsis;
        }

        private static Dictionary<char, string[]> BuildGlyphs()
        {
            var d = new Dictionary<char, string[]>();

            void Add(char c, string a, string b, string e, string f, string g, string h, string i)
                => d[c] = new[] { a, b, e, f, g, h, i };

            Add('A', ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#");
            Add('B', "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####.");
            Add('C', ".####", "#....", "#....", "#....", "#....", "#....", ".####");
            Add('D', "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####.");
            Add('E', "#####", "#....", "#....", "####.", "#....", "#....", "#####");
            Add('F', "#####", "#....", "#....", "####.", "#....", "#....", "#....");
            Add('G', ".####", "#....", "#....", "#..##", "#...#", "#...#", ".####");
            Add('H', "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#");
            Add('I', "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "#####");
            Add('J', "..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##..");
            Add('K', "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#");
            Add('L', "#....", "#....", "#....", "#....", "#....", "#....", "#####");
            Add('M', "#...#", "##.##", "#.#.#", "#...#", "#...#", "#...#", "#...#");
            Add('N', "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#");
            Add('O', ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###.");
            Add('P', "####.", "#...#", "#...#", "####.", "#....", "#....", "#....");
            Add('Q', ".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#");
            Add('R', "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#");
            Add('S', ".####", "#....", "#....", ".###.", "....#", "....#", "####.");
            Add('T', "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#..");
            Add('U', "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###.");
            Add('V', "#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#..");
            Add('W', "#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#");
            Add('X', "#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#");
            Add('Y', "#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#..");
            Add('Z', "#####", "....#", "...#.", "..#..", ".#...", "#....", "#####");

            Add('0', ".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###.");
            Add('1', "..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###.");
            Add('2', ".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####");
            Add('3', "####.", "....#", "....#", ".###.", "....#", "....#", "####.");
            Add('4', "...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#.");
            Add('5', "#####", "#....", "####.", "....#", "....#", "#...#", ".###.");
            Add('6', ".###.", "#....", "#....", "####.", "#...#", "#...#", ".###.");
            Add('7', "#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#...");
            Add('8', ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###.");
            Add('9', ".###.", "#...#", "#...#", ".####", "....#", "....#", ".###.");

            Add(' ', ".....", ".....", ".....", ".....", ".....", ".....", ".....");
            Add('-', ".....", ".....", ".....", "#####", ".....", ".....", ".....");
            Add(':', ".....", "..#..", "..#..", ".....", "..#..", "..#..", ".....");
            Add('.', ".....", ".....", ".....", ".....", ".....", "..#..", "..#..");
            Add('/', "....#", "....#", "...#.", "..#..", ".#...", "#....", "#....");
            Add('{', "...##", "..#..", "..#..", ".#...", "..#..", "..#..", "...##");
            Add('}', "##...", "..#..", "..#..", "...#.", "..#..", "..#..", "##...");
            Add(',', ".....", ".....", ".....", ".....", "..#..", "..#..", ".#...");
            Add('>', ".#...", "..#..", "...#.", "....#", "...#.", "..#..", ".#...");
            Add('<', "...#.", "..#..", ".#...", "#....", ".#...", "..#..", "...#.");
            Add('[', ".###.", ".#...", ".#...", ".#...", ".#...", ".#...", ".###.");
            Add(']', ".###.", "...#.", "...#.", "...#.", "...#.", "...#.", ".###.");
            Add('|', "..#..", "..#..", "..#..", "..#..", "..#..", "..#..", "..#..");
            Add('_', ".....", ".....", ".....", ".....", ".....", ".....", "#####");
            Add('+', ".....", "..#..", "..#..", "#####", "..#..", "..#..", ".....");
            Add('=', ".....", ".....", "#####", ".....", "#####", ".....", ".....");
            Add('!', "..#..", "..#..", "..#..", "..#..", "..#..", ".....", "..#..");
            Add('?', ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#..");
            Add('(', "...#.", "..#..", ".#...", ".#...", ".#...", "..#..", "...#.");
            Add(')', ".#...", "..#..", "...#.", "...#.", "...#.", "..#..", ".#...");
            Add('&', ".##..", "#..#.", ".##..", "#.#..", "#..#.", "#..#.", ".##.#");
            Add('\'', "..#..", "..#..", ".....", ".....", ".....", ".....", ".....");

            return d;
        }
    }
}
