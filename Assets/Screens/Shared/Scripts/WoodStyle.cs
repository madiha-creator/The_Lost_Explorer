using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>The wood and gold look of the main menu, for screens that build their UI from code.</summary>
    public static class WoodStyle
    {
        public static readonly Color Gold = new Color(1f, 0.85f, 0.45f);
        public static readonly Color Cream = new Color(1f, 0.96f, 0.86f);

        private static Sprite wood;

        /// <summary>A 1920x1080 canvas. A higher order is drawn on top.</summary>
        public static GameObject MakeCanvas(string name, int order)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return go;
        }

        /// <summary>Buttons need an EventSystem in the scene.</summary>
        public static void MakeEventSystemIfMissing()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        public static Image MakeWoodPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.sprite = WoodSprite();
            image.type = Image.Type.Sliced;
            Place(image.rectTransform, anchorMin, anchorMax);
            return image;
        }

        public static Button MakeWoodButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax,
            UnityAction onClick, int fontSize = 30)
        {
            Image image = MakeWoodPanel(parent, label + "Button", anchorMin, anchorMax);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            // Without this, Enter would press the last clicked button again.
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(onClick);
            MakeText(image.transform, label, fontSize, Vector2.zero, Vector2.one, Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            return button;
        }

        /// <summary>From 0 to 1, like the sliders in the main menu.</summary>
        public static Slider MakeSlider(Transform parent, Vector2 anchorMin, Vector2 anchorMax, UnityAction<float> onChange)
        {
            var go = new GameObject("Slider", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Place(go.GetComponent<RectTransform>(), anchorMin, anchorMax);

            MakeBlock(go.transform, "Background", new Color(0.25f, 0.22f, 0.18f, 1f));
            Image fill = MakeBlock(go.transform, "Fill", new Color(1f, 0.78f, 0.30f, 1f));
            Image handle = MakeBlock(go.transform, "Handle", Color.white);
            handle.rectTransform.sizeDelta = new Vector2(28f, 0f);

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.navigation = new Navigation { mode = Navigation.Mode.None };
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.onValueChanged.AddListener(onChange);
            return slider;
        }

        /// <summary>A plain color that fills its parent.</summary>
        public static Image MakeBlock(Transform parent, string name, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            Place(image.rectTransform, Vector2.zero, Vector2.one);
            return image;
        }

        public static Text MakeText(Transform parent, string text, int size, Vector2 anchorMin, Vector2 anchorMax,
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
            Place(t.rectTransform, anchorMin, anchorMax);
            var shadow = go.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return t;
        }

        public static void Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // The same drawing as the wooden buttons in MainMenuController.
        private static Sprite WoodSprite()
        {
            if (wood != null) return wood;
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
                var brown = new Color(0.36f + 0.10f * v + grain + plank,
                                      0.23f + 0.06f * v + grain * 0.7f + plank,
                                      0.12f + 0.03f * v + plank * 0.5f, 0.96f);
                float border = Mathf.Clamp01(1f - Mathf.Abs(d - (r - 3f)) / 3.5f);
                var c = Color.Lerp(brown, new Color(0.98f, 0.78f, 0.32f, 1f), border);
                c.a *= inside;
                pixels[y * w + x] = c;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            wood = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
            return wood;
        }
    }
}
