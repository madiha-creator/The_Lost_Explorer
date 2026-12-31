using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>
    /// The HUD: health, objective, items, powers and the hint panel. Put one in the game scene.
    /// It never stops the player or the time. The player health code calls SetHealth.
    /// </summary>
    public sealed class HudController : MonoBehaviour
    {
        // Under the dialogue box (100) and the other screens.
        private const int CanvasOrder = 10;

        private static readonly Color Dim = new Color(1f, 1f, 1f, 0.18f);
        private static readonly Color DimText = new Color(1f, 0.96f, 0.86f, 0.45f);
        private static readonly Color Dark = new Color(0.10f, 0.07f, 0.05f, 0.75f);

        [Tooltip("Can stay empty. Then the ProgressManager in the scene is used.")]
        [SerializeField] private ProgressManager progress;
        [Tooltip("Can stay empty. Then the GuideController in the scene is used.")]
        [SerializeField] private GuideController guide;

        private sealed class Slot
        {
            public GameFlag Flag;
            public Color LitColor;
            public Image Icon;
            public Text Label;
        }

        private readonly HudProgress shown = new HudProgress();
        private readonly HealthLogic health = new HealthLogic();
        private readonly HintPanelLogic hint = new HintPanelLogic();
        private readonly List<Slot> slots = new List<Slot>();

        private GameObject canvas;
        private RectTransform healthFill;
        private Text healthText;
        private Text objectiveText;
        private GameObject hintPanel;
        private Text hintText;
        private bool missingReported;

        /// <summary>For example SetHealth(3, 5). You can call it at any time, also before the HUD is open.</summary>
        public void SetHealth(int current, int max)
        {
            if (!health.Set(current, max))
            {
                Debug.LogError("[HUD] SetHealth needs a max above 0. It got " + max + ".", this);
                return;
            }
            RefreshHealth();
        }

        private void OnEnable()
        {
            if (progress == null) progress = FindAnyObjectByType<ProgressManager>();
            if (guide == null) guide = FindAnyObjectByType<GuideController>();
            ReportMissing();

            BuildUI();
            shown.Changed += RefreshProgress;
            shown.Watch(progress == null ? null : progress.State);
            if (guide != null)
            {
                guide.HintLoading += OnHintLoading;
                guide.HintReady += OnHintReady;
            }
            RefreshHealth();
            RefreshHint();
        }

        private void OnDisable()
        {
            shown.Stop();
            shown.Changed -= RefreshProgress;
            if (guide != null)
            {
                guide.HintLoading -= OnHintLoading;
                guide.HintReady -= OnHintReady;
            }
            hint.Clear();
            RemoveUI();
        }

        private void Update()
        {
            // The guide itself ignores H while a hint is loading.
            if (guide != null && !UiLock.IsBusy
                && Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
                guide.RequestHint("");

            // Game time, so a hint is still there after a pause.
            hint.Tick(Time.deltaTime);
            RefreshHint();
        }

        private void OnHintLoading(bool loading)
        {
            hint.SetLoading(loading);
            RefreshHint();
        }

        private void OnHintReady(string text)
        {
            hint.ShowHint(text);
            RefreshHint();
        }

        private void ReportMissing()
        {
            if (missingReported || progress != null && guide != null) return;
            missingReported = true;
            var missing = new List<string>();
            if (progress == null) missing.Add("ProgressManager (the objective and the icons will not change)");
            if (guide == null) missing.Add("GuideController (H will not show a hint)");
            Debug.LogWarning("[HUD] Not found in this scene: " + string.Join(", ", missing) + ".", this);
        }

        private void RefreshHealth()
        {
            if (canvas == null) return; // OnEnable does this again.
            healthFill.anchorMax = new Vector2(health.Fraction, 1f);
            healthText.text = health.Text;
        }

        private void RefreshProgress()
        {
            objectiveText.text = shown.Objective;
            foreach (Slot slot in slots)
            {
                bool lit = shown.IsLit(slot.Flag);
                slot.Icon.color = lit ? slot.LitColor : Dim;
                slot.Label.color = lit ? WoodStyle.Cream : DimText;
            }
        }

        private void RefreshHint()
        {
            hintPanel.SetActive(hint.IsVisible);
            hintText.text = hint.Text;
        }

        private void BuildUI()
        {
            canvas = WoodStyle.MakeCanvas("HudCanvas", CanvasOrder);
            // The HUD must never catch a click.
            canvas.GetComponent<GraphicRaycaster>().enabled = false;

            // At the top right. The top left has the old text panel of IslandPlayerController.
            Transform box = WoodStyle.MakeWoodPanel(canvas.transform, "Status",
                new Vector2(0.72f, 0.66f), new Vector2(0.985f, 0.975f)).transform;

            WoodStyle.MakeText(box, "Objective", 24, new Vector2(0.06f, 0.84f), new Vector2(0.94f, 0.95f),
                WoodStyle.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            objectiveText = WoodStyle.MakeText(box, "", 28, new Vector2(0.06f, 0.70f), new Vector2(0.94f, 0.84f),
                WoodStyle.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);

            WoodStyle.MakeText(box, "Health", 24, new Vector2(0.06f, 0.54f), new Vector2(0.26f, 0.66f),
                WoodStyle.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            Image bar = WoodStyle.MakeBlock(box, "HealthBar", Dark);
            WoodStyle.Place(bar.rectTransform, new Vector2(0.27f, 0.54f), new Vector2(0.94f, 0.66f));
            healthFill = WoodStyle.MakeBlock(bar.transform, "Fill", new Color(0.78f, 0.20f, 0.15f, 1f)).rectTransform;
            healthText = WoodStyle.MakeText(bar.transform, "", 24, Vector2.zero, Vector2.one,
                WoodStyle.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);

            AddSlot(box, GameFlag.HasRoyalKey, "Royal Key", HudIcons.Key, WoodStyle.Gold);
            AddSlot(box, GameFlag.HasCrest, "King's Crest", HudIcons.Crest, WoodStyle.Gold);
            AddSlot(box, GameFlag.HasLife, "Life", HudIcons.Leaf, new Color(0.55f, 0.90f, 0.40f));
            AddSlot(box, GameFlag.HasLight, "Light", HudIcons.Sun, new Color(1f, 0.93f, 0.55f));

            WoodStyle.MakeText(box, "H  -  Ask for a hint", 20, new Vector2(0.06f, 0.035f), new Vector2(0.94f, 0.11f),
                WoodStyle.Cream, TextAnchor.MiddleCenter, FontStyle.Italic);

            Image panel = WoodStyle.MakeWoodPanel(canvas.transform, "HintPanel",
                new Vector2(0.25f, 0.04f), new Vector2(0.75f, 0.19f));
            hintPanel = panel.gameObject;
            hintText = WoodStyle.MakeText(panel.transform, "", 28, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f),
                WoodStyle.Cream, TextAnchor.MiddleCenter, FontStyle.Normal);
        }

        private void AddSlot(Transform box, GameFlag flag, string label, Func<float, float, bool> shape, Color litColor)
        {
            float left = 0.05f + slots.Count * 0.23f;
            Image back = WoodStyle.MakeBlock(box, label, Dark);
            WoodStyle.Place(back.rectTransform, new Vector2(left, 0.13f), new Vector2(left + 0.21f, 0.50f));

            Image icon = WoodStyle.MakeBlock(back.transform, "Icon", Dim);
            WoodStyle.Place(icon.rectTransform, new Vector2(0.08f, 0.30f), new Vector2(0.92f, 0.96f));
            icon.sprite = HudIcons.Make(shape);
            icon.preserveAspect = true;

            slots.Add(new Slot
            {
                Flag = flag,
                LitColor = litColor,
                Icon = icon,
                Label = WoodStyle.MakeText(back.transform, label, 16, new Vector2(0f, 0.03f), new Vector2(1f, 0.28f),
                    DimText, TextAnchor.MiddleCenter, FontStyle.Bold)
            });
        }

        private void RemoveUI()
        {
            foreach (Slot slot in slots)
            {
                if (slot.Icon == null) continue; // Its scene was closed.
                Destroy(slot.Icon.sprite.texture);
                Destroy(slot.Icon.sprite);
            }
            slots.Clear();
            if (canvas != null) Destroy(canvas);
            canvas = null;
        }
    }
}
