using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>For testing only. A column of wooden buttons on the right side, for the test scenes.</summary>
    public sealed class TestButtons
    {
        private const float ButtonHeight = 0.065f;
        private const float ButtonStep = 0.08f;

        private readonly List<Button> buttons = new List<Button>();
        private readonly GameObject canvas;

        public TestButtons()
        {
            WoodStyle.MakeEventSystemIfMissing();
            canvas = WoodStyle.MakeCanvas("TestButtonsCanvas", 50);
        }

        public Transform Root => canvas.transform;

        public void Add(string label, UnityAction onClick)
        {
            float top = 0.96f - buttons.Count * ButtonStep;
            buttons.Add(WoodStyle.MakeWoodButton(canvas.transform, label,
                new Vector2(0.74f, top - ButtonHeight), new Vector2(0.98f, top), onClick));
        }

        /// <summary>Call this in OnDisable.</summary>
        public void Remove()
        {
            foreach (Button button in buttons)
                if (button != null) button.onClick.RemoveAllListeners();
            buttons.Clear();
            if (canvas != null) Object.Destroy(canvas);
        }
    }
}
