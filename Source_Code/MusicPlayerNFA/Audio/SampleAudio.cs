using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MusicPlayerNFA.Audio
{
    /// <summary>
    /// Generates a short chiptune WAV on first run so the player works out of the box
    /// without shipping a copyrighted audio file.
    /// </summary>
    public static class SampleAudio
    {
        private const int SampleRate = 44100;

        public static string EnsureSample()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MusicPlayerNFA");
            Directory.CreateDirectory(dir);

            string path = Path.Combine(dir, "chiptune_sample.wav");
            if (!File.Exists(path) || new FileInfo(path).Length < 4096)
            {
                WriteWav(path);
            }

            return path;
        }

        private static void WriteWav(string path)
        {
            // A-minor chiptune loop (32 sixteenth-ish notes).
            double[] melody =
            {
                440.00, 523.25, 659.25, 783.99, 659.25, 523.25, 440.00, 329.63,
                392.00, 493.88, 587.33, 783.99, 587.33, 493.88, 392.00, 329.63,
                440.00, 523.25, 659.25, 880.00, 783.99, 659.25, 523.25, 440.00,
                349.23, 440.00, 523.25, 698.46, 523.25, 440.00, 349.23, 293.66
            };

            const double beat = 0.16;
            var melodySamples = new List<short>();
            foreach (double note in melody)
            {
                AddNote(melodySamples, note, beat, isBass: false);
            }

            var bassSamples = new List<short>();
            for (int i = 0; i < melody.Length; i += 4)
            {
                AddNote(bassSamples, melody[i] / 2.0, beat * 4, isBass: true);
            }

            int length = Math.Max(melodySamples.Count, bassSamples.Count);
            while (melodySamples.Count < length) melodySamples.Add(0);
            while (bassSamples.Count < length) bassSamples.Add(0);

            using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var writer = new BinaryWriter(stream);

            int dataSize = length * 2;
            WriteTag(writer, "RIFF");
            writer.Write(36 + dataSize);
            WriteTag(writer, "WAVE");
            WriteTag(writer, "fmt ");
            writer.Write(16);
            writer.Write((short)1);      // PCM
            writer.Write((short)1);      // mono
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            WriteTag(writer, "data");
            writer.Write(dataSize);

            for (int i = 0; i < length; i++)
            {
                int mixed = melodySamples[i] + bassSamples[i];
                writer.Write((short)Math.Clamp(mixed, short.MinValue, short.MaxValue));
            }
        }

        private static void AddNote(List<short> buffer, double frequency, double duration, bool isBass)
        {
            int total = (int)(SampleRate * duration);
            double amplitude = isBass ? 0.18 : 0.22;
            const double attack = 0.005;
            const double release = 0.03;

            for (int i = 0; i < total; i++)
            {
                double t = (double)i / SampleRate;
                double phase = (t * frequency) % 1.0;
                double square = phase < 0.5 ? 1.0 : -1.0;

                double envelope = 1.0;
                if (t < attack)
                    envelope = t / attack;
                else if (t > duration - release)
                    envelope = Math.Max(0, (duration - t) / release);

                double value = square * amplitude * envelope * short.MaxValue;
                buffer.Add((short)Math.Clamp(value, short.MinValue, short.MaxValue));
            }
        }

        private static void WriteTag(BinaryWriter writer, string tag)
            => writer.Write(Encoding.ASCII.GetBytes(tag));
    }
}
