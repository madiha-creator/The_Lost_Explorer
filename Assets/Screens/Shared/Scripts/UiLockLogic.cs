using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>
    /// Remembers which screens are open and which player scripts to bring back. Plain C#, no Unity code.
    /// Only scripts that were on are switched off, so a script that was already off stays off.
    /// </summary>
    public sealed class UiLockLogic<T> where T : class
    {
        private readonly Func<IEnumerable<T>> find;
        private readonly Func<T, bool> isOn;
        private readonly Action<T, bool> setOn;
        // In the order they opened. The last one is on top.
        private readonly List<object> openScreens = new List<object>();
        private readonly List<T> switchedOff = new List<T>();

        public UiLockLogic(Func<IEnumerable<T>> find, Func<T, bool> isOn, Action<T, bool> setOn)
        {
            this.find = find;
            this.isOn = isOn;
            this.setOn = setOn;
        }

        public bool IsLocked => openScreens.Count > 0;

        /// <summary>
        /// True while a screen is open, and until the end of the frame in which the last one closed.
        /// The key that closed a screen must not open another one in the same frame.
        /// </summary>
        public bool IsBusy { get; private set; }

        /// <summary>True for the screen that opened last. Only this one should read keys and clicks.</summary>
        public bool IsTop(object screen) => IsLocked && openScreens[openScreens.Count - 1].Equals(screen);

        /// <summary>Opening the same screen twice counts once.</summary>
        public void Open(object screen)
        {
            if (screen == null) throw new ArgumentNullException(nameof(screen));
            if (!openScreens.Contains(screen)) openScreens.Add(screen);
            IsBusy = true;
        }

        public void Close(object screen)
        {
            if (screen != null) openScreens.Remove(screen);
        }

        /// <summary>Call this at the end of every frame. It also catches a player that appears while a screen is open.</summary>
        public void Apply()
        {
            IsBusy = IsLocked;
            if (IsLocked)
            {
                foreach (T item in find())
                {
                    if (!isOn(item)) continue;
                    setOn(item, false);
                    if (!switchedOff.Contains(item)) switchedOff.Add(item);
                }
                return;
            }

            foreach (T item in switchedOff) setOn(item, true);
            switchedOff.Clear();
        }
    }
}
