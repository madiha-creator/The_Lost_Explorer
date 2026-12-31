using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>The canvas of a full screen with buttons. It fades in, and it opens and closes the UiLock.</summary>
    public sealed class ScreenCanvas
    {
        // A higher order is drawn on top. The dialogue box uses 100.
        public const int JournalOrder = 140;
        public const int PauseOrder = 150;
        public const int EndingOrder = 180;
        public const int GameOverOrder = 200;

        private readonly Object screen;
        private readonly GameObject root;
        private readonly CanvasGroup group;
        private readonly float fadeSeconds;

        /// <summary>The background fills the screen and stops clicks from reaching buttons behind it.</summary>
        public ScreenCanvas(string name, int order, Object screen, Color background, float fadeSeconds = 0.25f)
        {
            this.screen = screen;
            this.fadeSeconds = fadeSeconds;
            WoodStyle.MakeEventSystemIfMissing();
            root = WoodStyle.MakeCanvas(name, order);
            group = root.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            WoodStyle.MakeBlock(root.transform, "Background", background);
            UiLock.Open(screen);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        }

        public Transform Root => root.transform;

        /// <summary>Call this in Update. It also works while the game is paused.</summary>
        public void Fade()
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.unscaledDeltaTime / fadeSeconds);
        }

        /// <summary>Removes the canvas and its listeners.</summary>
        public void Close()
        {
            UiLock.Close(screen);
            if (root == null) return; // Its scene was closed.
            foreach (Button button in root.GetComponentsInChildren<Button>(true)) button.onClick.RemoveAllListeners();
            foreach (Slider slider in root.GetComponentsInChildren<Slider>(true)) slider.onValueChanged.RemoveAllListeners();
            root.SetActive(false);
            Object.Destroy(root);
        }
    }
}
