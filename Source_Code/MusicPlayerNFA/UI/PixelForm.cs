using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MusicPlayerNFA.UI
{
    /// <summary>
    /// Frameless base window with notched corners, a draggable title strip and
    /// custom minimize/close buttons drawn in the pixel style.
    /// </summary>
    public class PixelForm : Form
    {
        private const int WM_NCHITTEST = 0x84;
        private const int HTCAPTION = 2;

        private int _cornerCut = 12;
        private int _dragHeight = 42;
        private bool _showChromeButtons = true;

        protected readonly PixelButton MinimizeButton;
        protected readonly PixelButton CloseButton;

        public PixelForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.None;
            MaximizeBox = false;
            MinimizeBox = false;
            DoubleBuffered = true;

            BackColor = PixelTheme.Background;
            ForeColor = PixelTheme.Text;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            MinimizeButton = new PixelButton
            {
                Size = new Size(24, 22),
                Icon = PixelIcon.Minimize,
                ShowText = false,
                IconSize = 10,
                BaseColor = PixelTheme.PanelLight,
                AccentColor = PixelTheme.TextDim,
                BorderWidth = 1,
                ShadowOffset = 2,
                BackColor = PixelTheme.Panel
            };
            MinimizeButton.Click += (_, _) => WindowState = FormWindowState.Minimized;

            CloseButton = new PixelButton
            {
                Size = new Size(24, 22),
                Icon = PixelIcon.Close,
                ShowText = false,
                IconSize = 10,
                BaseColor = PixelTheme.PanelLight,
                AccentColor = PixelTheme.Brick,
                BorderWidth = 1,
                ShadowOffset = 2,
                BackColor = PixelTheme.Panel
            };
            CloseButton.Click += (_, _) => Close();

            Controls.Add(MinimizeButton);
            Controls.Add(CloseButton);

            UpdateChrome();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerCut
        {
            get => _cornerCut;
            set { _cornerCut = Math.Max(0, value); UpdateRegion(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int DragHeight
        {
            get => _dragHeight;
            set => _dragHeight = Math.Max(0, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowChromeButtons
        {
            get => _showChromeButtons;
            set { _showChromeButtons = value; UpdateChrome(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
            UpdateChrome();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.None;
            e.Graphics.Clear(BackColor);
        }

        private void UpdateRegion()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            using GraphicsPath path = PixelSurface.NotchedPath(ClientSize.Width, ClientSize.Height, _cornerCut);
            Region?.Dispose();
            Region = new Region(path);
        }

        private void UpdateChrome()
        {
            MinimizeButton.Visible = _showChromeButtons;
            CloseButton.Visible = _showChromeButtons;

            if (!_showChromeButtons)
                return;

            int x = Math.Max(8, ClientSize.Width - 80);
            MinimizeButton.Location = new Point(x, 11);
            CloseButton.Location = new Point(x + 32, 11);
            MinimizeButton.BringToFront();
            CloseButton.BringToFront();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCHITTEST && _dragHeight > 0)
            {
                long lp = m.LParam.ToInt64();
                int screenX = (short)(lp & 0xFFFF);
                int screenY = (short)((lp >> 16) & 0xFFFF);
                Point client = PointToClient(new Point(screenX, screenY));

                if (client.Y >= 0 && client.Y < _dragHeight && GetChildAtPoint(client) == null)
                {
                    m.Result = (IntPtr)HTCAPTION;
                    return;
                }
            }

            base.WndProc(ref m);
        }
    }
}
