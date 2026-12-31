using System;

namespace LostExplorer
{
    /// <summary>
    /// What the HUD shows about the progress. Plain C#, no Unity code.
    /// It always reads the flags from ProgressState, so it is also right after a late start or a reset.
    /// </summary>
    public sealed class HudProgress
    {
        private ProgressState state = new ProgressState();

        /// <summary>Read Objective and IsLit again.</summary>
        public event Action Changed;

        public string Objective => Objectives.For(state);

        public bool IsLit(GameFlag flag) => state.Has(flag);

        /// <summary>Null is allowed. Then the HUD shows the start of the game.</summary>
        public void Watch(ProgressState newState)
        {
            Stop();
            state = newState ?? new ProgressState();
            state.FlagChanged += OnFlagChanged;
            Changed?.Invoke();
        }

        public void Stop() => state.FlagChanged -= OnFlagChanged;

        private void OnFlagChanged(GameFlag flag, bool isSet) => Changed?.Invoke();
    }
}
