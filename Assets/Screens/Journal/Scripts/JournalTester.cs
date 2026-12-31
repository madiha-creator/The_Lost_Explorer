using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// For testing only. A button for each flag. The HUD and the pause menu are here too, to check that
    /// the message does not cover the hint, and that Esc and J do not open two screens.
    /// </summary>
    [RequireComponent(typeof(JournalController), typeof(HudController), typeof(PauseMenuController))]
    public sealed class JournalTester : MonoBehaviour
    {
        private TestButtons buttons;

        private void OnEnable()
        {
            buttons = new TestButtons(true);
            buttons.AddFlags(FindAnyObjectByType<ProgressManager>());
        }

        private void OnDisable() => buttons.Remove();
    }
}
