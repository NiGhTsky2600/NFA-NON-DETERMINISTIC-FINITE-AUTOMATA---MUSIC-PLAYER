using System;
using System.IO;
using WpfMedia = System.Windows.Media;

namespace MusicPlayerNFA.Audio
{
    public enum PlaybackState
    {
        Stopped,
        Playing,
        Paused
    }

    /// <summary>
    /// Thin wrapper around the in-box WPF MediaPlayer so the rest of the app never
    /// touches System.Windows.Media directly (avoids Color/Font clashes with WinForms).
    /// </summary>
    public sealed class PlaybackController : IDisposable
    {
        private readonly WpfMedia.MediaPlayer _player = new();
        private bool _disposed;
        private bool _opened;

        public PlaybackController()
        {
            _player.MediaOpened += OnMediaOpened;
            _player.MediaEnded += OnMediaEnded;
            _player.MediaFailed += (_, e) =>
            {
                State = PlaybackState.Stopped;
                MediaFailed?.Invoke(this, e.ErrorException?.Message ?? "Unknown media error.");
            };
            _player.Volume = 0.85;
        }

        public event EventHandler? MediaOpened;
        public event EventHandler? MediaEnded;
        public event EventHandler<string>? MediaFailed;
        public event EventHandler<PlaybackState>? StateChanged;

        private PlaybackState _state = PlaybackState.Stopped;

        public PlaybackState State
        {
            get => _state;
            private set
            {
                if (_state == value)
                    return;

                _state = value;
                StateChanged?.Invoke(this, value);
            }
        }

        public string? CurrentFile { get; private set; }
        public bool HasTrack => !string.IsNullOrEmpty(CurrentFile);
        public bool IsOpened => _opened;

        public TimeSpan Duration
        {
            get
            {
                try
                {
                    return _opened && _player.NaturalDuration.HasTimeSpan
                        ? _player.NaturalDuration.TimeSpan
                        : TimeSpan.Zero;
                }
                catch
                {
                    return TimeSpan.Zero;
                }
            }
        }

        public TimeSpan Position
        {
            get
            {
                try
                {
                    return _opened ? _player.Position : TimeSpan.Zero;
                }
                catch
                {
                    return TimeSpan.Zero;
                }
            }
        }

        public double Volume
        {
            get => _player.Volume;
            set => _player.Volume = Math.Clamp(value, 0, 1);
        }

        public void Open(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Audio file not found.", path);

            _opened = false;
            CurrentFile = path;
            State = PlaybackState.Stopped;

            _player.Close();
            _player.Open(new Uri(Path.GetFullPath(path)));
        }

        public void Play()
        {
            if (!HasTrack)
                return;

            State = PlaybackState.Playing;
            try
            {
                _player.Play();
            }
            catch
            {
                // Playback may not be available until MediaOpened; OnMediaOpened retries.
            }
        }

        public void Pause()
        {
            if (!HasTrack)
                return;

            try
            {
                _player.Pause();
            }
            catch
            {
                // ignored
            }

            State = PlaybackState.Paused;
        }

        public void Stop()
        {
            if (!HasTrack)
                return;

            try
            {
                _player.Stop();
                _player.Position = TimeSpan.Zero;
            }
            catch
            {
                // ignored
            }

            State = PlaybackState.Stopped;
        }

        public void Seek(TimeSpan position)
        {
            if (!_opened)
                return;

            TimeSpan duration = Duration;
            TimeSpan target = position;

            if (target < TimeSpan.Zero)
                target = TimeSpan.Zero;
            if (duration > TimeSpan.Zero && target > duration)
                target = duration;

            try
            {
                _player.Position = target;
            }
            catch
            {
                // ignored
            }
        }

        public void SeekBy(TimeSpan delta) => Seek(Position + delta);

        public void SeekFraction(double fraction)
        {
            TimeSpan duration = Duration;
            if (duration <= TimeSpan.Zero)
                return;

            Seek(TimeSpan.FromTicks((long)(duration.Ticks * Math.Clamp(fraction, 0, 1))));
        }

        private void OnMediaOpened(object? sender, EventArgs e)
        {
            _opened = true;

            if (State == PlaybackState.Playing)
            {
                try
                {
                    _player.Play();
                }
                catch
                {
                    // ignored
                }
            }

            MediaOpened?.Invoke(this, EventArgs.Empty);
        }

        private void OnMediaEnded(object? sender, EventArgs e)
        {
            State = PlaybackState.Stopped;
            MediaEnded?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            try
            {
                _player.Close();
            }
            catch
            {
                // ignored
            }
        }
    }
}
