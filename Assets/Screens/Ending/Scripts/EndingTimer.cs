namespace LostExplorer
{
    /// <summary>Decides when the ending opens after the gate. Plain C#, no Unity code.</summary>
    public sealed class EndingTimer
    {
        public const float DelaySeconds = 3f;

        private bool waiting;
        private float secondsLeft;

        /// <summary>The open gate starts the timer. Reset stops it.</summary>
        public void FlagChanged(GameFlag flag, bool isSet)
        {
            if (flag != GameFlag.GateOpened) return;
            waiting = isSet;
            secondsLeft = DelaySeconds;
        }

        public void Stop() => waiting = false;

        /// <summary>Call this every frame. True once, when the ending must open. It waits until other screens are closed.</summary>
        public bool Tick(float seconds, bool otherScreen)
        {
            if (!waiting) return false;
            secondsLeft -= seconds;
            if (secondsLeft > 0f || otherScreen) return false;
            waiting = false;
            return true;
        }
    }
}
