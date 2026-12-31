using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>Open or closed, and the page the player reads. Plain C#, no Unity code.</summary>
    public sealed class JournalReader
    {
        private readonly JournalBook book;
        private ProgressState state = new ProgressState();
        private List<JournalBook.VisiblePage> pages = new List<JournalBook.VisiblePage>();
        private int index;

        public JournalReader(JournalBook book)
        {
            this.book = book;
        }

        /// <summary>Read the properties again.</summary>
        public event Action Changed;

        public bool IsOpen { get; private set; }
        public string PageId => HasPage ? pages[index].Id : "";
        public string Title => HasPage ? pages[index].Title : "";
        public string Text => HasPage ? pages[index].Text : "";
        public int PageNumber => HasPage ? index + 1 : 0;
        public int PageCount => pages.Count;
        public bool CanGoNext => index + 1 < pages.Count;
        public bool CanGoBack => index > 0;

        private bool HasPage => index < pages.Count;

        /// <summary>Null is allowed. Then the journal shows the start of the game.</summary>
        public void Use(ProgressState newState)
        {
            state = newState ?? new ProgressState();
            Refresh();
        }

        /// <summary>
        /// J opens the journal. J or Esc closes it. Nothing happens when another screen is open,
        /// or was closed in this same frame.
        /// </summary>
        public void KeysPressed(bool journalKey, bool escKey, bool otherScreen)
        {
            if (otherScreen) return;
            if (IsOpen && (journalKey || escKey)) Close();
            else if (!IsOpen && journalKey) Open();
        }

        /// <summary>Opens at the page that was read last. The first time, this also sets JournalRead.</summary>
        public void Open()
        {
            if (IsOpen) return;
            state.Set(GameFlag.JournalRead); // First, because it unlocks text.
            IsOpen = true;
            Refresh();
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            Changed?.Invoke();
        }

        public void Next()
        {
            if (IsOpen && CanGoNext) GoTo(index + 1);
        }

        public void Back()
        {
            if (IsOpen && CanGoBack) GoTo(index - 1);
        }

        /// <summary>Call this when a flag changes. The player stays on the same page if it is still there.</summary>
        public void Refresh()
        {
            if (!IsOpen) return;
            string id = PageId;
            pages = book.PagesFor(state);
            GoTo(Math.Max(0, pages.FindIndex(page => page.Id == id)));
        }

        private void GoTo(int newIndex)
        {
            index = newIndex;
            Changed?.Invoke();
        }
    }
}
