using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MusicPlayerNFA.Models;

namespace MusicPlayerNFA.UI
{
    /// <summary>Modeless window that mirrors the NFA in real time.</summary>
    public class LiveDiagramForm : PixelForm
    {
        private readonly NfaSimulator _simulator;
        private readonly DiagramControl _diagram;
        private readonly LogView _log;

        public LiveDiagramForm(NfaSimulator simulator)
        {
            _simulator = simulator;

            Text = "Live NFA Feed";
            ClientSize = new Size(920, 700);
            KeyPreview = true;

            _diagram = new DiagramControl
            {
                Bounds = new Rectangle(32, 64, 856, 360),
                BackColor = PixelTheme.PanelDark
            };
            _diagram.SetNfa(simulator.Definition);

            _log = new LogView
            {
                Bounds = new Rectangle(32, 474, 856, 192),
                BackColor = PixelTheme.PanelDark
            };

            Controls.Add(_diagram);
            Controls.Add(_log);

            _simulator.StateChanged += OnStateChanged;
            _diagram.SetActive(_simulator.ActiveStates);
            _log.AddEntry("NOW", FormatHistory(_simulator.ActiveStates));
        }

        private void OnStateChanged(object? sender, NfaStateChangedEventArgs e)
        {
            if (IsDisposed)
                return;

            _diagram.ApplyTransition(e);

            string command = e.IsReset
                ? "RESET"
                : e.Input == "Fast Forward" ? "F.FWD" : e.Input.ToUpperInvariant();

            string text = e.IsReset
                ? FormatHistory(e.After)
                : FormatHistory(e.Before) + "  ->  " + FormatHistory(e.After);

            _log.AddEntry(command, text);
        }

        private static string FormatHistory(System.Collections.Generic.IEnumerable<string> states)
            => "{ " + string.Join(", ", System.Linq.Enumerable.Select(states, s => s.ToUpperInvariant())) + " }";

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            PixelSurface.Fill(g, PixelTheme.Panel, 0, 0, ClientSize.Width, 42);
            using (var pen = new Pen(PixelTheme.Border, 2f))
                g.DrawLine(pen, 0, 42, ClientSize.Width, 42);

            DrawLogoDisk(g, 20, 13, 16);
            PixelFont.Draw(g, "LIVE NFA FEED", 48, 15, 2, PixelTheme.Rose);

            PixelSurface.Panel(g, new Rectangle(24, 56, 872, 376));
            PixelSurface.Inset(g, new Rectangle(30, 62, 860, 364));

            PixelSurface.Panel(g, new Rectangle(24, 448, 872, 228));
            PixelFont.Draw(g, "TRANSITION LOG", 36, 452, 1, PixelTheme.TextDim);
            PixelSurface.Inset(g, new Rectangle(30, 472, 860, 196));

            PixelSurface.Scanlines(g, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 12, 3);
        }

        private static void DrawLogoDisk(Graphics g, int x, int y, int size)
        {
            using (var brush = new SolidBrush(PixelTheme.Rose))
                g.FillEllipse(brush, x, y, size, size);

            using (var pen = new Pen(PixelTheme.Teal, 2f))
                g.DrawEllipse(pen, x + 2, y + 2, size - 4, size - 4);

            PixelSurface.Fill(g, PixelTheme.Background, x + size / 2 - 2, y + size / 2 - 2, 4, 4);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
                e.Handled = true;
                return;
            }

            base.OnKeyDown(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _simulator.StateChanged -= OnStateChanged;
            base.OnFormClosed(e);
        }
    }
}
