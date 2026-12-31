using System;

namespace LostExplorer
{
    // The field names must match dialogue_lines.json.

    [Serializable]
    public sealed class DialogueConversation
    {
        public string id;
        public string speaker;
        public string[] lines;
    }

    [Serializable]
    public sealed class DialogueFile
    {
        public DialogueConversation[] conversations;
    }
}
