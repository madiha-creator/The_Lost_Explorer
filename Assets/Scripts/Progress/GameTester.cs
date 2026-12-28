using UnityEngine;

namespace LostExplorer
{
    /// <summary>
    /// For testing only. Play the game steps from the menu of this component and read the Console.
    /// Remove it from the scene when the real objects and panels work.
    /// </summary>
    public sealed class GameTester : MonoBehaviour
    {
        [SerializeField] private ProgressManager progress;
        [SerializeField] private SymbolPuzzleController puzzle;
        [SerializeField] private GuideController guide;

        [Header("Change these while playing")]
        [SerializeField] private GameArea area = GameArea.Mountain;
        [SerializeField] private string question = "What should I do?";
        [Tooltip("Symbol names with commas between them.")]
        [SerializeField] private string symbolsToPress = "sun,moon,star";

        private void OnEnable()
        {
            if (progress == null || puzzle == null || guide == null)
            {
                Debug.LogError("[Test] Fill the Progress, Puzzle and Guide fields.", this);
                enabled = false;
                return;
            }
            progress.State.FlagChanged += LogFlag;
            progress.State.AwakeningLevelChanged += LogLevel;
            puzzle.onProgressed.AddListener(LogPuzzleProgress);
            puzzle.onFailed.AddListener(LogPuzzleFailed);
            puzzle.onSolved.AddListener(LogPuzzleSolved);
            guide.HintLoading += LogLoading;
            guide.HintReady += LogHint;
        }

        private void OnDisable()
        {
            if (progress == null || puzzle == null || guide == null) return;
            progress.State.FlagChanged -= LogFlag;
            progress.State.AwakeningLevelChanged -= LogLevel;
            puzzle.onProgressed.RemoveListener(LogPuzzleProgress);
            puzzle.onFailed.RemoveListener(LogPuzzleFailed);
            puzzle.onSolved.RemoveListener(LogPuzzleSolved);
            guide.HintLoading -= LogLoading;
            guide.HintReady -= LogHint;
        }

        [ContextMenu("1 Read the journal")]
        private void ReadJournal() => Set(GameFlag.JournalRead);

        [ContextMenu("2 Free the bird, get Life and Royal Key")]
        private void FreeBird() => Set(GameFlag.BirdFreed, GameFlag.HasLife, GameFlag.HasRoyalKey);

        [ContextMenu("3 Open the shrine, get Light")]
        private void OpenShrine()
        {
            if (!Ready()) return;
            if (progress.State.CanOpenShrine) Set(GameFlag.HasLight);
            else Debug.Log("[Test] The shrine is closed. The Royal Key is missing.");
        }

        [ContextMenu("4 Press the symbols")]
        private void PressSymbols()
        {
            if (!Ready()) return;
            foreach (string symbol in symbolsToPress.Split(',')) puzzle.Press(symbol);
        }

        [ContextMenu("5 Beat the guardian")]
        private void BeatGuardian() => Set(GameFlag.GuardianBeaten);

        [ContextMenu("6 Open the gate")]
        private void OpenGate()
        {
            if (!Ready()) return;
            if (progress.State.CanOpenGate) Set(GameFlag.GateOpened);
            else Debug.Log("[Test] The gate is closed. Something is missing.");
        }

        [ContextMenu("Ask the guide")]
        private void AskGuide()
        {
            if (!Ready()) return;
            progress.SetArea(area);
            guide.RequestHint(question);
        }

        [ContextMenu("Reset")]
        private void ResetGame()
        {
            if (!Ready()) return;
            progress.ResetProgress();
            Debug.Log("[Test] Reset. Level: " + progress.State.AwakeningLevel);
        }

        private void Set(params GameFlag[] flags)
        {
            if (!Ready()) return;
            foreach (GameFlag flag in flags) progress.State.Set(flag);
        }

        private bool Ready()
        {
            if (Application.isPlaying && isActiveAndEnabled) return true;
            Debug.Log("[Test] Press Play first, and check that this component is switched on.");
            return false;
        }

        private static void LogFlag(GameFlag flag, bool isSet) => Debug.Log("[Test] " + flag + ": " + isSet);
        private static void LogLevel(int level) => Debug.Log("[Test] Awakening level: " + level);
        private static void LogPuzzleProgress(int count) => Debug.Log("[Test] Correct symbols: " + count);
        private static void LogPuzzleFailed() => Debug.Log("[Test] Wrong symbol. Start again.");
        private static void LogPuzzleSolved() => Debug.Log("[Test] Puzzle solved.");
        private static void LogLoading(bool loading) => Debug.Log("[Test] Hint loading: " + loading);
        private static void LogHint(string hint) => Debug.Log("[Test] Hint: " + hint);
    }
}
