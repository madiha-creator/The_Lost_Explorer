using System.Collections.Generic;
using UnityEngine;
using LostExplorer.Island;

namespace LostExplorer
{
    /// <summary>
    /// Stops the player while a screen is open. A screen calls UiLock.Open(this) when it opens and
    /// UiLock.Close(this) when it closes, and also in OnDisable. Do not put this in a scene: it creates itself.
    /// </summary>
    // Runs after the player scripts. The key that closed a screen is then not also read as a kick or a dodge.
    [DefaultExecutionOrder(1000)]
    public sealed class UiLock : MonoBehaviour
    {
        private const string SpeedName = "Speed";

        private static UiLockLogic<Behaviour> logic = MakeLogic();
        private static UiLock instance;

        /// <summary>True while any screen is open.</summary>
        public static bool IsLocked => logic.IsLocked;

        /// <summary>
        /// Like IsLocked, but also true for the rest of the frame in which the last screen closed.
        /// Check this before a key opens a screen, so one press cannot close a screen and open another.
        /// </summary>
        public static bool IsBusy => logic.IsBusy;

        /// <summary>True for the screen that opened last. The screens under it should ignore keys and clicks.</summary>
        public static bool IsTop(Object screen) => logic.IsTop(screen);

        /// <summary>The player stops at the end of this frame.</summary>
        public static void Open(Object screen)
        {
            logic.Open(screen);
            if (instance != null) return;
            var go = new GameObject("UiLock");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<UiLock>();
        }

        /// <summary>The player comes back at the end of this frame, if no other screen is open.</summary>
        public static void Close(Object screen) => logic.Close(screen);

        // Needed when "Reload Domain" is off in the Enter Play Mode settings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForNewGame()
        {
            logic = MakeLogic();
            instance = null;
        }

        private void LateUpdate() => logic.Apply();

        private static UiLockLogic<Behaviour> MakeLogic() =>
            new UiLockLogic<Behaviour>(FindPlayerScripts, script => script.enabled, SetOn);

        private static IEnumerable<Behaviour> FindPlayerScripts()
        {
            foreach (IslandPlayerController player in FindObjectsByType<IslandPlayerController>()) yield return player;
            foreach (ExplorerAnimator explorer in FindObjectsByType<ExplorerAnimator>()) yield return explorer;
        }

        private static void SetOn(Behaviour script, bool on)
        {
            if (script == null) return; // Its scene was closed.
            script.enabled = on;
            if (!on) StopWalking(script);
        }

        private static void StopWalking(Behaviour script)
        {
            foreach (Animator animator in script.GetComponentsInChildren<Animator>())
            {
                if (animator.runtimeAnimatorController == null) continue;
                foreach (AnimatorControllerParameter parameter in animator.parameters)
                    if (parameter.name == SpeedName && parameter.type == AnimatorControllerParameterType.Float)
                        animator.SetFloat(parameter.nameHash, 0f);
            }
        }
    }
}
