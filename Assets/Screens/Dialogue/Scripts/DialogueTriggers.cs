namespace LostExplorer
{
    /// <summary>Which conversation belongs to which game flag. Plain C#, no Unity code.</summary>
    public static class DialogueTriggers
    {
        public const string BirdFreedId = "bird_freed";

        /// <summary>Null when nothing should be shown. A flag that Reset cleared shows nothing.</summary>
        public static string ForFlag(GameFlag flag, bool isSet) =>
            isSet && flag == GameFlag.BirdFreed ? BirdFreedId : null;
    }
}
