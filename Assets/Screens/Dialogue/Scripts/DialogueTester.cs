using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// For testing only. Shows a button for each conversation and writes the start and end events in the Console.
    /// </summary>
    [RequireComponent(typeof(DialogueController))]
    public sealed class DialogueTester : MonoBehaviour
    {
        private const float ButtonHeight = 0.065f;
        private const float ButtonStep = 0.08f;

        private readonly List<Button> buttons = new List<Button>();
        private DialogueController dialogue;
        private GameObject canvas;

        private void OnEnable()
        {
            dialogue = GetComponent<DialogueController>();
            dialogue.DialogueStarted += LogStarted;
            dialogue.DialogueEnded += LogEnded;

            WoodStyle.MakeEventSystemIfMissing();
            canvas = WoodStyle.MakeCanvas("DialogueTestCanvas", 50);
            foreach (string id in dialogue.ConversationIds)
            {
                string conversationId = id;
                AddButton(conversationId, () => dialogue.ShowById(conversationId));
            }
            AddButton("All, one after another", ShowAll);
            AddButton("Set flag BirdFreed", SetBirdFreed);
            AddButton("Unknown id", () => dialogue.ShowById("not_a_real_id"));
        }

        private void OnDisable()
        {
            dialogue.DialogueStarted -= LogStarted;
            dialogue.DialogueEnded -= LogEnded;
            foreach (Button button in buttons)
                if (button != null) button.onClick.RemoveAllListeners();
            buttons.Clear();
            if (canvas != null) Destroy(canvas);
        }

        private void AddButton(string label, UnityEngine.Events.UnityAction onClick)
        {
            float top = 0.96f - buttons.Count * ButtonStep;
            buttons.Add(WoodStyle.MakeWoodButton(canvas.transform, label,
                new Vector2(0.74f, top - ButtonHeight), new Vector2(0.98f, top), onClick));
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
