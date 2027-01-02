namespace LostExplorer
{
    /// <summary>When the Echo Guardian fights. Plain C#, no Unity code.</summary>
    public static class GuardianRules
    {
        /// <summary>
        /// False until the player has the King's Crest. Then the guardian stands still, does not attack
        /// and takes no damage. Also false when the scene has no progress.
        /// </summary>
        public static bool CanFight(ProgressState state) => state != null && state.Has(GameFlag.HasCrest);
    }
}
