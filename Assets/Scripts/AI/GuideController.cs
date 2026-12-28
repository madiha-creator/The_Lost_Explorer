using System;
using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// The island guide. The hint panel and the H key call RequestHint and listen to the two events.
    /// Remove your listeners in OnDisable.
    /// </summary>
    public sealed class GuideController : MonoBehaviour
    {
        [SerializeField] private ProgressManager progress;
        [SerializeField] private AIService ai;

        private GuideLogic logic;

        /// <summary>True when the guide starts to think, false when it stops. Saved hints come at once, without it.</summary>
        public event Action<bool> HintLoading;

        /// <summary>The text to show.</summary>
        public event Action<string> HintReady;

        private void Awake()
        {
            if (progress == null || ai == null)
            {
                Debug.LogError("[Guide] Drag the ProgressManager and the AIService into their fields.", this);
                return;
            }

            logic = new GuideLogic(
                progress.State,
                () => progress.CurrentArea,
                LoadSavedHints(),
                ai,
                JsonUtility.FromJson<HintReply>,
                () => Time.realtimeSinceStartupAsDouble);
            logic.HintLoading += loading => HintLoading?.Invoke(loading);
            logic.HintReady += hint => HintReady?.Invoke(hint);
        }

        /// <summary>The question can be empty. Text after 200 characters is cut.</summary>
        public void RequestHint(string question)
        {
            if (logic == null) HintReady?.Invoke(FallbackHintStore.GeneralHint); // Awake already showed the reason.
            else logic.RequestHint(question);
        }

        private FallbackHintStore LoadSavedHints()
        {
            var file = Resources.Load<TextAsset>("fallback_hints");
            FallbackHintStore store = FallbackHintStore.FromJson(
                file == null ? "" : file.text, JsonUtility.FromJson<FallbackHintFile>);
            if (store.Count == 0)
                Debug.LogError("[Guide] No saved hints. Check Assets/Resources/fallback_hints.json.", this);
            return store;
        }
    }
}
