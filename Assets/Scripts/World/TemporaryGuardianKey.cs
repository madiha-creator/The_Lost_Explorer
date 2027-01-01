using UnityEngine;
using UnityEngine.InputSystem;

namespace LostExplorer
{
    /// <summary>
    /// ===== TEMPORARY - REMOVE WHEN HABIB'S GUARDIAN FIGHT IS READY =====
    /// The test key G sets GuardianBeaten, so the team can test the gate before the fight is ready.
    /// The real fight must call this when the guardian is beaten:
    ///     progress.State.Set(GameFlag.GuardianBeaten);
    /// To remove it: delete this component from "Island Gameplay" and save the scene. Then delete this file,
    /// TemporaryGuardianRule.cs, TemporaryGuardianTests.cs, its line in Logic.csproj, and the line marked
    /// TEMPORARY in IslandGameplayMenu.cs.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WorldController))]
    public sealed class TemporaryGuardianKey : MonoBehaviour
    {
        private WorldController world;

        private void Awake() => world = GetComponent<WorldController>();

        private void OnDisable() => world.IdleText = "";

        private void Update()
        {
            if (world.State == null) return;
            if (!UiLock.IsBusy && Keyboard.current != null && Keyboard.current.gKey.wasPressedThisFrame)
            {
                string text = TemporaryGuardianRule.Press(world.State);
                if (text.Length > 0) world.ShowMessage(text);
            }
            world.IdleText = TemporaryGuardianRule.Prompt(world.State);
        }
    }
}
