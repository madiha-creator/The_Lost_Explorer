using System.Linq;

namespace LostExplorer
{
    /// <summary>The next thing to do, in game order. Plain C#, no Unity code.</summary>
    public static class Objectives
    {
        public const string AllDone = "The island is awake";

        private sealed class Step
        {
            public readonly string Text;
            private readonly GameFlag[] doneWhenAny;

            public Step(string text, params GameFlag[] doneWhenAny)
            {
                Text = text;
                this.doneWhenAny = doneWhenAny;
            }

            public bool IsDone(ProgressState state) => doneWhenAny.Any(state.Has);
        }

        // Some steps are also done when a later flag is set. For example, the journal only helps with the puzzle,
        // so a player who solved it without the journal is not sent back.
        private static readonly Step[] Steps =
        {
            new Step("Read the journal", GameFlag.JournalRead, GameFlag.PuzzleSolved, GameFlag.HasCrest),
            new Step("Free the spirit bird", GameFlag.BirdFreed),
            new Step("Take the power of Life", GameFlag.HasLife),
            new Step("Take the Royal Key", GameFlag.HasRoyalKey, GameFlag.HasLight),
            new Step("Open the Shrine and find Light", GameFlag.HasLight),
            new Step("Solve the symbol puzzle", GameFlag.PuzzleSolved, GameFlag.HasCrest),
            new Step("Take the King's Crest", GameFlag.HasCrest),
            new Step("Defeat the Echo Guardian", GameFlag.GuardianBeaten),
            new Step("Open the Ancient Gate", GameFlag.GateOpened)
        };

        public static string For(ProgressState state)
        {
            if (state.Has(GameFlag.GateOpened)) return AllDone;
            return Steps.First(step => !step.IsDone(state)).Text;
        }
    }
}
