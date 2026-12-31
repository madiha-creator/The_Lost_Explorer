using System;

namespace LostExplorer
{
    // The field names must match journal_entries.json.

    [Serializable]
    public sealed class JournalPart
    {
        /// <summary>The name of a GameFlag. Empty: always shown.</summary>
        public string unlock;
        public string text;
    }

    [Serializable]
    public sealed class JournalPage
    {
        public string id;
        public string title;
        public JournalPart[] parts;
    }

    [Serializable]
    public sealed class JournalMessages
    {
        public string puzzleSolved;
    }

    [Serializable]
    public sealed class JournalFile
    {
        public JournalPage[] pages;
        public JournalMessages messages;
    }
}
