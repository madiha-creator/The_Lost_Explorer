using UnityEngine;
using UnityEngine.InputSystem;

namespace LostExplorer
{
    /// <summary>
    /// The health of the player. Put it on the Player. It finds the guardian, the HUD and the Game Over screen
    /// in the scene by itself, and it also works when one of them is missing.
    /// </summary>
    // Runs before the guardian, so a dodge already protects in the frame in which Space is pressed.
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour
    {
        private readonly PlayerHealthLogic logic = new PlayerHealthLogic();

        private GuardianController[] guardians;
        private HudController hud;
        private GameOverController gameOver;
        private ExplorerAnimator explorer;

        /// <summary>The player really lost health. Sent before the Game Over screen opens.</summary>
        public event System.Action Hurt;

        /// <summary>Does nothing during a dodge, just after a hit, while a screen is open, or at zero health.</summary>
        public void TakeDamage(int amount)
        {
            if (!isActiveAndEnabled) return;
            if (!logic.TakeDamage(amount, Time.time, UiLock.IsLocked)) return;

            Hurt?.Invoke();
            if (explorer != null) explorer.Hit();
            ShowHealth();
            if (!logic.IsDead) return;
            if (gameOver != null) gameOver.Show();
            else Debug.LogError("[Health] The player has no health left, but this scene has no GameOverController.", this);
        }

        public void ResetHealth()
        {
            logic.Reset();
            ShowHealth();
        }

        private void OnEnable()
        {
            explorer = GetComponentInChildren<ExplorerAnimator>();
            hud = FindAnyObjectByType<HudController>();
            gameOver = FindAnyObjectByType<GameOverController>();
            // Also a guardian that is switched on later.
            guardians = FindObjectsByType<GuardianController>(FindObjectsInactive.Include);

            foreach (GuardianController guardian in guardians) guardian.onHitPlayer?.AddListener(TakeDamage);
            if (gameOver != null) gameOver.TryAgain += ResetHealth;
            ShowHealth();
        }

        private void OnDisable()
        {
            foreach (GuardianController guardian in guardians)
                if (guardian != null) guardian.onHitPlayer?.RemoveListener(TakeDamage);
            if (gameOver != null) gameOver.TryAgain -= ResetHealth;
        }

        private void Update()
        {
            // IsBusy, so the Space that closes a dialogue is not also a dodge.
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
                logic.Dodge(Time.time, UiLock.IsBusy);
        }

        private void ShowHealth()
        {
            if (hud != null) hud.SetHealth(logic.Current, PlayerHealthLogic.Max);
        }
    }
}
