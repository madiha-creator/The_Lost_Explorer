using System;
using System.Collections.Generic;
using System.Linq;

namespace LostExplorer
{
    /// <summary>The conversations from dialogue_lines.json. Plain C#, no Unity code.</summary>
    public sealed class DialogueStore
    {
        private readonly List<DialogueConversation> conversations;

        public DialogueStore(IEnumerable<DialogueConversation> conversations)
        {
            this.conversations = (conversations ?? Enumerable.Empty<DialogueConversation>())
                .Where(conversation => conversation != null && !string.IsNullOrWhiteSpace(conversation.id))
                .ToList();
        }

        public IReadOnlyList<string> Ids => conversations.Select(conversation => conversation.id).ToList();

        /// <summary>Broken JSON gives an empty store.</summary>
        public static DialogueStore FromJson(string json, Func<string, DialogueFile> parse)
        {
            try
            {
                return new DialogueStore(parse(json)?.conversations);
            }
            catch (Exception)
            {
                return new DialogueStore(null);
            }
        }

        /// <summary>False when the id is unknown. The error then says what is wrong.</summary>
        public bool TryGet(string id, out DialogueConversation conversation, out string error)
        {
            conversation = conversations.FirstOrDefault(c => c.id == id);
            error = null;
            if (conversation != null) return true;

            error = conversations.Count == 0
                ? "No conversations loaded. Check Assets/Screens/Dialogue/Resources/dialogue_lines.json."
                : "Unknown conversation id \"" + id + "\". Known ids: " + string.Join(", ", Ids) + ".";
            return false;
        }
    }
}
