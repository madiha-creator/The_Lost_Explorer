using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// The ending. Put one in the game scene. It opens by itself about 3 seconds after the gate opens.
    /// If another screen is open then, it waits until that screen closes.
    /// </summary>
    public sealed class EndingController : MonoBehaviour
    {
        private const float SunriseSeconds = 6f;
        private const float SunLow = 0.42f;
        private const float SunHigh = 0.68f;

        [Tooltip("Can stay empty. Then the ProgressManager in the scene is used.")]
        [SerializeField] private ProgressManager progress;

        private readonly EndingTimer timer = new EndingTimer();
        private ProgressState watchedState;
        private ScreenCanvas canvas;
        private RectTransform sun;
        private float sunriseTime;
        private Sprite[] pictures = new Sprite[0];

        public bool IsOpen => canvas != null;

        /// <summary>Opens the ending now.</summary>
        public void Show()
        {
            if (!isActiveAndEnabled)
            {
                Debug.LogError("[Ending] Switch this object on before you call Show.", this);
                return;
            }
            timer.Stop();
            if (!IsOpen) BuildUI();
        }

        private void OnEnable()
        {
            if (progress == null) progress = FindAnyObjectByType<ProgressManager>();
            if (progress == null) return;
            watchedState = progress.State;
            watchedState.FlagChanged += timer.FlagChanged;
        }

        private void OnDisable()
        {
            if (watchedState != null) watchedState.FlagChanged -= timer.FlagChanged;
            watchedState = null;
            timer.Stop();
            Close();
        }

        private void Update()
        {
            // Game time, so the pause menu also stops this timer.
            if (timer.Tick(Time.deltaTime, UiLock.IsBusy)) Show();
            if (!IsOpen) return;

            canvas.Fade();
            sunriseTime += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(SunLow, SunHigh, sunriseTime / SunriseSeconds);
            sun.anchorMin = sun.anchorMax = new Vector2(0.5f, k);
        }

        private void Close()
        {
            if (canvas != null) canvas.Close();
            canvas = null;
            foreach (Sprite picture in pictures)
            {
                Destroy(picture.texture);
                Destroy(picture);
            }
            pictures = new Sprite[0];
        }

        private void OnMainMenu()
        {
            Close();
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        private void BuildUI()
        {
            canvas = new ScreenCanvas("EndingCanvas", ScreenCanvas.EndingOrder, this, SunrisePicture.SkyColor(0f), 1.5f);
            Transform root = canvas.Root;

            pictures = new[] { SunrisePicture.MakeSky(), SunrisePicture.MakeSun(), SunrisePicture.MakeHills() };
            MakePicture(root, "Sky", pictures[0]);
            sun = MakePicture(root, "Sun", pictures[1]);
            sun.anchorMin = sun.anchorMax = new Vector2(0.5f, SunLow);
            sun.sizeDelta = new Vector2(900f, 900f);
            sunriseTime = 0f;
            WoodStyle.Place(MakePicture(root, "Hills", pictures[2]), Vector2.zero, new Vector2(1f, 0.55f));

            WoodStyle.MakeText(root, EndingText.Title, 88, new Vector2(0.05f, 0.83f), new Vector2(0.95f, 0.97f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);

            Transform box = WoodStyle.MakeWoodPanel(root, "Box", new Vector2(0.14f, 0.15f), new Vector2(0.86f, 0.57f)).transform;
            WoodStyle.MakeText(box, string.Join("\n", DialogueLines.Get(EndingText.LinesId)), 32,
                new Vector2(0.03f, 0.40f), new Vector2(0.97f, 0.94f), WoodStyle.Cream, TextAnchor.MiddleCenter, FontStyle.Normal);
            WoodStyle.MakeText(box, "The Team", 34, new Vector2(0.05f, 0.25f), new Vector2(0.95f, 0.38f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            WoodStyle.MakeText(box, string.Join("  •  ", EndingText.Team), 32, new Vector2(0.05f, 0.09f), new Vector2(0.95f, 0.24f),
                WoodStyle.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);

            WoodStyle.MakeWoodButton(root, "Main Menu", new Vector2(0.39f, 0.035f), new Vector2(0.61f, 0.125f), OnMainMenu, 40);
        }

        private static RectTransform MakePicture(Transform parent, string objectName, Sprite sprite)
        {
            Image image = WoodStyle.MakeBlock(parent, objectName, Color.white);
            image.sprite = sprite;
            image.raycastTarget = false;
            return image.rectTransform;
        }
    }
}
