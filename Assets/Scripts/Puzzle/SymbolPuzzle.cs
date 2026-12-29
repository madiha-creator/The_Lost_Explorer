using System;
using System.Collections.Generic;
using System.Linq;

namespace LostExplorer
{
    /// <summary>Checks that symbols are pressed in the correct order. Plain C#, no Unity code.</summary>
    public sealed class SymbolPuzzle
    {
        private readonly string[] order;

        /// <summary>Sends how many symbols are correct so far. Reset sends 0.</summary>
        public event Action<int> Progressed;

        /// <summary>A wrong symbol was pressed. The player starts again from the first symbol.</summary>
        public event Action Failed;

        /// <summary>Sent once, after the last Progressed.</summary>
        public event Action Solved;

        public SymbolPuzzle(IEnumerable<string> correctOrder)
        {
            order = (correctOrder ?? Enumerable.Empty<string>()).Select(Clean).ToArray();
            if (order.Length == 0)
                throw new ArgumentException("The puzzle has no correct order. Add at least one symbol.");
            int blank = Array.IndexOf(order, "");
            if (blank >= 0)
                throw new ArgumentException($"Symbol number {blank + 1} in the correct order has no name.");
        }

        public int CorrectCount { get; private set; }

        public bool IsSolved => CorrectCount == order.Length;

        /// <summary>Capital letters and spaces around the name do not matter.</summary>
        public void Press(string symbol)
        {
            if (IsSolved) return;

            if (!string.Equals(Clean(symbol), order[CorrectCount], StringComparison.OrdinalIgnoreCase))
            {
                CorrectCount = 0;
                Failed?.Invoke();
                return;
            }

            CorrectCount++;
            bool solved = IsSolved;
            Progressed?.Invoke(CorrectCount);
            if (solved) Solved?.Invoke();
        }

        public void Reset()
        {
            CorrectCount = 0;
            Progressed?.Invoke(0);
        }

        private static string Clean(string symbol) => (symbol ?? "").Trim();
    }
}
