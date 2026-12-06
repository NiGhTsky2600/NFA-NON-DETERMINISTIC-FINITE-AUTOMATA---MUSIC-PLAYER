using System.Collections.Generic;

namespace MusicPlayerNFA.Models
{
    /// <summary>
    /// Builds the "Basic Music Player" NFA approved for Project #13.
    /// </summary>
    public static class MusicPlayerNfa
    {
        public static NfaDefinition Create()
        {
            string[] states = { "Stop", "Play", "Pause", "Rewind", "Fast Forward" };
            string[] alphabet = { "Play", "Pause", "Stop", "Rewind", "Fast Forward" };
            var delta = new Dictionary<string, string[]>();

            void Add(string state, string input, params string[] next)
                => delta[NfaDefinition.Key(state, input)] = next;

            // From Stop
            Add("Stop", "Play", "Play");
            Add("Stop", "Pause", "Stop");
            Add("Stop", "Stop", "Stop");
            Add("Stop", "Rewind", "Stop");
            Add("Stop", "Fast Forward", "Stop");

            // From Play
            Add("Play", "Play", "Play");
            Add("Play", "Pause", "Pause");
            Add("Play", "Stop", "Stop");
            Add("Play", "Rewind", "Play", "Rewind");
            Add("Play", "Fast Forward", "Play", "Fast Forward");

            // From Pause
            Add("Pause", "Play", "Play");
            Add("Pause", "Pause", "Pause");
            Add("Pause", "Stop", "Stop");
            Add("Pause", "Rewind", "Pause", "Rewind");
            Add("Pause", "Fast Forward", "Pause", "Fast Forward");

            // From Rewind
            Add("Rewind", "Play", "Play");
            Add("Rewind", "Pause", "Pause");
            Add("Rewind", "Stop", "Stop");
            Add("Rewind", "Rewind", "Rewind");
            Add("Rewind", "Fast Forward", "Fast Forward");

            // From Fast Forward
            Add("Fast Forward", "Play", "Play");
            Add("Fast Forward", "Pause", "Pause");
            Add("Fast Forward", "Stop", "Stop");
            Add("Fast Forward", "Rewind", "Rewind");
            Add("Fast Forward", "Fast Forward", "Fast Forward");

            return new NfaDefinition(states, alphabet, "Stop", new[] { "Stop" }, delta);
        }
    }
}
