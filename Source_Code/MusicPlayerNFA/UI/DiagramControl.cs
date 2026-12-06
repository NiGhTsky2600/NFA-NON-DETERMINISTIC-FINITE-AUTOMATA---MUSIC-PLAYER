using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using MusicPlayerNFA.Models;

namespace MusicPlayerNFA.UI
{
    /// <summary>
    /// Live NFA graph rendered in the pixel style. Active states glow sage, the edges
    /// used by the most recent input pulse rose, and nondeterministic edges are amber.
    /// </summary>
    public class DiagramControl : Control
    {
        private sealed class Node
        {
            public string Name = string.Empty;
            public PointF Center;
        }

        private sealed class Edge
        {
            public string From = string.Empty;
            public string To = string.Empty;
            public readonly List<string> Inputs = new();
            public bool Nondeterministic;
        }

        private const float LogicalWidth = 900f;
        private const float LogicalHeight = 560f;
        private const float NodeRadius = 56f;
        private const float CurveOffset = 34f;
        private const float SelfLoopHeight = 40f;

        private static readonly Dictionary<string, string> ShortNames = new(StringComparer.Ordinal)
        {
            ["Stop"] = "STOP",
            ["Play"] = "PLAY",
            ["Pause"] = "PAUSE",
            ["Rewind"] = "REW",
            ["Fast Forward"] = "FWD"
        };

        private readonly List<Node> _nodes = new();
        private readonly List<Edge> _edges = new();
        private readonly HashSet<string> _active = new(StringComparer.Ordinal);
        private readonly HashSet<string> _usedEdges = new(StringComparer.Ordinal);
        private readonly System.Windows.Forms.Timer _pulseTimer;

        private NfaDefinition? _nfa;
        private float _pulse;
        private bool _hasTransition;
        private string _lastInput = string.Empty;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowHud { get; set; } = true;

        public DiagramControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            BackColor = PixelTheme.PanelDark;
            DoubleBuffered = true;

            _pulseTimer = new System.Windows.Forms.Timer { Interval = 30 };
            _pulseTimer.Tick += (_, _) =>
            {
                _pulse -= 0.08f;
                if (_pulse <= 0f)
                {
                    _pulse = 0f;
                    _pulseTimer.Stop();
                }

                Invalidate();
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _pulseTimer.Dispose();

            base.Dispose(disposing);
        }

        public void SetNfa(NfaDefinition nfa)
        {
            _nfa = nfa;
            BuildLayout();
            Invalidate();
        }

        public void SetActive(IEnumerable<string> active)
        {
            _active.Clear();
            foreach (string state in active)
                _active.Add(state);

            Invalidate();
        }

        public void ApplyTransition(NfaStateChangedEventArgs e)
        {
            _lastInput = e.Input;
            _hasTransition = !e.IsReset;

            _active.Clear();
            foreach (string state in e.After)
                _active.Add(state);

            _usedEdges.Clear();
            if (!e.IsReset && _nfa != null)
            {
                foreach (string from in e.Before)
                {
                    foreach (string to in _nfa.NextStates(from, e.Input))
                        _usedEdges.Add(EdgeKey(from, to));
                }
            }

            _pulse = 1f;
            _pulseTimer.Start();
            Invalidate();
        }

        private static string EdgeKey(string from, string to) => from + "->" + to;

        private static string ShortName(string state)
            => ShortNames.TryGetValue(state, out string? shortName) ? shortName : state.ToUpperInvariant();

        private static string ShortInput(string input)
            => input == "Fast Forward" ? "FWD" : input == "Rewind" ? "REW" : input.ToUpperInvariant();

        private void BuildLayout()
        {
            _nodes.Clear();
            _edges.Clear();

            if (_nfa == null)
                return;

            var positions = new Dictionary<string, PointF>(StringComparer.Ordinal)
            {
                ["Stop"] = new PointF(450, 110),
                ["Play"] = new PointF(150, 300),
                ["Pause"] = new PointF(750, 300),
                ["Rewind"] = new PointF(300, 480),
                ["Fast Forward"] = new PointF(600, 480)
            };

            foreach (string state in _nfa.States)
            {
                PointF center = positions.TryGetValue(state, out PointF p) ? p : new PointF(450, 310);
                _nodes.Add(new Node { Name = state, Center = center });
            }

            var map = new Dictionary<string, Edge>(StringComparer.Ordinal);
            foreach (string from in _nfa.States)
            {
                foreach (string input in _nfa.Alphabet)
                {
                    string[] targets = _nfa.NextStates(from, input);
                    bool nondeterministic = targets.Length > 1;

                    foreach (string to in targets)
                    {
                        string key = EdgeKey(from, to);
                        if (!map.TryGetValue(key, out Edge? edge))
                        {
                            edge = new Edge { From = from, To = to };
                            map[key] = edge;
                            _edges.Add(edge);
                        }

                        if (!edge.Inputs.Contains(input))
                            edge.Inputs.Add(input);
                        if (nondeterministic)
                            edge.Nondeterministic = true;
                    }
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.Clear(BackColor);

            if (_nfa == null || _nodes.Count == 0)
                return;

            float scale = Math.Min((Width - 16f) / LogicalWidth, (Height - 16f) / LogicalHeight);
            if (scale <= 0)
                scale = 1f;

            float offsetX = (Width - LogicalWidth * scale) / 2f;
            float offsetY = (Height - LogicalHeight * scale) / 2f;

            GraphicsState state = g.Save();
            g.TranslateTransform(offsetX, offsetY);
            g.ScaleTransform(scale, scale);

            foreach (Edge edge in _edges)
                DrawEdgeShape(g, edge);

            foreach (Node node in _nodes)
                DrawNodeShape(g, node);

            g.Restore(state);

            foreach (Edge edge in _edges)
                DrawEdgeLabel(g, edge, scale, offsetX, offsetY);

            foreach (Node node in _nodes)
                DrawNodeText(g, node, scale, offsetX, offsetY);

            if (ShowHud)
                DrawHud(g);
        }

        private Node? FindNode(string name)
            => _nodes.FirstOrDefault(n => string.Equals(n.Name, name, StringComparison.Ordinal));

        private Color EdgeColor(Edge edge)
        {
            if (_usedEdges.Contains(EdgeKey(edge.From, edge.To)))
                return PixelTheme.Rose;

            return edge.Nondeterministic ? PixelTheme.Amber : Color.FromArgb(150, PixelTheme.Border);
        }

        private void DrawEdgeShape(Graphics g, Edge edge)
        {
            Node? from = FindNode(edge.From);
            Node? to = FindNode(edge.To);
            if (from == null || to == null)
                return;

            bool used = _usedEdges.Contains(EdgeKey(edge.From, edge.To));
            Color color = EdgeColor(edge);
            float width = used ? 4f + 3f * _pulse : (edge.Nondeterministic ? 2.5f : 1.6f);

            using var pen = new Pen(color, width)
            {
                StartCap = LineCap.Flat,
                EndCap = LineCap.Flat
            };

            if (string.Equals(edge.From, edge.To, StringComparison.Ordinal))
            {
                DrawSelfLoop(g, from, pen, color);
                return;
            }

            bool reverseExists = _edges.Any(o =>
                string.Equals(o.From, edge.To, StringComparison.Ordinal) &&
                string.Equals(o.To, edge.From, StringComparison.Ordinal));

            if (reverseExists)
            {
                (PointF start, PointF ctrl, PointF end) = CurvedEdge(from.Center, to.Center);
                using var path = new GraphicsPath();
                path.AddBezier(start, ctrl, ctrl, end);
                g.DrawPath(pen, path);
                DrawArrow(g, ctrl, end, color);
            }
            else
            {
                PointF start = BoundaryToward(from.Center, to.Center);
                PointF end = BoundaryToward(to.Center, from.Center);
                g.DrawLine(pen, start, end);
                DrawArrow(g, start, end, color);
            }
        }

        private void DrawSelfLoop(Graphics g, Node node, Pen pen, Color color)
        {
            float r = NodeRadius;
            var a = new PointF(node.Center.X + 22, node.Center.Y - r + 6);
            var b = new PointF(node.Center.X + 46, node.Center.Y - r - SelfLoopHeight);
            var c = new PointF(node.Center.X - 46, node.Center.Y - r - SelfLoopHeight);
            var d = new PointF(node.Center.X - 22, node.Center.Y - r + 6);

            using var path = new GraphicsPath();
            path.AddLine(a, b);
            path.AddLine(b, c);
            path.AddLine(c, d);
            g.DrawPath(pen, path);
            DrawArrow(g, c, d, color);
        }

        private void DrawNodeShape(Graphics g, Node node)
        {
            bool active = _active.Contains(node.Name);
            bool isFinal = _nfa!.IsFinal(node.Name);

            float r = NodeRadius;
            var rect = new RectangleF(node.Center.X - r, node.Center.Y - r, r * 2, r * 2);

            using (var shadow = new SolidBrush(PixelTheme.Shadow))
                g.FillRectangle(shadow, rect.X + 5, rect.Y + 5, rect.Width, rect.Height);

            Color face = active ? PixelTheme.Sage : PixelTheme.Panel;
            Color border = active ? PixelTheme.Text : (isFinal ? PixelTheme.Rose : PixelTheme.Border);

            using (var brush = new SolidBrush(face))
                g.FillRectangle(brush, rect);

            using (var pen = new Pen(border, active ? 3f : 2f))
                g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);

            if (isFinal)
            {
                using var inner = new Pen(border, 1.5f);
                g.DrawRectangle(inner, rect.X + 6, rect.Y + 6, rect.Width - 12, rect.Height - 12);
            }
        }

        private void DrawNodeText(Graphics g, Node node, float scale, float offsetX, float offsetY)
        {
            bool active = _active.Contains(node.Name);
            Color textColor = active ? PixelTheme.Background : PixelTheme.Text;

            int cx = (int)Math.Round(offsetX + node.Center.X * scale);
            int cy = (int)Math.Round(offsetY + node.Center.Y * scale);
            int innerWidth = (int)((NodeRadius * 2 - 16) * scale);

            string[] words = node.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                words = new[] { node.Name };

            int textScale = 2;
            foreach (string word in words)
            {
                if (PixelFont.Measure(word, textScale) > innerWidth)
                {
                    textScale = 1;
                    break;
                }
            }

            int lineHeight = PixelFont.LineHeight(textScale);
            int total = words.Length * lineHeight + (words.Length - 1) * 2;
            int y = cy - total / 2;

            foreach (string word in words)
            {
                PixelFont.Draw(g, word, cx - PixelFont.Measure(word, textScale) / 2, y, textScale, textColor);
                y += lineHeight + 2;
            }

            if (string.Equals(node.Name, _nfa!.InitialState, StringComparison.Ordinal))
            {
                int left = (int)Math.Round(offsetX + (node.Center.X - NodeRadius) * scale);
                int top = (int)Math.Round(offsetY + (node.Center.Y - NodeRadius) * scale);
                PixelFont.Draw(g, "Q0", left + 6, top + 6, 1, PixelTheme.Amber);
            }
        }

        private static (PointF Start, PointF Control, PointF End) CurvedEdge(PointF a, PointF b)
        {
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length < 0.001f)
                length = 1f;

            float nx = -dy / length;
            float ny = dx / length;
            var control = new PointF(
                (a.X + b.X) / 2f + nx * CurveOffset,
                (a.Y + b.Y) / 2f + ny * CurveOffset);

            return (BoundaryToward(a, control), control, BoundaryToward(b, control));
        }

        private static PointF BoundaryToward(PointF center, PointF toward)
        {
            float dx = toward.X - center.X;
            float dy = toward.Y - center.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length < 0.001f)
                return center;

            float radius = NodeRadius + 4f;
            return new PointF(center.X + dx / length * radius, center.Y + dy / length * radius);
        }

        private static PointF BezierMid(PointF p0, PointF p1, PointF p2, PointF p3)
        {
            const float t = 0.5f;
            const float mt = 0.5f;
            float x = mt * mt * mt * p0.X + 3 * mt * mt * t * p1.X + 3 * mt * t * t * p2.X + t * t * t * p3.X;
            float y = mt * mt * mt * p0.Y + 3 * mt * mt * t * p1.Y + 3 * mt * t * t * p2.Y + t * t * t * p3.Y;
            return new PointF(x, y);
        }

        private static void DrawArrow(Graphics g, PointF from, PointF to, Color color)
        {
            float dx = to.X - from.X;
            float dy = to.Y - from.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length < 0.001f)
                return;

            dx /= length;
            dy /= length;

            const float size = 14f;
            var left = new PointF(
                to.X - dx * size - dy * size * 0.55f,
                to.Y - dy * size + dx * size * 0.55f);
            var right = new PointF(
                to.X - dx * size + dy * size * 0.55f,
                to.Y - dy * size - dx * size * 0.55f);

            using var brush = new SolidBrush(color);
            g.FillPolygon(brush, new[] { to, left, right });
        }

        private PointF EdgeLabelPosition(Edge edge)
        {
            Node? from = FindNode(edge.From);
            Node? to = FindNode(edge.To);
            if (from == null || to == null)
                return PointF.Empty;

            if (string.Equals(edge.From, edge.To, StringComparison.Ordinal))
                return new PointF(from.Center.X, from.Center.Y - NodeRadius - SelfLoopHeight);

            bool reverseExists = _edges.Any(o =>
                string.Equals(o.From, edge.To, StringComparison.Ordinal) &&
                string.Equals(o.To, edge.From, StringComparison.Ordinal));

            if (reverseExists)
            {
                (PointF start, PointF ctrl, PointF end) = CurvedEdge(from.Center, to.Center);
                return BezierMid(start, ctrl, ctrl, end);
            }

            PointF a = BoundaryToward(from.Center, to.Center);
            PointF b = BoundaryToward(to.Center, from.Center);
            return new PointF((a.X + b.X) / 2f, (a.Y + b.Y) / 2f);
        }

        private void DrawEdgeLabel(Graphics g, Edge edge, float scale, float offsetX, float offsetY)
        {
            string text = string.Join(", ", edge.Inputs.Select(ShortInput));
            if (string.IsNullOrEmpty(text))
                return;

            PointF pos = EdgeLabelPosition(edge);
            if (pos.IsEmpty)
                return;

            Color color = EdgeColor(edge);
            int width = PixelFont.Measure(text, 1) + 8;
            const int height = 11;

            int x = (int)Math.Round(offsetX + pos.X * scale) - width / 2;
            int y = (int)Math.Round(offsetY + pos.Y * scale) - height / 2;

            PixelSurface.Fill(g, PixelTheme.PanelDark, x, y, width, height);
            PixelSurface.Border(g, new Rectangle(x, y, width, height), PixelSurface.Blend(color, PixelTheme.PanelDark, 0.35), 1);
            PixelFont.Draw(g, text, x + 4, y + 2, 1, color);
        }

        private void DrawHud(Graphics g)
        {
            string active = string.Join(", ", _active.Select(ShortName));
            string text = _hasTransition
                ? $"LAST: {ShortInput(_lastInput)}   ACTIVE: {{{active}}}"
                : $"ACTIVE: {{{active}}}";

            PixelFont.Draw(g, text, 10, 8, 1, PixelTheme.Text);
            PixelFont.Draw(g, "GREEN=ACTIVE   ROSE=LAST   AMBER=NONDET   DOUBLE=FINAL", 10, 24, 1, PixelTheme.TextDim);
        }
    }
}
