namespace LostExplorer
{
    /// <summary>The short message after the puzzle. Plain C#, no Unity code.</summary>
    public sealed class PuzzleMessage
    {
        public const float ShowSeconds = 5f;

        private float secondsLeft;

        public bool IsVisible => secondsLeft > 0f;

        /// <summary>Solving the puzzle shows the message. Reset hides it.</summary>
        public void FlagChanged(GameFlag flag, bool isSet)
        {
            if (flag == GameFlag.PuzzleSolved) secondsLeft = isSet ? ShowSeconds : 0f;
        }

        public void Hide() => secondsLeft = 0f;

        /// <summary>Call this every frame. The time waits while another screen is in front of the message.</summary>
        public void Tick(float seconds, bool otherScreen)
        {
            if (IsVisible && !otherScreen) secondsLeft -= seconds;
        }
    }
}
