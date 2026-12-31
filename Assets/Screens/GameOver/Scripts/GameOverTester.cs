using UnityEngine;

namespace LostExplorer
{
    /// <summary>For testing only. Shows the Game Over screen with and without a listener for Try Again.</summary>
    [RequireComponent(typeof(GameOverController))]
    public sealed class GameOverTester : MonoBehaviour
    {
        private GameOverController gameOver;
        private TestButtons buttons;

        private void OnEnable()
        {
            gameOver = GetComponent<GameOverController>();
            buttons = new TestButtons();
            buttons.Add("Show, game listens", () => Show(true));
            buttons.Add("Show, nobody listens", () => Show(false));
        }

        private void OnDisable()
        {
            gameOver.TryAgain -= LogTryAgain;
            buttons.Remove();
        }

        private void Show(bool listen)
        {
            gameOver.TryAgain -= LogTryAgain;
            if (listen) gameOver.TryAgain += LogTryAgain;
            gameOver.Show();
        }

        private static void LogTryAgain() => Debug.Log("[GameOverTest] Try Again: restart at the cave.");
    }
}
