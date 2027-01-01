namespace LostExplorer
{
    /// <summary>
    /// TEMPORARY. The rules of the test key G, until Habib's guardian fight is ready. See TemporaryGuardianKey.
    /// Plain C#, no Unity code.
    /// </summary>
    public static class TemporaryGuardianRule
    {
        /// <summary>Empty when G has nothing to do.</summary>
        public static string Prompt(ProgressState state) =>
            state.Has(GameFlag.HasCrest) && !state.Has(GameFlag.GuardianBeaten)
                ? "(TEST) Press G to beat the Echo Guardian"
                : "";

        /// <summary>The player pressed G. Returns the message to show, or an empty text.</summary>
        public static string Press(ProgressState state)
        {
            if (state.Has(GameFlag.GuardianBeaten)) return "";
            if (!state.Has(GameFlag.HasCrest)) return "(TEST) G does not work yet. Missing: the King's Crest.";
            state.Set(GameFlag.GuardianBeaten);
            return "(TEST) The Echo Guardian is beaten";
        }
    }
}
