using System;
using System.Collections.Generic;
using System.Linq;

namespace LostExplorer
{
    /// <summary>
    /// Knows which line to show and which conversation comes next. Plain C#, no Unity code.
    /// Every conversation sends its own Started and Ended.
    /// </summary>
    public sealed class DialogueQueue
    {
        private readonly Queue<DialogueConversation> waiting = new Queue<DialogueConversation>();
        private DialogueConversation current;
        private int index;
        private bool ending;

        /// <summary>Sends the conversation id. It is empty when the lines came without an id.</summary>
        public event Action<string> Started;

        /// <summary>Sends the same id as Started.</summary>
        public event Action<string> Ended;

        /// <summary>The line to show is different, or the box must close. Read the properties again.</summary>
        public event Action Changed;

        public bool IsOpen => current != null;
        public string Speaker => current == null ? "" : current.speaker;
        public string Line => current == null ? "" : current.lines[index];

        /// <summary>Starts now, or after the conversations that are already open or waiting. False when there is no text.</summary>
        public bool Show(string id, string speaker, IEnumerable<string> lines)
        {
            string[] text = (lines ?? Enumerable.Empty<string>())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToArray();
            if (text.Length == 0) return false;

            waiting.Enqueue(new DialogueConversation
            {
                id = id ?? "",
                speaker = string.IsNullOrWhiteSpace(speaker) ? "" : speaker,
                lines = text
            });
            // While Ended is being sent, the waiting ones go first. Next starts them.
            if (!IsOpen && !ending) StartWaiting();
            return true;
        }

        /// <summary>Shows the next line. After the last line, ends this conversation and starts the next one.</summary>
        public void Next()
        {
            if (!IsOpen) return;
            if (index + 1 < current.lines.Length)
            {
                index++;
                Changed?.Invoke();
                return;
            }

            string id = current.id;
            current = null;
            ending = true;
            try
            {
                Ended?.Invoke(id);
            }
            finally
            {
                // Also after an error in a listener, or the box would stay open and the player locked.
                ending = false;
                if (waiting.Count > 0) StartWaiting();
                else Changed?.Invoke();
            }
        }

        /// <summary>Drops everything without sending Ended. For when the screen itself is switched off.</summary>
        public void Clear()
        {
            waiting.Clear();
            if (!IsOpen) return;
            current = null;
            Changed?.Invoke();
        }

        private void StartWaiting()
        {
            current = waiting.Dequeue();
            index = 0;
            string id = current.id;
            Changed?.Invoke();
            Started?.Invoke(id);
        }
    }
}
