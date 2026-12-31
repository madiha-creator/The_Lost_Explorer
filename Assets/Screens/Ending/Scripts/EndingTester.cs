using UnityEngine;

namespace LostExplorer
{
    /// <summary>For testing only. Opens the gate, so the ending opens by itself.</summary>
    [RequireComponent(typeof(EndingController))]
    public sealed class EndingTester : MonoBehaviour
    {
        private TestButtons buttons;

        private void OnEnable()
        {
            buttons = new TestButtons();
            buttons.Add("Set flag GateOpened", SetGateOpened);
        }

        private void OnDisable() => buttons.Remove();

        private void SetGateOpened()
        {
            var progress = FindAnyObjectByType<ProgressManager>();
            if (progress == null)
            {
                Debug.LogWarning("[EndingTest] There is no ProgressManager in this scene.", this);
                return;
            }
            progress.State.Set(GameFlag.GateOpened);
            Debug.Log("[EndingTest] The gate is open. The ending opens in 3 seconds.");
        }
    }
}
