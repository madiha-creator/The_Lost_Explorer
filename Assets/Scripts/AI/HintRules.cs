using System;

namespace LostExplorer
{
    /// <summary>What we send to the server and which replies we accept. Plain C#, no Unity code.</summary>
    public static class HintRules
    {
        public const int MaxQuestionLength = 200;
        public const string JournalClue = "journal_clue";

        public static string ToServerName(this GameArea area) => area.ToString().ToLowerInvariant();

        public static HintRequest CreateRequest(ProgressState progress, GameArea area, string question)
        {
            return new HintRequest
            {
                area = area.ToServerName(),
                awakening_level = progress.AwakeningLevel,
                discovered_clues = progress.Has(GameFlag.JournalRead) ? new[] { JournalClue } : new string[0],
                question = Shorten(question)
            };
        }

        /// <summary>Returns the hint text, or null when the reply cannot be used.</summary>
        public static string ReadHint(HintResult result, Func<string, HintReply> parse)
        {
            if (result.Status != 200) return null;
            try
            {
                string hint = parse(result.Body)?.hint;
                return string.IsNullOrWhiteSpace(hint) ? null : hint;
            }
            catch (Exception)
            {
                return null; // Broken JSON.
            }
        }

        private static string Shorten(string question)
        {
            string text = (question ?? "").Trim();
            if (text.Length <= MaxQuestionLength) return text;
            // An emoji uses two characters. Do not keep only the first half.
            bool splitsEmoji = char.IsHighSurrogate(text[MaxQuestionLength - 1]);
            return text.Substring(0, splitsEmoji ? MaxQuestionLength - 1 : MaxQuestionLength);
        }
    }
}
