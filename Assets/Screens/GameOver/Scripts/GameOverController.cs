using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LostExplorer
{
    /// <summary>
    /// The Game Over screen. Put one in the game scene and call Show when the player has no health left.
    /// Listen to TryAgain to restart at the cave. Remove your listener in OnDisable.
    /// </summary>
    public sealed class GameOverController : MonoBehaviour
    {
        private const string LinesId = "game_over";

        private readonly GameOverLogic logic = new GameOverLogic();
        private ScreenCanvas canvas;

        /// <summary>The player chose Try Again. The screen is already closed. If nobody listens, Island loads again.</summary>
        public event Action TryAgain
        {
            add => logic.TryAgain += value;
            remove => logic.TryAgain -= value;
        }

        public bool IsOpen => logic.IsOpen;

        public void Show()
        {
            if (!isActiveAndEnabled)
            {
                Debug.LogError("[GameOver] Switch this object on before you call Show.", this);
                return;
            }
            if (logic.Open()) BuildUI();
        }

        private void OnDisable() => Close();

        private void Update()
        {
            if (canvas != null) canvas.Fade();
        }

        private void Close()
        {
            logic.Close();
            if (canvas != null) canvas.Close();
            canvas = null;
        }

        private void OnTryAgain()
        {
            Close();
            if (!logic.SendTryAgain()) SceneManager.LoadScene(SceneNames.Island);
        }

        private void OnMainMenu()
        {
            Close();
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        private void BuildUI()
        {
            canvas = new ScreenCanvas("GameOverCanvas", ScreenCanvas.GameOverOrder, this, new Color(0.03f, 0.02f, 0.06f, 0.88f), 0.8f);
            Transform box = WoodStyle.MakeWoodPanel(canvas.Root, "Box", new Vector2(0.20f, 0.24f), new Vector2(0.80f, 0.78f)).transform;

            // The first line is the big one.
            string[] lines = DialogueLines.Get(LinesId);
            WoodStyle.MakeText(box, lines.FirstOrDefault() ?? "", 52, new Vector2(0.07f, 0.58f), new Vector2(0.93f, 0.92f),
                WoodStyle.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            WoodStyle.MakeText(box, string.Join("\n", lines.Skip(1)), 38, new Vector2(0.07f, 0.36f), new Vector2(0.93f, 0.56f),
                WoodStyle.Cream, TextAnchor.MiddleCenter, FontStyle.Normal);

            WoodStyle.MakeWoodButton(box, "Try Again", new Vector2(0.10f, 0.11f), new Vector2(0.47f, 0.28f), OnTryAgain, 40);
            WoodStyle.MakeWoodButton(box, "Main Menu", new Vector2(0.53f, 0.11f), new Vector2(0.90f, 0.28f), OnMainMenu, 40);
        }
    }
}
