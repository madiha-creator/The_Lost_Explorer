using System;

namespace LostExplorer
{
    /// <summary>Which part of the pause menu is open, and how fast time runs. Plain C#, no Unity code.</summary>
    public sealed class PauseLogic
    {
        public enum Page
        {
            Closed,
            Menu,
            Settings
        }

        /// <summary>Another page is open now. Read Current and TimeScale again.</summary>
        public event Action Changed;

        public Page Current { get; private set; } = Page.Closed;
        public bool IsOpen => Current != Page.Closed;
        public float TimeScale => IsOpen ? 0f : 1f;

        /// <summary>
        /// Esc opens the menu, goes back from the settings, and closes the menu.
        /// It does nothing when another screen is open, or was closed in this same frame.
        /// </summary>
        public void EscPressed(bool otherScreen)
        {
            if (otherScreen) return;
            if (Current == Page.Menu) Close();
            else GoTo(Page.Menu);
        }

        public void OpenSettings()
        {
            if (IsOpen) GoTo(Page.Settings);
        }

        public void CloseSettings()
        {
            if (IsOpen) GoTo(Page.Menu);
        }

        public void Close() => GoTo(Page.Closed);

        private void GoTo(Page page)
        {
            if (Current == page) return;
            Current = page;
            Changed?.Invoke();
        }
    }
}
