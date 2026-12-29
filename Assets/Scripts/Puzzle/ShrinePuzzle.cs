using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>Connects the symbol puzzle to the player's progress. Plain C#, no Unity code.</summary>
    public sealed class ShrinePuzzle
    {
        private readonly ProgressState progress;

        public ShrinePuzzle(ProgressState progress, IEnumerable<string> correctOrder, bool giveCrest)
        {
            this.progress = progress;
            Puzzle = new SymbolPuzzle(correctOrder);

            Puzzle.Solved += () =>
            {
                progress.Set(GameFlag.PuzzleSolved);
                if (giveCrest) progress.Set(GameFlag.HasCrest);
            };

            // Symbols can only be pressed with Light, so losing Light means the game was reset.
            progress.FlagChanged += (flag, isSet) =>
            {
                if (flag == GameFlag.HasLight && !isSet) Puzzle.Reset();
            };
        }

        public SymbolPuzzle Puzzle { get; }

        /// <summary>Returns false, and changes nothing, when the player has no Light.</summary>
        public bool Press(string symbol)
        {
            if (!progress.Has(GameFlag.HasLight)) return false;
            Puzzle.Press(symbol);
            return true;
        }
    }
}
