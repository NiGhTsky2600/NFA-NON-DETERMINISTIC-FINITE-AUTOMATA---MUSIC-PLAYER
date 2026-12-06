using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MusicPlayerNFA.Audio;
using MusicPlayerNFA.Models;
using MusicPlayerNFA.UI;

namespace MusicPlayerNFA
{
    public partial class Form1 : PixelForm
    {
        private const double SeekStepSeconds = 5.0;

        private static readonly Dictionary<string, string> ShortStates = new(StringComparer.Ordinal)
        {
            ["Stop"] = "STOP",
            ["Play"] = "PLAY",
            ["Pause"] = "PAUSE",
            ["Rewind"] = "REW",
            ["Fast Forward"] = "FWD"
        };

        private static readonly Dictionary<string, string> CommandNames = new(StringComparer.Ordinal)
        {
            ["Stop"] = "STOP",
            ["Play"] = "PLAY",
            ["Pause"] = "PAUSE",
            ["Rewind"] = "REWIND",
            ["Fast Forward"] = "F.FWD"
        };

        private readonly NfaSimulator _simulator;
        private readonly PlaybackController _player;
        private readonly System.Windows.Forms.Timer _positionTimer;

        private CassetteControl _cassette = null!;
        private EqualizerControl _equalizer = null!;
        private PixelProgressBar _seek = null!;
        private PixelLedStrip _leds = null!;
        private VolumeControl _volume = null!;
        private HistoryOverlay _history = null!;
        private PixelButton btnRewind = null!;
        private PixelButton btnPlay = null!;
        private PixelButton btnPause = null!;
        private PixelButton btnStop = null!;
        private PixelButton btnFastForward = null!;
        private PixelButton btnOpen = null!;
        private PixelButton btnReset = null!;
        private PixelButton btnLive = null!;
        private PixelButton btnLog = null!;
        private PixelButton btnInfo = null!;

        private LiveDiagramForm? _liveForm;
        private bool _historyOpen;
        private string _trackText = "(NO TRACK)";
        private string _timeText = "00:00";
        private string _durationText = "00:00";
        private string _statusText = "STOPPED";
        private Color _statusColor = PixelTheme.Brick;

        public Form1()
        {
            InitializeComponent();

            NfaDefinition nfa = MusicPlayerNfa.Create();
            _simulator = new NfaSimulator(nfa);
            _player = new PlaybackController();
            _positionTimer = new System.Windows.Forms.Timer { Interval = 200 };

            KeyPreview = true;
            Text = "Basic Music Player using NFA";
            ClientSize = new Size(1040, 620);

            BuildUi();
            WireEvents();

            _player.Volume = _volume.Value;
            _positionTimer.Start();

            LoadInitialSample();
            UpdateTrackInfo();
            _leds.SetStates(_simulator.ActiveStates);
            UpdatePlaybackVisuals();
            _history.AddEntry("START", FormatHistory(_simulator.ActiveStates));
        }

        private void BuildUi()
        {
            SuspendLayout();

            _cassette = new CassetteControl { Location = new Point(59, 88) };
            _equalizer = new EqualizerControl { Location = new Point(59, 350) };
            _seek = new PixelProgressBar
            {
                Location = new Point(494, 168),
                Size = new Size(498, 26),
                BackColor = PixelTheme.Panel
            };
            _leds = new PixelLedStrip { Location = new Point(494, 330) };
            _volume = new VolumeControl { Location = new Point(494, 492), Value = 0.65 };

            btnRewind = MakeTransport(PixelIcon.Rewind, PixelTheme.Rose, 64, "REW", 539, 228);
            btnPlay = MakeTransport(PixelIcon.Play, PixelTheme.Sage, 96, "PLAY", 617, 212, filled: true);
            btnPause = MakeTransport(PixelIcon.Pause, PixelTheme.Amber, 64, "PAUSE", 727, 228);
            btnStop = MakeTransport(PixelIcon.Stop, PixelTheme.Brick, 64, "STOP", 805, 228);
            btnFastForward = MakeTransport(PixelIcon.FastForward, PixelTheme.Rose, 64, "FWD", 883, 228);

            btnOpen = MakeTool("OPEN", PixelTheme.Teal, 507, 416);
            btnReset = MakeTool("RESET", PixelTheme.Amber, 603, 416);
            btnLive = MakeTool("LIVE", PixelTheme.Rose, 699, 416);
            btnLog = MakeTool("LOG", PixelTheme.Rose, 795, 416);
            btnInfo = MakeTool("INFO", PixelTheme.Border, 891, 416);

            _history = new HistoryOverlay { Location = new Point(24, 56) };

            Controls.Add(_cassette);
            Controls.Add(_equalizer);
            Controls.Add(_seek);
            Controls.Add(_leds);
            Controls.Add(_volume);
            Controls.Add(btnRewind);
            Controls.Add(btnPlay);
            Controls.Add(btnPause);
            Controls.Add(btnStop);
            Controls.Add(btnFastForward);
            Controls.Add(btnOpen);
            Controls.Add(btnReset);
            Controls.Add(btnLive);
            Controls.Add(btnLog);
            Controls.Add(btnInfo);
            Controls.Add(_history);

            _history.ExtraCloseArea = new Rectangle(
                btnLog.Left - _history.Left,
                btnLog.Top - _history.Top,
                btnLog.Width,
                btnLog.Height);

            ResumeLayout(false);
        }

        private static PixelButton MakeTransport(
            PixelIcon icon,
            Color accent,
            int size,
            string label,
            int x,
            int y,
            bool filled = false)
        {
            return new PixelButton
            {
                Location = new Point(x, y),
                Size = new Size(size, size),
                Icon = icon,
                ShowText = true,
                Text = label,
                TextScale = 1,
                BaseColor = PixelTheme.PanelLight,
                AccentColor = accent,
                BorderWidth = 3,
                ShadowOffset = 4,
                Filled = filled,
                BackColor = PixelTheme.Panel
            };
        }

        private static PixelButton MakeTool(string label, Color accent, int x, int y)
        {
            return new PixelButton
            {
                Location = new Point(x, y),
                Size = new Size(88, 44),
                Text = label,
                ShowText = true,
                TextScale = 2,
                BaseColor = PixelTheme.PanelDark,
                AccentColor = accent,
                BorderWidth = 2,
                ShadowOffset = 3,
                BackColor = PixelTheme.Panel
            };
        }

        private void WireEvents()
        {
            btnRewind.Click += (_, _) => Transport("Rewind");
            btnPlay.Click += (_, _) => Transport("Play");
            btnPause.Click += (_, _) => Transport("Pause");
            btnStop.Click += (_, _) => Transport("Stop");
            btnFastForward.Click += (_, _) => Transport("Fast Forward");
            btnOpen.Click += (_, _) => OpenTrack();
            btnReset.Click += (_, _) => ResetPlayer();
            btnLive.Click += (_, _) => ShowLiveFeed();
            btnLog.Click += (_, _) => ToggleHistory();
            btnInfo.Click += (_, _) => ShowInfo();

            _simulator.StateChanged += OnSimulatorStateChanged;

            _player.MediaOpened += (_, _) =>
            {
                UpdateTrackInfo();
                UpdatePlaybackVisuals();
            };
            _player.MediaFailed += (_, message) =>
            {
                MessageBox.Show(this, message, "Audio Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _simulator.ApplyInput("Stop");
            };
            _player.MediaEnded += (_, _) => _simulator.ApplyInput("Stop");
            _player.StateChanged += (_, _) => UpdatePlaybackVisuals();

            _seek.SeekRequested += (_, fraction) => _player.SeekFraction(fraction);
            _positionTimer.Tick += (_, _) => UpdateProgress();
            _volume.VolumeChanged += (_, value) => _player.Volume = value;

            _history.CloseRequested += (_, _) => SetHistoryOpen(false);
        }

        private void Transport(string input)
        {
            switch (input)
            {
                case "Play":
                    if (!_player.HasTrack)
                    {
                        OpenTrack();
                        if (!_player.HasTrack)
                            return;
                    }
                    _player.Play();
                    break;
                case "Pause":
                    _player.Pause();
                    break;
                case "Stop":
                    _player.Stop();
                    break;
                case "Rewind":
                    _player.SeekBy(TimeSpan.FromSeconds(-SeekStepSeconds));
                    break;
                case "Fast Forward":
                    _player.SeekBy(TimeSpan.FromSeconds(SeekStepSeconds));
                    break;
            }

            _simulator.ApplyInput(input);
            UpdateProgress();
            UpdatePlaybackVisuals();
        }

        private void ResetPlayer()
        {
            _player.Stop();
            _player.Seek(TimeSpan.Zero);
            _simulator.Reset();
            UpdateProgress();
            UpdatePlaybackVisuals();
        }

        private void OpenTrack()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Choose an audio file",
                Filter = "Audio Files|*.mp3;*.wav;*.m4a;*.aac;*.wma;*.flac|All Files|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                _player.Open(dialog.FileName);
                UpdateTrackInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Cannot open file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInitialSample()
        {
            try
            {
                string sample = SampleAudio.EnsureSample();
                _player.Open(sample);
                UpdateTrackInfo();
            }
            catch
            {
                // Sample could not be generated; the user can still pick a file.
            }
        }

        private void UpdateTrackInfo()
        {
            string raw = _player.HasTrack
                ? Path.GetFileNameWithoutExtension(_player.CurrentFile) ?? string.Empty
                : string.Empty;

            _trackText = string.IsNullOrWhiteSpace(raw)
                ? "(NO TRACK)"
                : raw.Replace('_', ' ').ToUpperInvariant();

            Invalidate(new Rectangle(494, 96, 498, 40));
        }

        private void UpdateProgress()
        {
            TimeSpan duration = _player.Duration;
            TimeSpan position = _player.Position;

            _timeText = FormatTime(position);
            _durationText = FormatTime(duration);
            _seek.Value = duration > TimeSpan.Zero
                ? position.TotalSeconds / duration.TotalSeconds
                : 0;

            Invalidate(new Rectangle(494, 140, 498, 26));
        }

        private static string FormatTime(TimeSpan time)
        {
            if (time < TimeSpan.Zero)
                time = TimeSpan.Zero;

            return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
        }

        private void UpdatePlaybackVisuals()
        {
            bool playing = _player.State == PlaybackState.Playing;
            _cassette.Spinning = playing;
            _equalizer.Active = playing;

            if (playing)
            {
                bool rewind = _simulator.ActiveStates.Contains("Rewind");
                bool forward = _simulator.ActiveStates.Contains("Fast Forward");

                _cassette.SpinDirection = rewind ? -1 : 1;
                _cassette.SpinSpeed = rewind || forward ? 2.0 : 1.0;
            }

            UpdateStatus();
        }

        private void UpdateStatus()
        {
            switch (_player.State)
            {
                case PlaybackState.Playing:
                    _statusText = "PLAYING";
                    _statusColor = PixelTheme.Sage;
                    break;
                case PlaybackState.Paused:
                    _statusText = "PAUSED";
                    _statusColor = PixelTheme.Amber;
                    break;
                default:
                    _statusText = "STOPPED";
                    _statusColor = PixelTheme.Brick;
                    break;
            }

            Invalidate(new Rectangle(494, 552, 498, 24));
        }

        private void OnSimulatorStateChanged(object? sender, NfaStateChangedEventArgs e)
        {
            if (IsDisposed)
                return;

            _leds.SetStates(e.After);

            if (e.IsReset)
            {
                _history.Clear();
                _history.AddEntry("RESET", FormatHistory(e.After));
            }
            else
            {
                _history.AddEntry(
                    CommandNames.TryGetValue(e.Input, out string? command) ? command : e.Input.ToUpperInvariant(),
                    FormatHistory(e.Before) + "  ->  " + FormatHistory(e.After));
            }

            UpdatePlaybackVisuals();
            Invalidate();
        }

        private void ToggleHistory() => SetHistoryOpen(!_historyOpen);

        private void SetHistoryOpen(bool open)
        {
            _historyOpen = open;
            _history.Visible = open;

            if (open)
                _history.BringToFront();

            btnLog.Filled = open;
            btnLog.Invalidate();
        }

        private void ShowLiveFeed()
        {
            if (_liveForm == null || _liveForm.IsDisposed)
            {
                _liveForm = new LiveDiagramForm(_simulator);

                Point location = new(Left + Width + 12, Top);
                Rectangle screen = Screen.FromControl(this).WorkingArea;

                if (location.X + _liveForm.Width > screen.Right)
                    location.X = Math.Max(screen.Left, screen.Right - _liveForm.Width - 12);
                if (location.Y + _liveForm.Height > screen.Bottom)
                    location.Y = Math.Max(screen.Top, screen.Bottom - _liveForm.Height - 12);

                _liveForm.Location = location;
                _liveForm.Show(this);
            }
            else
            {
                if (_liveForm.WindowState == FormWindowState.Minimized)
                    _liveForm.WindowState = FormWindowState.Normal;

                _liveForm.BringToFront();
                _liveForm.Activate();
            }
        }

        private void ShowInfo()
        {
            using var info = new InfoForm(_simulator.Definition);
            info.ShowDialog(this);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && _historyOpen)
            {
                SetHistoryOpen(false);
                e.Handled = true;
                return;
            }

            if (e.KeyCode == Keys.L && !e.Control && !e.Alt)
            {
                ToggleHistory();
                e.Handled = true;
                return;
            }

            base.OnKeyDown(e);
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

            DrawLogoDisk(g, 22, 13, 16);
            PixelFont.Draw(g, "NFA", 48, 15, 2, PixelTheme.TextDim);

            PixelSurface.Panel(g, new Rectangle(24, 56, 430, 548));
            PixelSurface.Panel(g, new Rectangle(470, 56, 546, 548));

            PixelSurface.Fill(g, PixelTheme.Rose, 59, 522, 80, 2);
            PixelFont.Draw(g, "PIXEL DECK", 59, 536, 2, PixelTheme.TextDim);
            PixelFont.DrawRight(g, "NFA ENGINE", 419, 536, 2, PixelTheme.TextDim);

            DrawRightPanel(g);

            PixelSurface.Scanlines(g, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 12, 3);
        }

        private void DrawRightPanel(Graphics g)
        {
            const int left = 494;
            const int right = 992;

            PixelFont.Draw(g, "NOW PLAYING", left, 78, 2, PixelTheme.TextDim);

            int scale = 3;
            if (PixelFont.Measure(_trackText, scale) > right - left)
                scale = 2;

            string track = PixelFont.Fit(_trackText, right - left, scale);
            PixelFont.Draw(g, track, left, 102, scale, PixelTheme.Text);
            PixelSurface.Fill(g, PixelTheme.Border, left, 130, 110, 2);

            PixelFont.Draw(g, _timeText, left, 146, 2, PixelTheme.Teal);
            PixelFont.DrawRight(g, _durationText, right, 146, 2, PixelTheme.TextDim);

            string active = "ACTIVE SET: " + DisplaySet(_simulator.ActiveStates);
            PixelFont.Draw(g, active, left, 384, 2, PixelTheme.Teal);

            using (var dot = new SolidBrush(_statusColor))
                g.FillEllipse(dot, left, 558, 10, 10);

            PixelFont.Draw(g, _statusText, left + 18, 556, 2, _statusColor);
            PixelFont.DrawRight(g, "LOG = HISTORY", right, 556, 2, PixelTheme.TextDim);
        }

        private static string DisplaySet(IEnumerable<string> states)
        {
            return "{ " + string.Join(", ", states.Select(DisplayState)) + " }";
        }

        private static string DisplayState(string state)
            => ShortStates.TryGetValue(state, out string? shortName) ? shortName : state.ToUpperInvariant();

        private static string FormatHistory(IEnumerable<string> states)
            => "{ " + string.Join(", ", states.Select(s => s.ToUpperInvariant())) + " }";

        private static void DrawLogoDisk(Graphics g, int x, int y, int size)
        {
            using (var brush = new SolidBrush(PixelTheme.Rose))
                g.FillEllipse(brush, x, y, size, size);

            using (var pen = new Pen(PixelTheme.Teal, 2f))
                g.DrawEllipse(pen, x + 2, y + 2, size - 4, size - 4);

            PixelSurface.Fill(g, PixelTheme.Background, x + size / 2 - 2, y + size / 2 - 2, 4, 4);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _positionTimer.Stop();
            _positionTimer.Dispose();
            _player.Dispose();
            base.OnFormClosed(e);
        }
    }
}
