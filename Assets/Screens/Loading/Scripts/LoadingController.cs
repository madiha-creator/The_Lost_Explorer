using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace LostExplorer.LoadingScreen
{
    /// <summary>
    /// Loading screen: looping island background video, golden loading bar, tip panel.
    /// Demo mode fills the bar in about 6 seconds. For real loading, call
    /// SetProgress(asyncOperation.progress / 0.9f) every frame; that switches demo off.
    /// </summary>
    public class LoadingController : MonoBehaviour
    {
        [Header("Demo")]
        public bool demoMode = true;
        public float demoSeconds = 6f;

        private VideoPlayer videoPlayer;
        private RenderTexture videoTexture;
        private Image barFill;
        private Text loadingText;
        private Text percentText;
        private Text pressKeyText;
        private Image logoImage;
        private float logoFadeTimer;
        private float targetProgress;
        private float shownProgress;
        private float demoTimer;
        private bool finished;
        private bool loadingNext;
        private float finishedTimer;
        public string nextSceneName = "Island";

        private void Awake()
        {
            BuildUI();
            StartVideo();
            StartAmbient();
        }

        public void SetProgress(float progress01)
        {
            demoMode = false;
            targetProgress = Mathf.Clamp01(progress01);
        }

        private void Update()
        {
            if (logoImage != null && logoImage.color.a < 1f)
            {
                logoFadeTimer += Time.unscaledDeltaTime;
                float a = Mathf.Clamp01(logoFadeTimer / 0.9f);
                a = a * a * (3f - 2f * a); // smoothstep fade-in
                var lc = logoImage.color; lc.a = a; logoImage.color = lc;
            }

            if (demoMode && !finished)
            {
                demoTimer += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(demoTimer / Mathf.Max(0.1f, demoSeconds));
                targetProgress = t * t * (3f - 2f * t); // smoothstep
            }

            shownProgress = Mathf.MoveTowards(shownProgress, targetProgress,
                Time.unscaledDeltaTime * 0.45f);
            if (barFill != null) barFill.fillAmount = shownProgress;
            if (percentText != null)
                percentText.text = Mathf.RoundToInt(shownProgress * 100f) + "%";

            if (!finished && shownProgress >= 0.999f)
            {
                finished = true;
                if (loadingText != null) loadingText.text = "Ready!";
                if (pressKeyText != null) pressKeyText.gameObject.SetActive(true);
            }

            if (finished && pressKeyText != null)
            {
                float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * 3.2f);
                var c = pressKeyText.color; c.a = pulse; pressKeyText.color = c;
            }

            if (finished && !loadingNext)
            {
                finishedTimer += Time.unscaledDeltaTime;
                bool pressed = finishedTimer > 4f || (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                    || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
                if (pressed)
                {
                    loadingNext = true;
                    SceneManager.LoadScene(string.IsNullOrEmpty(nextSceneName) ? "Island" : nextSceneName);
                }
            }
        }

        private void StartVideo()
        {
            var clip = Resources.Load<VideoClip>("LoadingBackgroundLoop");
            if (clip == null)
            {
                Debug.LogWarning("[Loading] LoadingBackgroundLoop.mp4 not found in Resources.");
                return;
            }
            videoTexture = new RenderTexture(1280, 720, 0);
            var raw = GameObject.Find("LoadingVideoBackground")?.GetComponent<RawImage>();
            if (raw != null) raw.texture = videoTexture;

            videoPlayer = gameObject.AddComponent<VideoPlayer>();
            videoPlayer.clip = clip;
            videoPlayer.isLooping = true;               // infinite loop
            videoPlayer.playOnAwake = false;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = videoTexture;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.None; // muted video
            videoPlayer.aspectRatio = VideoAspectRatio.Stretch;
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted += vp => vp.Play();
        }

        private void StartAmbient()
        {
            var clip = Resources.Load<AudioClip>("music-heroic-age");
            if (clip == null) return;
            var src = gameObject.AddComponent<AudioSource>();
            src.clip = clip;
            src.loop = true;
            float saved = PlayerPrefs.GetFloat(VolumeKeys.Music, VolumeKeys.MusicDefault);
            src.volume = Mathf.Clamp01(saved) * 0.5f; // gentle
            src.Play();
        }

        private Font UiFont()
        {
            var f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return f != null ? f : Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        private GameObject MakePanel(Transform parent, string name, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private Text MakeText(Transform parent, string name, string text, int size,
            Color color, TextAnchor anchor, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, FontStyle style = FontStyle.Bold)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
            var t = go.GetComponent<Text>();
            t.text = text; t.font = UiFont(); t.fontSize = size; t.color = color;
            t.alignment = anchor; t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        private void MakeLogo(Transform parent)
        {
            // Same stone/compass logo as Main Menu, transparent PNG, no shade panel.
            var tex = Resources.Load<Texture2D>("LoadingLogo");
            if (tex == null)
            {
                Debug.LogWarning("[Loading] LoadingLogo.png not found in Resources, using text title.");
                MakeText(parent, "Title", "THE LOST EXPLORER", 54,
                    new Color(1f, 0.85f, 0.45f), TextAnchor.MiddleCenter,
                    new Vector2(0.2f, 0.86f), new Vector2(0.8f, 0.97f),
                    Vector2.zero, Vector2.zero);
                return;
            }
            var go = new GameObject("LoadingLogo", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.97f);
            rt.anchorMax = new Vector2(0.5f, 0.97f);
            rt.pivot = new Vector2(0.5f, 1f);
            float width = 1920f * 0.45f;              // 45% of reference width
            float height = width * 413f / 1344f;      // original logo aspect
            rt.sizeDelta = new Vector2(width, height);
            rt.anchoredPosition = Vector2.zero;
            logoImage = go.GetComponent<Image>();
            logoImage.sprite = Sprite.Create(tex,
                new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            logoImage.preserveAspect = true;
            logoImage.raycastTarget = false;
            var c = logoImage.color; c.a = 0f; logoImage.color = c; // fade in Update
        }

        private void BuildUI()
        {
            var canvasGo = new GameObject("LoadingCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasGo.transform;

            // Fallback dark background (behind video)
            MakePanel(root, "FallbackBackground", new Color(0.05f, 0.07f, 0.16f, 1f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            // Looping video background
            var videoGo = new GameObject("LoadingVideoBackground",
                typeof(RectTransform), typeof(RawImage));
            videoGo.transform.SetParent(root, false);
            var vrt = videoGo.GetComponent<RectTransform>();
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = Vector2.zero; vrt.offsetMax = Vector2.zero;
            videoGo.GetComponent<RawImage>().color = Color.white;

            // Soft dark strip at bottom so bar/text stay readable
            MakePanel(root, "BottomShade", new Color(0f, 0f, 0f, 0.38f),
                new Vector2(0f, 0f), new Vector2(1f, 0.30f), Vector2.zero, Vector2.zero);

            MakeLogo(root); // original-style logo at top, same as Main Menu

            loadingText = MakeText(root, "LoadingText", "Loading...", 40, Color.white,
                TextAnchor.MiddleLeft,
                new Vector2(0.18f, 0.185f), new Vector2(0.55f, 0.245f),
                Vector2.zero, Vector2.zero);

            percentText = MakeText(root, "PercentText", "0%", 40,
                new Color(1f, 0.85f, 0.45f), TextAnchor.MiddleRight,
                new Vector2(0.65f, 0.185f), new Vector2(0.82f, 0.245f),
                Vector2.zero, Vector2.zero);

            // Loading bar background + golden fill
            var barBg = MakePanel(root, "LoadingBarBackground",
                new Color(0.08f, 0.06f, 0.04f, 0.85f),
                new Vector2(0.18f, 0.135f), new Vector2(0.82f, 0.175f),
                Vector2.zero, Vector2.zero);
            var fillGo = new GameObject("LoadingBarFill",
                typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(barBg.transform, false);
            var frt = fillGo.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
            frt.offsetMin = new Vector2(4f, 4f); frt.offsetMax = new Vector2(-4f, -4f);
            barFill = fillGo.GetComponent<Image>();
            barFill.color = new Color(1f, 0.72f, 0.18f, 1f);
            barFill.type = Image.Type.Filled;
            barFill.fillMethod = Image.FillMethod.Horizontal;
            barFill.fillOrigin = 0;
            barFill.fillAmount = 0f;
            // Filled image needs a sprite
            var tex = new Texture2D(4, 4);
            for (int x = 0; x < 4; x++)
                for (int y = 0; y < 4; y++) tex.SetPixel(x, y, Color.white);
            tex.Apply();
            barFill.sprite = Sprite.Create(tex, new Rect(0, 0, 4, 4),
                new Vector2(0.5f, 0.5f));

            // Tip panel
            var tip = MakePanel(root, "TipPanel", new Color(0.05f, 0.04f, 0.03f, 0.72f),
                new Vector2(0.24f, 0.035f), new Vector2(0.76f, 0.105f),
                Vector2.zero, Vector2.zero);
            MakeText(tip.transform, "TipText",
                "Tip: Press H to ask the spirit bird for a hint.", 30,
                new Color(1f, 0.93f, 0.78f), TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, new Vector2(16f, 4f), new Vector2(-16f, -4f),
                FontStyle.Normal);

            pressKeyText = MakeText(root, "PressKeyText", "Press any key", 36,
                Color.white, TextAnchor.MiddleCenter,
                new Vector2(0.35f, 0.25f), new Vector2(0.65f, 0.32f),
                Vector2.zero, Vector2.zero);
            pressKeyText.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (videoTexture != null) videoTexture.Release();
        }
    }
}
