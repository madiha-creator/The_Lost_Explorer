using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// For testing only. Shows a button for each conversation and writes the start and end events in the Console.
    /// </summary>
    [RequireComponent(typeof(DialogueController))]
    public sealed class DialogueTester : MonoBehaviour
    {
        private DialogueController dialogue;
        private TestButtons buttons;

        private void OnEnable()
        {
            dialogue = GetComponent<DialogueController>();
            dialogue.DialogueStarted += LogStarted;
            dialogue.DialogueEnded += LogEnded;

            buttons = new TestButtons();
            foreach (string id in dialogue.ConversationIds)
            {
                string conversationId = id;
                buttons.Add(conversationId, () => dialogue.ShowById(conversationId));
            }
            buttons.Add("All, one after another", ShowAll);
            buttons.Add("Set flag BirdFreed", SetBirdFreed);
            buttons.Add("Unknown id", () => dialogue.ShowById("not_a_real_id"));
        }

        private void OnDisable()
        {
            dialogue.DialogueStarted -= LogStarted;
            dialogue.DialogueEnded -= LogEnded;
            buttons.Remove();
        }

        private void ShowAll()
        {
            foreach (string id in dialogue.ConversationIds) dialogue.ShowById(id);
        }

        private void SetBirdFreed()
        {
            var progress = FindAnyObjectByType<ProgressManager>();
            if (progress == null) Debug.LogWarning("[DialogueTest] There is no ProgressManager in this scene.", this);
            else progress.State.Set(GameFlag.BirdFreed);
        }

        private static void LogStarted(string id) => Debug.Log("[DialogueTest] Started: " + id);
        private static void LogEnded(string id) => Debug.Log("[DialogueTest] Ended: " + id);
    }
}
