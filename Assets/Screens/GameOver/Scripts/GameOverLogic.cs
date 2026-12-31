using System;

namespace LostExplorer
{
    /// <summary>Open or closed, and who restarts the game. Plain C#, no Unity code.</summary>
    public sealed class GameOverLogic
    {
        /// <summary>The player chose Try Again.</summary>
        public event Action TryAgain;

        public bool IsOpen { get; private set; }

        /// <summary>False when it is already open.</summary>
        public bool Open()
        {
            if (IsOpen) return false;
            IsOpen = true;
            return true;
        }

        public void Close() => IsOpen = false;

        /// <summary>Tells the listeners. False when nobody listens: then the scene must load again.</summary>
        public bool SendTryAgain()
        {
            if (TryAgain == null) return false;
            TryAgain.Invoke();
            return true;
        }
    }
}
