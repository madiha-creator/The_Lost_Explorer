using UnityEngine;
using UnityEngine.UI;

namespace LostExplorer
{
    /// <summary>The small text such as "Press E to open the Shrine". It never stops the player or a click.</summary>
    public sealed class PromptPanel
    {
        // Above the HUD (10), under the journal message (20), the dialogue box (100) and the other screens.
        private const int CanvasOrder = 15;

        private readonly GameObject canvas;
        private readonly Text label;

        public PromptPanel()
        {
            canvas = WoodStyle.MakeCanvas("PromptCanvas", CanvasOrder);
            canvas.GetComponent<GraphicRaycaster>().enabled = false;
            // Above the hint panel of the HUD, which ends at 0.19.
            Image box = WoodStyle.MakeWoodPanel(canvas.transform, "Prompt",
                new Vector2(0.27f, 0.205f), new Vector2(0.73f, 0.315f));
            label = WoodStyle.MakeText(box.transform, "", 26, new Vector2(0.03f, 0.05f), new Vector2(0.97f, 0.95f),
                WoodStyle.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            canvas.SetActive(false);
        }

        /// <summary>An empty text hides the panel.</summary>
        public void Show(string text)
        {
            if (canvas == null) return; // Its scene was closed.
            canvas.SetActive(!string.IsNullOrEmpty(text));
            label.text = text;
        }

        public void Remove()
        {
            if (canvas != null) Object.Destroy(canvas);
        }
    }
}
