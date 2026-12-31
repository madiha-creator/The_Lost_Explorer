using System;
using System.Collections.Generic;
using System.Linq;

namespace LostExplorer
{
    /// <summary>The pages from journal_entries.json, and which of them the player can read. Plain C#, no Unity code.</summary>
    public sealed class JournalBook
    {
        /// <summary>A page with only the text that is unlocked.</summary>
        public sealed class VisiblePage
        {
            public readonly string Id;
            public readonly string Title;
            public readonly string Text;

            public VisiblePage(string id, string title, string text)
            {
                Id = id;
                Title = title;
                Text = text;
            }
        }

        private readonly JournalPage[] pages;
        private readonly List<string> problems = new List<string>();

        public JournalBook(JournalFile file)
        {
            pages = (file?.pages ?? new JournalPage[0]).Where(page => page?.parts != null).ToArray();
            PuzzleSolvedMessage = file?.messages?.puzzleSolved ?? "";

            if (pages.Length == 0) problems.Add("There are no pages. Check journal_entries.json.");
            foreach (JournalPage page in pages)
            foreach (JournalPart part in page.parts)
                if (part != null && !string.IsNullOrEmpty(part.unlock) && !TryGetFlag(part.unlock, out _))
                    problems.Add("Page \"" + page.id + "\" has an unknown unlock: \"" + part.unlock + "\". This part stays hidden.");
        }

        /// <summary>Mistakes in the file, for the Console.</summary>
        public IReadOnlyList<string> Problems => problems;

        public string PuzzleSolvedMessage { get; }

        /// <summary>Broken JSON gives an empty book.</summary>
        public static JournalBook FromJson(string json, Func<string, JournalFile> parse)
        {
            try
            {
                return new JournalBook(parse(json));
            }
            catch (Exception)
            {
                return new JournalBook(null);
            }
        }

        /// <summary>Pages without an unlocked part are left out.</summary>
        public List<VisiblePage> PagesFor(ProgressState state)
        {
            var visible = new List<VisiblePage>();
            foreach (JournalPage page in pages)
            {
                string[] texts = page.parts
                    .Where(part => part != null && !string.IsNullOrWhiteSpace(part.text) && IsUnlocked(part, state))
                    .Select(part => part.text)
                    .ToArray();
                if (texts.Length > 0) visible.Add(new VisiblePage(page.id, page.title, string.Join("\n\n", texts)));
            }
            return visible;
        }

        private static bool IsUnlocked(JournalPart part, ProgressState state) =>
            string.IsNullOrEmpty(part.unlock) || TryGetFlag(part.unlock, out GameFlag flag) && state.Has(flag);

        // Enum.TryParse alone also accepts numbers, such as "3".
        private static bool TryGetFlag(string name, out GameFlag flag) =>
            Enum.TryParse(name, out flag) && flag.ToString() == name;
    }
}
