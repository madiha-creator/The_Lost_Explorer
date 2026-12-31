using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// The dialogue box at the bottom of the screen. Put one in the scene and call Show or ShowById.
    /// Space, Enter or a click shows the next line. It shows "bird_freed" by itself when the bird is free.
    /// Remove your listeners in OnDisable.
    /// </summary>
    // Runs after the EventSystem. The click that closes the box then does not also press a button behind it.
    [DefaultExecutionOrder(100)]
    public sealed class DialogueController : MonoBehaviour
    {
        private const float FadeSeconds = 0.2f;

        [Tooltip("Can stay empty. Then the ProgressManager in the scene is used.")]
        [SerializeField] private ProgressManager progress;

        private readonly DialogueQueue queue = new DialogueQueue();
        private DialogueStore store;
        private ProgressState watchedState;

        private GameObject canvas;
        private CanvasGroup group;
        private GameObject namePlate;
        private Text nameText;
        private Text lineText;
        private int openedFrame = -1;

        /// <summary>A conversation starts. Sends its id, or an empty text when Show was used.</summary>
        public event Action<string> DialogueStarted
        {
            add => queue.Started += value;
            remove => queue.Started -= value;
        }

        /// <summary>
        /// The last line of a conversation was closed. Sends the same id as DialogueStarted.
        /// Not sent when this object is switched off or its scene closes in the middle.
        /// </summary>
        public event Action<string> DialogueEnded
        {
            add => queue.Ended += value;
            remove => queue.Ended -= value;
        }

        public bool IsOpen => queue.IsOpen;

        public IReadOnlyList<string> ConversationIds => Store.Ids;

        private DialogueStore Store
        {
            get
            {
                if (store != null) return store;
                var file = Resources.Load<TextAsset>("dialogue_lines");
                store = DialogueStore.FromJson(file == null ? "" : file.text, JsonUtility.FromJson<DialogueFile>);
                return store;
            }
        }

        /// <summary>Shows these lines. If a dialogue is open, they come after it. The speaker can be empty.</summary>
        public void Show(string speaker, string[] lines)
        {
            Show("", speaker, lines);
        }

        /// <summary>Shows a conversation from dialogue_lines.json.</summary>
        public void ShowById(string id)
        {
            if (Store.TryGet(id, out DialogueConversation conversation, out string error))
                Show(conversation.id, conversation.speaker, conversation.lines);
            else
                Debug.LogError("[Dialogue] " + error, this);
        }

        private void Show(string id, string speaker, string[] lines)
        {
            if (!queue.Show(id, speaker, lines))
                Debug.LogError("[Dialogue] There are no lines to show. Id: \"" + id + "\", speaker: \"" + speaker + "\".", this);
        }

        private void OnEnable()
        {
            queue.Changed += Refresh;
            if (progress == null) progress = FindAnyObjectByType<ProgressManager>();
            if (progress != null)
            {
                watchedState = progress.State;
                watchedState.FlagChanged += OnFlagChanged;
            }
            Refresh();
        }

        private void OnDisable()
        {
            queue.Changed -= Refresh;
            if (watchedState != null) watchedState.FlagChanged -= OnFlagChanged;
            watchedState = null;
            queue.Clear();
            if (canvas != null) canvas.SetActive(false);
            UiLock.Close(this);
        }

        private void OnDestroy()
        {
            if (canvas != null) Destroy(canvas);
        }

        private void OnFlagChanged(GameFlag flag, bool isSet)
        {
            string id = DialogueTriggers.ForFlag(flag, isSet);
            if (id != null) ShowById(id);
        }

        private void Update()
        {
            if (!queue.IsOpen) return;
            // Unscaled, so the box also works while the game is paused.
            group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.unscaledDeltaTime / FadeSeconds);
            // The key or click that opened the box must not also skip the first line.
            if (Time.frameCount != openedFrame && NextPressed()) queue.Next();
        }

        private static bool NextPressed()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            return (kb != null && (kb.spaceKey.wasPressedThisFrame
                                   || kb.enterKey.wasPressedThisFrame
                                   || kb.numpadEnterKey.wasPressedThisFrame))
                || (mouse != null && mouse.leftButton.wasPressedThisFrame);
        }

        private void Refresh()
        {
            if (!queue.IsOpen)
            {
                if (canvas != null) canvas.SetActive(false);
                UiLock.Close(this);
                return;
            }

            if (canvas == null) BuildUI();
            if (!canvas.activeSelf)
            {
                canvas.SetActive(true);
                group.alpha = 0f;
                openedFrame = Time.frameCount;
                UiLock.Open(this);
                // Enter must not press a button that is still selected behind the box.
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            }
            namePlate.SetActive(queue.Speaker.Length > 0);
            nameText.text = queue.Speaker;
            lineText.text = queue.Line;
        }

        private void BuildUI()
        {
            canvas = WoodStyle.MakeCanvas("DialogueCanvas", 100);
            canvas.SetActive(false);
            group = canvas.AddComponent<CanvasGroup>();

            // Invisible. It stops clicks from reaching buttons behind the dialogue.
            var blocker = new GameObject("ClickBlocker");
            blocker.transform.SetParent(canvas.transform, false);
            var blockerImage = blocker.AddComponent<Image>();
            blockerImage.color = Color.clear;
            WoodStyle.Place(blockerImage.rectTransform, Vector2.zero, Vector2.one);

            Image box = WoodStyle.MakeWoodPanel(canvas.transform, "Box",
                new Vector2(0.12f, 0.04f), new Vector2(0.88f, 0.26f));
            lineText = WoodStyle.MakeText(box.transform, "", 38, new Vector2(0.04f, 0.22f), new Vector2(0.96f, 0.84f),
                WoodStyle.Cream, TextAnchor.MiddleLeft, FontStyle.Normal);
            WoodStyle.MakeText(box.transform, "Space, Enter or Click", 24, new Vector2(0.60f, 0.07f), new Vector2(0.97f, 0.21f),
                WoodStyle.Gold, TextAnchor.MiddleRight, FontStyle.Italic);

            // After the box, so it is drawn on top of its edge.
            Image plate = WoodStyle.MakeWoodPanel(canvas.transform, "NamePlate",
                new Vector2(0.14f, 0.235f), new Vector2(0.36f, 0.305f));
            namePlate = plate.gameObject;
            nameText = WoodStyle.MakeText(plate.transform, "", 34, Vector2.zero, Vector2.one,
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
        }
    }
}
