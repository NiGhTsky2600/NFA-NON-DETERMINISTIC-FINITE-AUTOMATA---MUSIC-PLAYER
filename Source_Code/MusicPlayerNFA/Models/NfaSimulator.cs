using System;
using System.Collections.Generic;
using System.Linq;

namespace MusicPlayerNFA.Models
{
    public sealed class NfaStateChangedEventArgs : EventArgs
    {
        public NfaStateChangedEventArgs(
            string input,
            IReadOnlyList<string> before,
            IReadOnlyList<string> after,
            bool isAccepting,
            bool isReset)
        {
            Input = input;
            Before = before;
            After = after;
            IsAccepting = isAccepting;
            IsReset = isReset;
        }

        public string Input { get; }
        public IReadOnlyList<string> Before { get; }
        public IReadOnlyList<string> After { get; }
        public bool IsAccepting { get; }
        public bool IsReset { get; }
    }

    /// <summary>
    /// Runs the NFA. The machine is always in a *set* of states because of nondeterminism.
    /// Raises StateChanged after every input (and after a reset) so the UI and live diagram
    /// stay in sync from one place.
    /// </summary>
    public sealed class NfaSimulator
    {
        private readonly NfaDefinition _nfa;
        private readonly List<string> _active = new();

        public NfaSimulator(NfaDefinition nfa)
        {
            _nfa = nfa ?? throw new ArgumentNullException(nameof(nfa));
            _active.Add(_nfa.InitialState);
        }

        public event EventHandler<NfaStateChangedEventArgs>? StateChanged;

        public NfaDefinition Definition => _nfa;
        public IReadOnlyList<string> ActiveStates => _active;
        public bool IsAccepting => _active.Any(_nfa.IsFinal);

        public void ApplyInput(string input)
        {
            if (!_nfa.Alphabet.Contains(input, StringComparer.Ordinal))
                throw new ArgumentException($"'{input}' is not part of the input alphabet.", nameof(input));

            string[] before = _active.ToArray();
            var collected = new HashSet<string>(StringComparer.Ordinal);

            foreach (string state in before)
            {
                foreach (string target in _nfa.NextStates(state, input))
                {
                    collected.Add(target);
                }
            }

            _active.Clear();
            foreach (string state in _nfa.States)
            {
                if (collected.Contains(state))
                {
                    _active.Add(state);
                }
            }

            Raise(input, before, isReset: false);
        }

        public void Reset()
        {
            string[] before = _active.ToArray();
            _active.Clear();
            _active.Add(_nfa.InitialState);
            Raise("Reset", before, isReset: true);
        }

        private void Raise(string input, string[] before, bool isReset)
        {
            StateChanged?.Invoke(this, new NfaStateChangedEventArgs(
                input,
                before,
                _active.ToArray(),
                IsAccepting,
                isReset));
        }

        public static string Format(IEnumerable<string> states) => "{" + string.Join(", ", states) + "}";
    }
}
