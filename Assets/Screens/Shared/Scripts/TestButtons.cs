using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>For testing only. Wooden buttons for the test scenes: one column on the right, or two on the left.</summary>
    public sealed class TestButtons
    {
        private const float ButtonHeight = 0.065f;
        private const float ButtonStep = 0.08f;
        private const int RowsOnTheLeft = 7;

        private readonly List<Button> buttons = new List<Button>();
        private readonly GameObject canvas;
        private readonly bool onTheLeft;

        /// <summary>Use the left side when the HUD is in the scene, because the HUD is on the right.</summary>
        public TestButtons(bool onTheLeft = false)
        {
            this.onTheLeft = onTheLeft;
            WoodStyle.MakeEventSystemIfMissing();
            canvas = WoodStyle.MakeCanvas("TestButtonsCanvas", 50);
        }

        public Transform Root => canvas.transform;

        public void Add(string label, UnityAction onClick)
        {
            int row = onTheLeft ? buttons.Count % RowsOnTheLeft : buttons.Count;
            float left = onTheLeft ? 0.02f + buttons.Count / RowsOnTheLeft * 0.22f : 0.74f;
            float right = left + (onTheLeft ? 0.20f : 0.24f);
            float top = 0.96f - row * ButtonStep;
            buttons.Add(WoodStyle.MakeWoodButton(canvas.transform, label,
                new Vector2(left, top - ButtonHeight), new Vector2(right, top), onClick));
        }

        /// <summary>A button for each flag, and one for a reset.</summary>
        public void AddFlags(ProgressManager progress)
        {
            foreach (GameFlag value in Enum.GetValues(typeof(GameFlag)))
            {
                GameFlag flag = value;
                AddProgress(flag.ToString(), progress, () => progress.State.Set(flag));
            }
            AddProgress("Reset the game", progress, () => progress.ResetProgress());
        }

        private void AddProgress(string label, ProgressManager progress, UnityAction action)
        {
            Add(label, () =>
            {
                if (progress != null) action();
                else Debug.LogWarning("[Test] There is no ProgressManager in this scene.");
            });
        }

        /// <summary>Call this in OnDisable.</summary>
        public void Remove()
        {
            foreach (Button button in buttons)
                if (button != null) button.onClick.RemoveAllListeners();
            buttons.Clear();
            if (canvas != null) UnityEngine.Object.Destroy(canvas);
        }
    }
}
