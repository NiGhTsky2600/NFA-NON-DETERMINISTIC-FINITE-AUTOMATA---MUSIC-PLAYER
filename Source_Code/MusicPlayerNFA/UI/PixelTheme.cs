using System.Drawing;

namespace MusicPlayerNFA.UI
{
    /// <summary>
    /// Central "Muted Dusk" palette for the pixel deck. All owner-drawn controls read
    /// their colors from here so the whole app stays visually consistent.
    /// </summary>
    public static class PixelTheme
    {
        public static readonly Color Background = Color.FromArgb(20, 20, 28);
        public static readonly Color Panel = Color.FromArgb(32, 34, 47);
        public static readonly Color PanelDark = Color.FromArgb(15, 16, 23);
        public static readonly Color PanelLight = Color.FromArgb(42, 45, 64);
        public static readonly Color Border = Color.FromArgb(74, 77, 99);
        public static readonly Color Text = Color.FromArgb(230, 231, 238);
        public static readonly Color TextDim = Color.FromArgb(138, 143, 168);

        public static readonly Color Accent = Color.FromArgb(201, 122, 149);   // rose
        public static readonly Color Accent2 = Color.FromArgb(157, 203, 143);  // sage
        public static readonly Color Warning = Color.FromArgb(201, 169, 107);  // amber
        public static readonly Color Danger = Color.FromArgb(199, 121, 111);   // brick
        public static readonly Color Shadow = Color.FromArgb(8, 8, 12);

        public static readonly Color Rose = Accent;
        public static readonly Color Sage = Accent2;
        public static readonly Color Amber = Warning;
        public static readonly Color Brick = Danger;
        public static readonly Color Teal = Color.FromArgb(127, 179, 196);
    }
}
