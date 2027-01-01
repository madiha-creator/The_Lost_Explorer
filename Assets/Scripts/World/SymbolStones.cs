using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>The four symbol stones: their order and their short messages. Plain C#, no Unity code.</summary>
    public static class SymbolStones
    {
        public const string WrongStone = "Wrong stone. Start again from the first one.";

        /// <summary>The same order as the King's words in the journal.</summary>
        public static readonly IReadOnlyList<string> Order = new[] { "moon", "mountain", "leaf", "sun" };

        /// <summary>Empty after a reset, and for the last stone, because the journal shows its own message then.</summary>
        public static string CorrectStone(int correct) =>
            correct <= 0 || correct >= Order.Count ? "" : "Correct: " + correct + " of " + Order.Count;
    }
}
