using System;
using System.Collections.Generic;
using System.Linq;

namespace MusicPlayerNFA.Models
{
    /// <summary>
    /// Immutable definition of a nondeterministic finite automaton: M = (Q, Sigma, delta, q0, F).
    /// This is the single source of truth used by the simulator, the live diagram, and InfoForm.
    /// </summary>
    public sealed class NfaDefinition
    {
        private readonly Dictionary<string, string[]> _delta;

        public NfaDefinition(
            IEnumerable<string> states,
            IEnumerable<string> alphabet,
            string initialState,
            IEnumerable<string> finalStates,
            IDictionary<string, string[]> delta)
        {
            States = states.ToArray();
            Alphabet = alphabet.ToArray();
            InitialState = initialState;
            FinalStates = finalStates.ToArray();
            _delta = new Dictionary<string, string[]>(delta, StringComparer.Ordinal);

            Validate();
        }

        public IReadOnlyList<string> States { get; }
        public IReadOnlyList<string> Alphabet { get; }
        public string InitialState { get; }
        public IReadOnlyList<string> FinalStates { get; }

        public static string Key(string state, string input) => state + "|" + input;

        public string[] NextStates(string state, string input)
            => _delta.TryGetValue(Key(state, input), out string[]? next) ? next : Array.Empty<string>();

        public bool IsFinal(string state) => FinalStates.Contains(state, StringComparer.Ordinal);

        public bool IsNondeterministic(string state, string input) => NextStates(state, input).Length > 1;

        public IEnumerable<(string State, string Input, string[] Next)> Transitions()
        {
            foreach (string state in States)
            {
                foreach (string input in Alphabet)
                {
                    yield return (state, input, NextStates(state, input));
                }
            }
        }

        public IEnumerable<(string State, string Input, string[] Next)> NondeterministicTransitions()
            => Transitions().Where(t => t.Next.Length > 1);

        private void Validate()
        {
            if (States.Count == 0)
                throw new InvalidOperationException("An NFA must have at least one state.");
            if (Alphabet.Count == 0)
                throw new InvalidOperationException("An NFA must have at least one input symbol.");
            if (!States.Contains(InitialState, StringComparer.Ordinal))
                throw new InvalidOperationException($"Initial state '{InitialState}' is not part of Q.");

            foreach (string final in FinalStates)
            {
                if (!States.Contains(final, StringComparer.Ordinal))
                    throw new InvalidOperationException($"Final state '{final}' is not part of Q.");
            }

            foreach (string state in States)
            {
                foreach (string input in Alphabet)
                {
                    if (!_delta.ContainsKey(Key(state, input)))
                        throw new InvalidOperationException($"delta({state}, {input}) is missing.");
                }
            }

            foreach (KeyValuePair<string, string[]> entry in _delta)
            {
                foreach (string target in entry.Value)
                {
                    if (!States.Contains(target, StringComparer.Ordinal))
                        throw new InvalidOperationException($"Transition target '{target}' is not part of Q.");
                }
            }
        }
    }
}
