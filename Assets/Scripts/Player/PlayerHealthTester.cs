using UnityEngine;

namespace LostExplorer
{
    /// <summary>For testing only. Buttons that hurt the player and reset the health.</summary>
    public sealed class PlayerHealthTester : MonoBehaviour
    {
        private TestButtons buttons;

        private void OnEnable()
        {
            buttons = new TestButtons(true);
            var health = FindAnyObjectByType<PlayerHealth>();
            if (health == null)
            {
                Debug.LogError("[HealthTest] There is no PlayerHealth in this scene.", this);
                return;
            }
            buttons.Add("Hit 1", () => health.TakeDamage(1));
            buttons.Add("Hit 5", () => health.TakeDamage(5));
            buttons.Add("Reset", health.ResetHealth);
        }

        private void OnDisable() => buttons.Remove();
    }
}
