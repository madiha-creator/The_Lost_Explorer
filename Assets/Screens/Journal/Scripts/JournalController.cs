using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// The journal. Put one in the game scene. J opens it, but not while another screen is open. J or Esc closes it.
    /// It also shows a short message when the puzzle is solved. That message does not stop the player.
    /// </summary>
    public sealed class JournalController : MonoBehaviour
    {
        // Above the HUD (10), under the dialogue box (100) and the other screens.
        private const int MessageOrder = 20;

        [Tooltip("Can stay empty. Then the ProgressManager in the scene is used.")]
        [SerializeField] private ProgressManager progress;

        private readonly PuzzleMessage message = new PuzzleMessage();
        private JournalBook book;
        private JournalReader reader;
        private ProgressState watchedState;
        private bool missingReported;

        private ScreenCanvas canvas;
        private Text titleText;
        private Text pageText;
        private Text numberText;
        private ScrollRect scroll;
        private GameObject backButton;
        private GameObject nextButton;
        private string shownPage;
        private GameObject messageCanvas;

        public bool IsOpen => reader != null && reader.IsOpen;

        /// <summary>For other scripts, for example when the player picks up the journal.</summary>
        public void Open()
        {
            if (isActiveAndEnabled) reader.Open();
            else Debug.LogError("[Journal] Switch this object on before you call Open.", this);
        }

        public void Close() => reader?.Close();

        private void Awake()
        {
            var file = Resources.Load<TextAsset>("journal_entries");
            book = JournalBook.FromJson(file == null ? "" : file.text, JsonUtility.FromJson<JournalFile>);
            foreach (string problem in book.Problems) Debug.LogError("[Journal] " + problem, this);
            reader = new JournalReader(book);
        }

        private void OnEnable()
        {
            if (progress == null) progress = FindAnyObjectByType<ProgressManager>();
            if (progress == null && !missingReported)
            {
                missingReported = true;
                Debug.LogWarning("[Journal] There is no ProgressManager in this scene. Only the first pages can be read.", this);
            }

            watchedState = progress == null ? new ProgressState() : progress.State;
            watchedState.FlagChanged += OnFlagChanged;
            reader.Changed += Refresh;
            reader.Use(watchedState);
        }

        private void OnDisable()
        {
            reader.Close();
            reader.Changed -= Refresh;
            watchedState.FlagChanged -= OnFlagChanged;
            message.Hide();
            RefreshMessage();
        }

        private void Update()
        {
            if (canvas != null) canvas.Fade();
            var kb = Keyboard.current;
            if (kb != null)
                reader.KeysPressed(kb.jKey.wasPressedThisFrame, kb.escapeKey.wasPressedThisFrame,
                    reader.IsOpen ? !UiLock.IsTop(this) : UiLock.IsBusy);

            // Game time, so the message is still there after a pause.
            message.Tick(Time.deltaTime, UiLock.IsBusy);
            RefreshMessage();
        }

        private void OnFlagChanged(GameFlag flag, bool isSet)
        {
            message.FlagChanged(flag, isSet);
            reader.Refresh();
        }

        private void Refresh()
        {
            if (!reader.IsOpen)
            {
                if (canvas != null) canvas.Close();
                canvas = null;
                return;
            }

            if (canvas == null) BuildUI();
            titleText.text = reader.Title;
            pageText.text = reader.Text;
            numberText.text = reader.PageNumber + " / " + reader.PageCount;
            backButton.SetActive(reader.CanGoBack);
            nextButton.SetActive(reader.CanGoNext);

            if (shownPage == reader.PageId) return;
            shownPage = reader.PageId;
            scroll.StopMovement();
            pageText.rectTransform.anchoredPosition = Vector2.zero; // The top of the new page.
        }

        private void RefreshMessage()
        {
            if (message.IsVisible == (messageCanvas != null)) return;
            if (!message.IsVisible)
            {
                Destroy(messageCanvas);
                messageCanvas = null;
                return;
            }

            messageCanvas = WoodStyle.MakeCanvas("JournalMessageCanvas", MessageOrder);
            // The message must never catch a click.
            messageCanvas.GetComponent<GraphicRaycaster>().enabled = false;
            // Between the HUD box at the top right and the HUD hint at the bottom.
            Image box = WoodStyle.MakeWoodPanel(messageCanvas.transform, "Message",
                new Vector2(0.29f, 0.65f), new Vector2(0.71f, 0.77f));
            WoodStyle.MakeText(box.transform, book.PuzzleSolvedMessage, 32, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        private void BuildUI()
        {
            canvas = new ScreenCanvas("JournalCanvas", ScreenCanvas.JournalOrder, this, new Color(0.02f, 0.03f, 0.10f, 0.60f));
            Transform box = WoodStyle.MakeWoodPanel(canvas.Root, "Book", new Vector2(0.27f, 0.06f), new Vector2(0.73f, 0.95f)).transform;

            titleText = WoodStyle.MakeText(box, "", 38, new Vector2(0.05f, 0.87f), new Vector2(0.95f, 0.97f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            scroll = MakeScrollText(box, new Vector2(0.07f, 0.20f), new Vector2(0.94f, 0.86f), out pageText);
            numberText = WoodStyle.MakeText(box, "", 24, new Vector2(0.35f, 0.135f), new Vector2(0.65f, 0.185f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);

            backButton = MakeButton(box, "Back", 0.07f, reader.Back);
            MakeButton(box, "Close", 0.37f, reader.Close);
            nextButton = MakeButton(box, "Next", 0.67f, reader.Next);
            shownPage = null;
        }

        private static GameObject MakeButton(Transform box, string label, float left, UnityEngine.Events.UnityAction onClick) =>
            WoodStyle.MakeWoodButton(box, label, new Vector2(left, 0.035f), new Vector2(left + 0.26f, 0.125f), onClick, 34).gameObject;

        // The mouse wheel, dragging the text, and the bar on the right all scroll. The bar hides when the text fits.
        private static ScrollRect MakeScrollText(Transform parent, Vector2 anchorMin, Vector2 anchorMax, out Text text)
        {
            const float barWidth = 14f;

            Image area = WoodStyle.MakeBlock(parent, "Page", Color.clear);
            WoodStyle.Place(area.rectTransform, anchorMin, anchorMax);

            Image view = WoodStyle.MakeBlock(area.transform, "View", Color.clear);
            view.rectTransform.offsetMax = new Vector2(-barWidth - 14f, 0f);
            view.gameObject.AddComponent<RectMask2D>();

            // As high as its text, and fixed at the top.
            text = WoodStyle.MakeText(view.transform, "", 34, new Vector2(0f, 1f), Vector2.one,
                WoodStyle.Cream, TextAnchor.UpperLeft, FontStyle.Normal);
            text.rectTransform.pivot = new Vector2(0.5f, 1f);
            text.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            Image track = WoodStyle.MakeBlock(area.transform, "Scrollbar", new Color(0.10f, 0.07f, 0.05f, 0.75f));
            WoodStyle.Place(track.rectTransform, new Vector2(1f, 0f), Vector2.one);
            track.rectTransform.offsetMin = new Vector2(-barWidth, 0f);
            Image handle = WoodStyle.MakeBlock(track.transform, "Handle", WoodStyle.Gold);
            var bar = track.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = handle.rectTransform;
            bar.targetGraphic = handle;
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };

            var rect = area.gameObject.AddComponent<ScrollRect>();
            rect.viewport = view.rectTransform;
            rect.content = text.rectTransform;
            rect.horizontal = false;
            rect.movementType = ScrollRect.MovementType.Clamped;
            rect.scrollSensitivity = 15f;
            rect.verticalScrollbar = bar;
            rect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return rect;
        }
    }
}
