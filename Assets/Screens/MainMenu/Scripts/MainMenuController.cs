using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace LostExplorer
{
    // Main menu over a looping Flow-generated video background (real movement:
    // island, waterfall, clouds, spirit bird), with real wooden-style UGUI
    // buttons, original-style stone/gold logo with compass emblem, floating golden dust, staggered button entrance,
    // hover golden pop, click/hover sounds, music, How to Play + Settings
    // panels. Play / Enter loads the Loading scene.
    public class MainMenuController : MonoBehaviour
    {
        GameObject howPanel, settingsPanel;
        Image logoImage;
        bool loadingStarted;
        Slider musicSlider, sfxSlider;

        VideoPlayer videoPlayer;
        RenderTexture videoTexture;
        Sprite softDot;
        Sprite goldenButtonSprite;
        Sprite woodenButtonSprite;
        float startTime;

        AudioSource musicSource;
        AudioSource sfxSource;
        AudioClip clickClip;
        AudioClip hoverClip;
        float musicVolume;
        float sfxVolume;

        class MenuButton
        {
            public RectTransform rt;
            public CanvasGroup group;
            public ButtonHover hover;
            public Vector2 basePos;
            public float delay;
            public bool isPlay;
            public Image goldenGlow;
            public float hoverK;
        }
        readonly List<MenuButton> menuButtons = new List<MenuButton>();

        class Particle
        {
            public RectTransform rt;
            public Image img;
            public Vector2 pos;
            public float speed;
            public float swayAmp;
            public float swayFreq;
            public float phase;
            public float life;
            public float lifeSpeed;
            public float maxAlpha;
        }
        readonly List<Particle> particles = new List<Particle>();
        const int ParticleCount = 36;

        void Start()
        {
            startTime = Time.time;
            softDot = MakeSoftDotSprite();
            goldenButtonSprite = MakeGoldenButtonSprite();
            woodenButtonSprite = MakeWoodenButtonSprite();
            SetupAudio();
            BuildUI();
            StartVideo();
            ApplyVolumes();
            if (musicSource != null && musicSource.clip != null && !musicSource.isPlaying)
                musicSource.Play();
        }

        void OnDestroy()
        {
            if (videoTexture != null) videoTexture.Release();
        }

        void SetupAudio()
        {
            musicVolume = PlayerPrefs.GetFloat("LE_MusicVolume", 0.5f);
            sfxVolume = PlayerPrefs.GetFloat("LE_SfxVolume", 0.8f);

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.clip = Resources.Load<AudioClip>("music-call-to-adventure");
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
            clickClip = Resources.Load<AudioClip>("ui-click");
            hoverClip = Resources.Load<AudioClip>("ui-hover");
        }

        void ApplyVolumes()
        {
            if (musicSource != null) musicSource.volume = Mathf.Clamp01(musicVolume) * 0.5f;
            if (sfxSource != null) sfxSource.volume = Mathf.Clamp01(sfxVolume) * 0.9f;
        }

        void PlayHoverSound()
        {
            if (sfxSource != null && hoverClip != null)
                sfxSource.PlayOneShot(hoverClip, 0.35f);
        }

        void PlayClickSound()
        {
            if (sfxSource != null && clickClip != null)
                sfxSource.PlayOneShot(clickClip, 0.85f);
        }

        void StartVideo()
        {
            var clip = Resources.Load<VideoClip>("MainMenuBackgroundLoop");
            if (clip == null)
            {
                Debug.LogWarning("[MainMenu] MainMenuBackgroundLoop.mp4 not found in Resources; showing fallback image.");
                return;
            }
            videoTexture = new RenderTexture(1280, 720, 0);
            var raw = GameObject.Find("MainMenuVideoBackground")?.GetComponent<RawImage>();
            if (raw != null) raw.texture = videoTexture;

            videoPlayer = gameObject.AddComponent<VideoPlayer>();
            videoPlayer.clip = clip;
            videoPlayer.isLooping = true;
            videoPlayer.playOnAwake = false;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = videoTexture;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
            videoPlayer.aspectRatio = VideoAspectRatio.Stretch;
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted += vp => vp.Play();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
            {
                if (!AnyPanelOpen()) { PlayClickSound(); ShowLoading(); }
            }
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                HidePanel(howPanel);
                HidePanel(settingsPanel);
            }
            AnimateMenu();
        }

        bool AnyPanelOpen()
        {
            return (howPanel != null && howPanel.activeSelf)
                || (settingsPanel != null && settingsPanel.activeSelf);
        }

        void AnimateMenu()
        {
            float t = Time.time - startTime;

            // Logo gentle fade-in with the menu entrance.
            if (logoImage != null)
            {
                float lt = Mathf.Clamp01(t / 0.9f);
                float lease = 1f - Mathf.Pow(1f - lt, 3f);
                logoImage.color = new Color(1f, 1f, 1f, lease);
            }

            foreach (var b in menuButtons)
            {
                float et = Mathf.Clamp01((t - b.delay) / 0.55f);
                float ease = 1f - Mathf.Pow(1f - et, 3f);
                b.group.alpha = ease;
                Vector2 entrance = new Vector2(0f, -46f * (1f - ease));
                b.rt.anchoredPosition = b.basePos + entrance;

                bool hovered = b.hover != null && b.hover.IsHovered;
                bool pressed = b.hover != null && b.hover.IsPressed;
                float step = Time.deltaTime / (hovered ? 0.16f : 0.14f);
                b.hoverK = Mathf.MoveTowards(b.hoverK, hovered ? 1f : 0f, step);
                float pop = EaseOutBack(b.hoverK);
                float target = 1f + 0.12f * pop;
                if (pressed) target = 1.03f;
                else if (b.isPlay && !hovered && b.hoverK <= 0.001f)
                    target = 1f + 0.022f * (0.5f + 0.5f * Mathf.Sin(t * 2.2f));
                float cur = b.rt.localScale.x;
                float next = Mathf.Lerp(cur, target, Time.deltaTime * 18f);
                b.rt.localScale = new Vector3(next, next, 1f);
                if (b.goldenGlow != null)
                {
                    var gc = b.goldenGlow.color;
                    gc.a = 0.85f * Mathf.Clamp01(b.hoverK);
                    b.goldenGlow.color = gc;
                }
            }

            foreach (var p in particles)
            {
                p.life += p.lifeSpeed * Time.deltaTime;
                if (p.life >= 1f) RespawnParticle(p, false);
                p.pos.y += p.speed * Time.deltaTime;
                float sway = Mathf.Sin(Time.time * p.swayFreq + p.phase) * p.swayAmp;
                p.rt.anchoredPosition = new Vector2(p.pos.x + sway, p.pos.y);
                var c = p.img.color;
                c.a = p.maxAlpha * Mathf.Sin(p.life * Mathf.PI);
                p.img.color = c;
            }
        }

        void RespawnParticle(Particle p, bool anywhere)
        {
            float x = Random.Range(-940f, 940f);
            float y = anywhere ? Random.Range(-520f, 520f) : -540f;
            p.pos = new Vector2(x, y);
            p.speed = Random.Range(16f, 42f);
            p.swayAmp = Random.Range(6f, 22f);
            p.swayFreq = Random.Range(0.4f, 1.1f);
            p.phase = Random.Range(0f, Mathf.PI * 2f);
            p.life = anywhere ? Random.value : 0f;
            p.lifeSpeed = Random.Range(0.05f, 0.11f);
            p.maxAlpha = Random.Range(0.5f, 0.95f);
            float size = Random.Range(5f, 16f);
            p.rt.sizeDelta = new Vector2(size, size);
        }

        Sprite MakeSoftDotSprite()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            var pixels = new Color[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x - n / 2f) / (n / 2f);
                float dy = (y - n / 2f) / (n / 2f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d);
                pixels[y * n + x] = new Color(1f, 1f, 1f, a * a);
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
        }

        static float EaseOutBack(float k)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = k - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }

        Sprite MakeGoldenButtonSprite()
        {
            const int w = 128, h = 64, r = 18;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(r - x, x - (w - 1 - r), 0f);
                float dy = Mathf.Max(r - y, y - (h - 1 - r), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float inside = Mathf.Clamp01(r - d + 0.5f);
                float border = Mathf.Clamp01(1f - Mathf.Abs(d - (r - 3f)) / 3f);
                var fill = new Color(1f, 0.72f, 0.18f, 0.38f);
                var edge = new Color(1f, 0.88f, 0.42f, 0.95f);
                var c = Color.Lerp(fill, edge, border);
                c.a *= inside;
                pixels[y * w + x] = c;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
        }

        // Wooden button: dark brown planks, warm gradient, gold trim border.
        Sprite MakeWoodenButtonSprite()
        {
            const int w = 256, h = 96, r = 22;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = Mathf.Max(r - x, x - (w - 1 - r), 0f);
                float dy = Mathf.Max(r - y, y - (h - 1 - r), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float inside = Mathf.Clamp01(r - d + 0.5f);
                float v = y / (float)(h - 1);
                float grain = 0.05f * Mathf.Sin(x * 0.11f + Mathf.Sin(y * 0.35f) * 2f)
                            + 0.04f * Mathf.Sin((x + y * 3) * 0.05f);
                float plank = (y % 32 < 2) ? -0.10f : 0f;
                var wood = new Color(0.36f + 0.10f * v + grain + plank,
                                     0.23f + 0.06f * v + grain * 0.7f + plank,
                                     0.12f + 0.03f * v + plank * 0.5f, 0.96f);
                float border = Mathf.Clamp01(1f - Mathf.Abs(d - (r - 3f)) / 3.5f);
                var gold = new Color(0.98f, 0.78f, 0.32f, 1f);
                var c = Color.Lerp(wood, gold, border);
                c.a *= inside;
                pixels[y * w + x] = c;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
        }

        public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
            IPointerDownHandler, IPointerUpHandler
        {
            public bool IsHovered { get; private set; }
            public bool IsPressed { get; private set; }
            public System.Action OnHoverEnter;
            public void OnPointerEnter(PointerEventData e)
            {
                IsHovered = true;
                if (OnHoverEnter != null) OnHoverEnter();
            }
            public void OnPointerExit(PointerEventData e) { IsHovered = false; IsPressed = false; }
            public void OnPointerDown(PointerEventData e) { IsPressed = true; }
            public void OnPointerUp(PointerEventData e) { IsPressed = false; }
        }

        void BuildUI()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<InputSystemUIInputModule>();
            }

            var canvasGo = new GameObject("MainMenuCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Static fallback image behind the video (covered once video plays).
            var fallback = new GameObject("FallbackBackground");
            fallback.transform.SetParent(canvasGo.transform, false);
            var fbImage = fallback.AddComponent<Image>();
            var tex = Resources.Load<Texture2D>("MainMenuBackground");
            if (tex != null)
                fbImage.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            else
                fbImage.color = new Color(0.10f, 0.12f, 0.28f, 1f);
            fbImage.raycastTarget = false;
            Stretch(fallback.GetComponent<RectTransform>());

            // Looping video background.
            var videoGo = new GameObject("MainMenuVideoBackground");
            videoGo.transform.SetParent(canvasGo.transform, false);
            var raw = videoGo.AddComponent<RawImage>();
            raw.color = Color.white;
            raw.raycastTarget = false;
            Stretch(videoGo.GetComponent<RectTransform>());

            // Gentle dark shade at the bottom only, for readability.
            // (No top shade: its flat lower edge showed as a dark shadow
            // band behind the logo.)
            MakeShade(canvasGo.transform, "BottomShade", 0f, 0.16f, 0.30f);

            // Floating golden dust above video, below buttons.
            var dust = new GameObject("GoldenDust");
            dust.transform.SetParent(canvasGo.transform, false);
            Stretch(dust.AddComponent<RectTransform>());
            for (int i = 0; i < ParticleCount; i++)
            {
                var go = new GameObject("Mote" + i);
                go.transform.SetParent(dust.transform, false);
                var img = go.AddComponent<Image>();
                img.sprite = softDot;
                img.color = new Color(1f, 0.85f, 0.45f, 0f);
                img.raycastTarget = false;
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                var p = new Particle { rt = rt, img = img };
                RespawnParticle(p, true);
                particles.Add(p);
            }

            // Original-style logo: stone-carved LOST EXPLORER, golden THE,
            // golden compass emblem in the middle, ornamental line below.
            var logoTex = Resources.Load<Texture2D>("LostExplorerLogo");
            if (logoTex != null)
            {
                var logoGo = new GameObject("LostExplorerLogo");
                logoGo.transform.SetParent(canvasGo.transform, false);
                logoImage = logoGo.AddComponent<Image>();
                logoImage.sprite = Sprite.Create(logoTex,
                    new Rect(0, 0, logoTex.width, logoTex.height), new Vector2(0.5f, 0.5f));
                logoImage.preserveAspect = true;
                logoImage.raycastTarget = false;
                logoImage.color = new Color(1f, 1f, 1f, 0f); // fades in (AnimateMenu)
                var lrt = logoGo.GetComponent<RectTransform>();
                // Top-centre point anchor, 45% of the 1920 reference width,
                // aspect preserved, high above the buttons with no overlap.
                // (Stretch anchors + AspectRatioFitter let the logo blow up
                // to full screen, so size is set explicitly here; the
                // CanvasScaler keeps it responsive at other resolutions.)
                lrt.anchorMin = new Vector2(0.5f, 0.97f);
                lrt.anchorMax = new Vector2(0.5f, 0.97f);
                lrt.pivot = new Vector2(0.5f, 1f);
                float logoWidth = 1920f * 0.45f;
                lrt.sizeDelta = new Vector2(logoWidth,
                    logoWidth * logoTex.height / logoTex.width);
                lrt.anchoredPosition = Vector2.zero;
            }
            else
            {
                // Fallback only if the logo file is missing.
                Debug.LogWarning("[MainMenu] LostExplorerLogo.png not found in Resources; showing text title.");
                var title = MakeText(canvasGo.transform, "THE LOST EXPLORER", 96,
                    new Vector2(0.08f, 0.80f), new Vector2(0.92f, 0.97f),
                    new Color(1f, 0.84f, 0.38f), TextAnchor.MiddleCenter, FontStyle.Bold);
                var outline = title.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.25f, 0.14f, 0.02f, 0.95f);
                outline.effectDistance = new Vector2(3f, -3f);
                var shadow = title.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
                shadow.effectDistance = new Vector2(4f, -5f);
            }

            MakeText(canvasGo.transform, "Press Enter to start", 34,
                new Vector2(0.41f, 0.035f), new Vector2(0.81f, 0.10f),
                new Color(1f, 0.95f, 0.82f), TextAnchor.MiddleCenter, FontStyle.Bold);

            // Real wooden buttons, shifted right of centre (61% width)
            // so the spirit bird stays visible on the left.
            MakeMenuButton(canvasGo.transform, "PlayButton", "Play", 0.575f, ShowLoading, 0.15f, true);
            MakeMenuButton(canvasGo.transform, "HowToPlayButton", "How to Play", 0.475f, () => ShowPanel(howPanel), 0.30f, false);
            MakeMenuButton(canvasGo.transform, "SettingsButton", "Settings", 0.375f, () => ShowPanel(settingsPanel), 0.45f, false);
            MakeMenuButton(canvasGo.transform, "QuitButton", "Quit", 0.275f, QuitGame, 0.60f, false);

            howPanel = MakePanel(canvasGo.transform, "HowToPlayPanel", "How to Play",
                "WASD  -  Move\n" +
                "Mouse  -  Look around\n" +
                "Shift  -  Run\n" +
                "E  -  Interact\n" +
                "Space  -  Dodge\n" +
                "Left Click  -  Kick\n" +
                "H  -  Ask the guide for a hint\n" +
                "Q  -  Use power (Life / Light)\n" +
                "Esc  -  Pause / Close panel");

            settingsPanel = MakeSettingsPanel(canvasGo.transform);

            howPanel.SetActive(false);
            settingsPanel.SetActive(false);
        }

        void MakeShade(Transform parent, string name, float yMin, float yMax, float alpha)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = new Color(0.02f, 0.02f, 0.08f, alpha);
            img.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, yMin);
            rt.anchorMax = new Vector2(1f, yMax);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        void MakeMenuButton(Transform parent, string name, string label, float centreY,
            UnityEngine.Events.UnityAction onClick, float delay, bool isPlay)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = woodenButtonSprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(PlayClickSound);
            btn.onClick.AddListener(onClick);

            var glowGo = new GameObject("GoldenGlow");
            glowGo.transform.SetParent(go.transform, false);
            var glowImg = glowGo.AddComponent<Image>();
            glowImg.sprite = goldenButtonSprite;
            glowImg.type = Image.Type.Sliced;
            glowImg.color = new Color(1f, 1f, 1f, 0f);
            glowImg.raycastTarget = false;
            var grt = glowGo.GetComponent<RectTransform>();
            grt.anchorMin = Vector2.zero;
            grt.anchorMax = Vector2.one;
            grt.offsetMin = new Vector2(-6f, -6f);
            grt.offsetMax = new Vector2(6f, 6f);

            var text = MakeText(go.transform, label, 44, Vector2.zero, Vector2.one,
                new Color(1f, 0.96f, 0.86f), TextAnchor.MiddleCenter, FontStyle.Bold);
            var tShadow = text.gameObject.AddComponent<Shadow>();
            tShadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
            tShadow.effectDistance = new Vector2(2f, -2f);

            var rt = go.GetComponent<RectTransform>();
            // Column centre at 61% width (right of centre) so the spirit
            // bird is not hidden behind the buttons. Button is 520 of
            // 1920 reference width, so the right edge stays near 75%
            // width, well inside the screen at 16:9 and narrower.
            rt.anchorMin = rt.anchorMax = new Vector2(0.61f, centreY);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(520f, 92f);
            rt.anchoredPosition = Vector2.zero;
            var group = go.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            var hover = go.AddComponent<ButtonHover>();
            hover.OnHoverEnter = PlayHoverSound;
            menuButtons.Add(new MenuButton
            {
                rt = rt,
                group = group,
                hover = hover,
                basePos = Vector2.zero,
                delay = delay,
                isPlay = isPlay,
                goldenGlow = glowImg
            });
        }

        GameObject MakePanel(Transform parent, string name, string title, string body)
        {
            var dim = new GameObject(name);
            dim.transform.SetParent(parent, false);
            var dimImg = dim.AddComponent<Image>();
            dimImg.color = new Color(0.02f, 0.03f, 0.10f, 0.78f);
            Stretch(dim.GetComponent<RectTransform>());
            dim.AddComponent<CanvasGroup>();

            var box = new GameObject("Box");
            box.transform.SetParent(dim.transform, false);
            var boxImg = box.AddComponent<Image>();
            boxImg.color = new Color(0.13f, 0.10f, 0.07f, 0.97f);
            var brt = box.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.30f, 0.20f);
            brt.anchorMax = new Vector2(0.70f, 0.82f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;

            MakeText(box.transform, title, 54, new Vector2(0.05f, 0.84f), new Vector2(0.95f, 0.98f),
                new Color(1f, 0.85f, 0.45f), TextAnchor.MiddleCenter, FontStyle.Bold);
            MakeText(box.transform, body, 34, new Vector2(0.08f, 0.16f), new Vector2(0.92f, 0.82f),
                Color.white, TextAnchor.UpperLeft, FontStyle.Normal);
            MakeTextButton(box.transform, "Back", new Vector2(0.35f, 0.03f), new Vector2(0.65f, 0.14f),
                () => HidePanel(dim));
            return dim;
        }

        GameObject MakeSettingsPanel(Transform parent)
        {
            var dim = new GameObject("SettingsPanel");
            dim.transform.SetParent(parent, false);
            var dimImg = dim.AddComponent<Image>();
            dimImg.color = new Color(0.02f, 0.03f, 0.10f, 0.78f);
            Stretch(dim.GetComponent<RectTransform>());
            dim.AddComponent<CanvasGroup>();

            var box = new GameObject("Box");
            box.transform.SetParent(dim.transform, false);
            var boxImg = box.AddComponent<Image>();
            boxImg.color = new Color(0.13f, 0.10f, 0.07f, 0.97f);
            var brt = box.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.30f, 0.22f);
            brt.anchorMax = new Vector2(0.70f, 0.80f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;

            MakeText(box.transform, "Settings", 54, new Vector2(0.05f, 0.84f), new Vector2(0.95f, 0.98f),
                new Color(1f, 0.85f, 0.45f), TextAnchor.MiddleCenter, FontStyle.Bold);

            MakeText(box.transform, "Music Volume", 34, new Vector2(0.08f, 0.66f), new Vector2(0.92f, 0.76f),
                Color.white, TextAnchor.MiddleLeft, FontStyle.Normal);
            musicSlider = MakeSlider(box.transform, new Vector2(0.08f, 0.56f), new Vector2(0.92f, 0.65f),
                musicVolume);
            musicSlider.onValueChanged.AddListener(v =>
            {
                musicVolume = v;
                PlayerPrefs.SetFloat("LE_MusicVolume", v);
                PlayerPrefs.Save();
                ApplyVolumes();
            });

            MakeText(box.transform, "Sound Effects Volume", 34, new Vector2(0.08f, 0.40f), new Vector2(0.92f, 0.50f),
                Color.white, TextAnchor.MiddleLeft, FontStyle.Normal);
            sfxSlider = MakeSlider(box.transform, new Vector2(0.08f, 0.30f), new Vector2(0.92f, 0.39f),
                sfxVolume);
            sfxSlider.onValueChanged.AddListener(v =>
            {
                sfxVolume = v;
                PlayerPrefs.SetFloat("LE_SfxVolume", v);
                PlayerPrefs.Save();
                ApplyVolumes();
            });

            MakeTextButton(box.transform, "Back", new Vector2(0.35f, 0.04f), new Vector2(0.65f, 0.16f),
                () => HidePanel(dim));
            return dim;
        }

        Slider MakeSlider(Transform parent, Vector2 anchorMin, Vector2 anchorMax, float value)
        {
            var go = new GameObject("Slider", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            var bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0.25f, 0.22f, 0.18f, 1f);
            Stretch(bg.GetComponent<RectTransform>());

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            Stretch(fillArea.GetComponent<RectTransform>());

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fillImg = fill.GetComponent<Image>();
            fillImg.color = new Color(1f, 0.78f, 0.30f, 1f);
            Stretch(fill.GetComponent<RectTransform>());

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            Stretch(handleArea.GetComponent<RectTransform>());

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            var handleImg = handle.GetComponent<Image>();
            handleImg.color = Color.white;
            var hrt = handle.GetComponent<RectTransform>();
            hrt.sizeDelta = new Vector2(28f, 0f);

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = hrt;
            slider.targetGraphic = handleImg;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;
            return slider;
        }

        Text MakeText(Transform parent, string text, int size, Vector2 anchorMin, Vector2 anchorMax,
            Color color, TextAnchor alignment, FontStyle style)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = alignment;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return t;
        }

        void MakeTextButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax,
            UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(label + "Button");
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.sprite = woodenButtonSprite;
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(PlayClickSound);
            btn.onClick.AddListener(onClick);
            var hover = go.AddComponent<ButtonHover>();
            hover.OnHoverEnter = PlayHoverSound;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            MakeText(go.transform, label, 36, Vector2.zero, Vector2.one,
                new Color(1f, 0.96f, 0.86f), TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        void ShowPanel(GameObject panel)
        {
            if (howPanel != null && howPanel != panel) howPanel.SetActive(false);
            if (settingsPanel != null && settingsPanel != panel) settingsPanel.SetActive(false);
            if (panel == null) return;
            panel.SetActive(true);
            StopCoroutine(nameof(AnimatePanelIn));
            StartCoroutine(AnimatePanelIn(panel));
        }

        IEnumerator AnimatePanelIn(GameObject panel)
        {
            var group = panel.GetComponent<CanvasGroup>();
            var box = panel.transform.Find("Box");
            float elapsed = 0f;
            const float duration = 0.28f;
            while (elapsed < duration && panel.activeSelf)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.Clamp01(elapsed / duration);
                float ease = 1f - Mathf.Pow(1f - k, 3f);
                if (group != null) group.alpha = ease;
                if (box != null)
                {
                    float s = Mathf.Lerp(0.92f, 1f, ease);
                    box.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }
            if (group != null) group.alpha = 1f;
            if (box != null) box.localScale = Vector3.one;
        }

        void HidePanel(GameObject panel)
        {
            if (panel == null || !panel.activeSelf) return;
            StartCoroutine(AnimatePanelOut(panel));
        }

        IEnumerator AnimatePanelOut(GameObject panel)
        {
            var group = panel.GetComponent<CanvasGroup>();
            var box = panel.transform.Find("Box");
            float elapsed = 0f;
            const float duration = 0.18f;
            while (elapsed < duration && panel.activeSelf)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.Clamp01(elapsed / duration);
                if (group != null) group.alpha = 1f - k;
                if (box != null)
                {
                    float s = Mathf.Lerp(1f, 0.95f, k);
                    box.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }
            panel.SetActive(false);
            if (group != null) group.alpha = 1f;
            if (box != null) box.localScale = Vector3.one;
        }

        void ShowLoading()
        {
            if (loadingStarted) return;
            loadingStarted = true;
            StartCoroutine(LoadLoadingScene());
        }

        IEnumerator LoadLoadingScene()
        {
            yield return new WaitForSecondsRealtime(0.25f);
            SceneManager.LoadScene("Loading");
        }

        void QuitGame()
        {
#if UNITY_EDITOR
            Debug.Log("The Lost Explorer: Quit pressed - stopping Play mode in the editor.");
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
