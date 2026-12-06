using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using MusicPlayerNFA.Models;
using MusicPlayerNFA.UI;

namespace MusicPlayerNFA
{
    /// <summary>
    /// Pixel-styled information window with two custom tabs: the formal definition
    /// and the transition table.
    /// </summary>
    public class InfoForm : PixelForm
    {
        private readonly NfaDefinition _nfa;
        private readonly PixelTextView _definition;
        private readonly TransitionTableView _table;
        private readonly PixelButton[] _tabs;
        private int _selectedTab;

        public InfoForm(NfaDefinition nfa)
        {
            _nfa = nfa;

            Text = "NFA Information";
            ClientSize = new Size(1000, 680);
            KeyPreview = true;

            _tabs = new[]
            {
                MakeTab("DEFINITION", PixelTheme.Amber, 24),
                MakeTab("TABLE", PixelTheme.Rose, 222)
            };

            for (int i = 0; i < _tabs.Length; i++)
            {
                int index = i;
                _tabs[i].Click += (_, _) => SetTab(index);
                Controls.Add(_tabs[i]);
            }

            var content = new Rectangle(32, 112, 936, 500);

            _definition = new PixelTextView
            {
                Bounds = content,
                BackColor = PixelTheme.PanelDark,
                WrapWidth = 920
            };

            _table = new TransitionTableView(nfa)
            {
                Bounds = content,
                BackColor = PixelTheme.PanelDark
            };

            BuildDefinitionText();

            Controls.Add(_definition);
            Controls.Add(_table);

            SetTab(0);
        }

        private static PixelButton MakeTab(string label, Color accent, int x)
        {
            return new PixelButton
            {
                Location = new Point(x, 54),
                Size = new Size(190, 38),
                Text = label,
                TextScale = 2,
                BaseColor = PixelTheme.PanelDark,
                AccentColor = accent,
                BorderWidth = 2,
                ShadowOffset = 2,
                BackColor = PixelTheme.Panel
            };
        }

        private void SetTab(int index)
        {
            _selectedTab = index;

            for (int i = 0; i < _tabs.Length; i++)
            {
                _tabs[i].Filled = i == index;
                _tabs[i].Invalidate();
            }

            _definition.Visible = index == 0;
            _table.Visible = index == 1;

            Invalidate(new Rectangle(24, 104, 952, 552));
        }

        private void BuildDefinitionText()
        {
            _definition.Clear();

            _definition.AddLine("PROJECT 13: BASIC MUSIC PLAYER USING NFA", 2, PixelTheme.Text);
            _definition.AddLine(string.Empty, 1, PixelTheme.TextDim);
            _definition.AddLine("DESCRIPTION", 2, PixelTheme.Rose);
            _definition.AddLine(
                "THIS NFA MODELS A BASIC MUSIC PLAYER. IT HAS STATES FOR STOP, PLAY, PAUSE, REWIND AND FAST FORWARD. " +
                "REWIND AND FAST FORWARD CAN HAPPEN IN ANY ORDER. SOME INPUTS LEAD TO MORE THAN ONE POSSIBLE NEXT STATE, " +
                "SO THE MACHINE IS NONDETERMINISTIC.",
                1,
                PixelTheme.Text);
            _definition.AddLine(string.Empty, 1, PixelTheme.TextDim);

            _definition.AddLine("FORMAL DEFINITION:  M = (Q, SIGMA, DELTA, Q0, F)", 2, PixelTheme.Teal);
            _definition.AddLine("Q (STATES) = { " + string.Join(", ", _nfa.States) + " }", 1, PixelTheme.Text);
            _definition.AddLine("SIGMA (INPUTS) = { " + string.Join(", ", _nfa.Alphabet) + " }", 1, PixelTheme.Text);
            _definition.AddLine("Q0 (INITIAL STATE) = " + _nfa.InitialState, 1, PixelTheme.Text);
            _definition.AddLine("F (FINAL STATES) = { " + string.Join(", ", _nfa.FinalStates) + " }", 1, PixelTheme.Text);
            _definition.AddLine("DELTA : Q X SIGMA -> P(Q)   (SEE THE TABLE TAB)", 1, PixelTheme.Text);
            _definition.AddLine(string.Empty, 1, PixelTheme.TextDim);

            _definition.AddLine("NONDETERMINISTIC TRANSITIONS", 2, PixelTheme.Amber);
            foreach ((string state, string input, string[] next) in _nfa.NondeterministicTransitions())
            {
                string targets = string.Join(", ", next.Select(s => s.ToUpperInvariant()));
                _definition.AddLine(
                    "DELTA(" + state.ToUpperInvariant() + ", " + input.ToUpperInvariant() + ") = { " + targets + " }",
                    1,
                    PixelTheme.Text);
            }

            _definition.AddLine(string.Empty, 1, PixelTheme.TextDim);
            _definition.AddLine("NOTES", 2, PixelTheme.Rose);
            _definition.AddLine("- DELTA IS COMPLETE: EVERY STATE HAS A TRANSITION FOR EVERY INPUT.", 1, PixelTheme.Text);
            _definition.AddLine("- PAUSE, REWIND AND FAST FORWARD IN STOP KEEP THE PLAYER IN STOP.", 1, PixelTheme.Text);
            _definition.AddLine("- PLAY, PAUSE AND STOP GO TO PLAY, PAUSE AND STOP FROM ANY STATE.", 1, PixelTheme.Text);
            _definition.AddLine("- RESET IS NOT AN NFA INPUT. IT ONLY RETURNS THE PLAYER TO Q0.", 1, PixelTheme.Text);
            _definition.AddLine("- INPUT IS ACCEPTED WHEN AT LEAST ONE ACTIVE STATE IS FINAL.", 1, PixelTheme.Text);
        }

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
            PixelFont.Draw(g, "NFA // INFORMATION", 48, 15, 2, PixelTheme.Rose);

            PixelSurface.Panel(g, new Rectangle(24, 104, 952, 552));
            PixelSurface.Fill(g, PixelTheme.Border, 36, 614, 928, 1);

            string footer = _selectedTab switch
            {
                0 => "M = (Q, SIGMA, DELTA, Q0, F)",
                _ => "ARROW = INITIAL   (F) = FINAL   ROSE CELLS = NONDETERMINISTIC (2 NEXT STATES)"
            };

            PixelFont.Draw(g, footer, 36, 622, 1, PixelTheme.TextDim);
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

        private sealed class TransitionTableView : Control
        {
            private readonly NfaDefinition _nfa;

            public TransitionTableView(NfaDefinition nfa)
            {
                _nfa = nfa;

                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw, true);

                BackColor = PixelTheme.PanelDark;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.None;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.Clear(BackColor);

                PixelFont.Draw(g, "DELTA : Q X SIGMA -> P(Q)", 8, 6, 2, PixelTheme.Teal);

                const int stateWidth = 190;
                const int headerHeight = 40;
                const int rowHeight = 46;
                int top = 36;
                int columns = _nfa.Alphabet.Count;
                int cellWidth = Math.Max(40, (Width - stateWidth) / Math.Max(1, columns));

                PixelSurface.Fill(g, PixelTheme.PanelLight, 0, top, Width, headerHeight);
                PixelSurface.Border(g, new Rectangle(0, top, Width, headerHeight), PixelTheme.Border, 1);
                PixelFont.DrawCentered(g, "STATE", new Rectangle(0, top, stateWidth, headerHeight), 2, PixelTheme.Text);

                for (int c = 0; c < columns; c++)
                {
                    int x = stateWidth + c * cellWidth;
                    PixelFont.DrawCentered(
                        g,
                        _nfa.Alphabet[c].ToUpperInvariant(),
                        new Rectangle(x, top, cellWidth, headerHeight),
                        2,
                        PixelTheme.Text);
                }

                int y = top + headerHeight;
                for (int r = 0; r < _nfa.States.Count; r++)
                {
                    string state = _nfa.States[r];
                    bool alternate = r % 2 == 1;

                    Color rowColor = alternate
                        ? PixelSurface.Blend(PixelTheme.PanelDark, PixelTheme.PanelLight, 0.30)
                        : PixelTheme.PanelDark;

                    PixelSurface.Fill(g, rowColor, 0, y, Width, rowHeight);

                    string stateLabel = state.ToUpperInvariant();
                    if (string.Equals(state, _nfa.InitialState, StringComparison.Ordinal))
                        stateLabel = "-> " + stateLabel;
                    if (_nfa.IsFinal(state))
                        stateLabel += " (F)";

                    PixelFont.Draw(g, stateLabel, 8, y + (rowHeight - 7) / 2, 1, PixelTheme.Text);

                    for (int c = 0; c < columns; c++)
                    {
                        int x = stateWidth + c * cellWidth;
                        string[] next = _nfa.NextStates(state, _nfa.Alphabet[c]);
                        bool nondeterministic = next.Length > 1;

                        if (nondeterministic)
                        {
                            PixelSurface.Fill(g, PixelSurface.Blend(PixelTheme.Rose, PixelTheme.PanelDark, 0.55), x, y, cellWidth, rowHeight);
                            PixelSurface.Border(g, new Rectangle(x, y, cellWidth, rowHeight), PixelTheme.Rose, 1);
                        }

                        string value = "{" + string.Join(", ", next.Select(s => s.ToUpperInvariant())) + "}";
                        Color valueColor = nondeterministic ? PixelTheme.Text : PixelTheme.TextDim;
                        PixelFont.Draw(g, value, x + 6, y + (rowHeight - 7) / 2, 1, valueColor);
                    }

                    PixelSurface.Fill(g, PixelTheme.Border, 0, y + rowHeight - 1, Width, 1);
                    y += rowHeight;
                }

                for (int c = 0; c <= columns; c++)
                {
                    int x = stateWidth + c * cellWidth;
                    PixelSurface.Fill(g, PixelTheme.Border, x, top, 1, y - top);
                }

                PixelSurface.Fill(g, PixelTheme.Border, stateWidth, top, 1, y - top);
            }
        }
    }
}
