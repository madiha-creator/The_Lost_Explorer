using UnityEngine;

namespace LostExplorer
{
    /// <summary>Loads dialogue_lines.json. The Dialogue, Game Over and Ending screens all use this file.</summary>
    public static class DialogueLines
    {
        public static DialogueStore Load()
        {
            var file = Resources.Load<TextAsset>("dialogue_lines");
            return DialogueStore.FromJson(file == null ? "" : file.text, JsonUtility.FromJson<DialogueFile>);
        }

        /// <summary>The lines of one conversation. An unknown id logs an error and gives no lines.</summary>
        public static string[] Get(string id)
        {
            if (Load().TryGet(id, out DialogueConversation conversation, out string error))
                return conversation.lines ?? new string[0];
            Debug.LogError("[Dialogue] " + error);
            return new string[0];
        }
    }
}
