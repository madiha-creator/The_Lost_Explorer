using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// For testing only. A button for each flag, and buttons for the health, a reset and a late start.
    /// Esc opens the pause menu, to check that H does nothing then.
    /// </summary>
    [RequireComponent(typeof(HudController), typeof(PauseMenuController))]
    public sealed class HudTester : MonoBehaviour
    {
        private const int MaxHealth = 5;

        private HudController hud;
        private TestButtons buttons;
        private int health = MaxHealth;

        private void OnEnable()
        {
            hud = GetComponent<HudController>();
            hud.SetHealth(health, MaxHealth);

            buttons = new TestButtons(true);
            buttons.AddFlags(FindAnyObjectByType<ProgressManager>());
            buttons.Add("Health -1", () => ChangeHealth(-1));
            buttons.Add("Health +1", () => ChangeHealth(1));
            buttons.Add("HUD off / on", () => hud.enabled = !hud.enabled);
        }

        private void OnDisable() => buttons.Remove();

        private void ChangeHealth(int change)
        {
            health = Mathf.Clamp(health + change, 0, MaxHealth);
            hud.SetHealth(health, MaxHealth);
        }
    }
}
