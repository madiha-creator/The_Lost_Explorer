using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>Remembers what the player has done. Plain C#, no Unity code.</summary>
    public sealed class ProgressState
    {
        private readonly HashSet<GameFlag> flags = new HashSet<GameFlag>();
        private int reportedLevel;

        /// <summary>Sends the flag, and true when it was set or false when Reset cleared it.</summary>
        public event Action<GameFlag, bool> FlagChanged;

        /// <summary>Sends the new level.</summary>
        public event Action<int> AwakeningLevelChanged;

        /// <summary>From 0 (asleep) to 3 (awake). Flags are only removed by Reset, so it never goes down by itself.</summary>
        public int AwakeningLevel
        {
            get
            {
                if (Has(GameFlag.GateOpened)) return 3;
                if (Has(GameFlag.PuzzleSolved)) return 2;
                if (Has(GameFlag.BirdFreed)) return 1;
                return 0;
            }
        }

        public bool CanOpenShrine => Has(GameFlag.HasRoyalKey);

        public bool CanOpenGate =>
            Has(GameFlag.HasCrest) &&
            Has(GameFlag.HasLife) &&
            Has(GameFlag.HasLight) &&
            Has(GameFlag.GuardianBeaten);

        public bool Has(GameFlag flag) => flags.Contains(flag);

        public void Set(GameFlag flag)
        {
            if (!flags.Add(flag)) return;
            FlagChanged?.Invoke(flag, true);
            ReportLevel();
        }

        public void Reset()
        {
            var cleared = new List<GameFlag>(flags);
            flags.Clear();
            foreach (GameFlag flag in cleared) FlagChanged?.Invoke(flag, false);
            ReportLevel();
        }

        // Compares with the last level sent, so listeners stay correct
        // even when one of them sets another flag.
        private void ReportLevel()
        {
            if (AwakeningLevel == reportedLevel) return;
            reportedLevel = AwakeningLevel;
            AwakeningLevelChanged?.Invoke(reportedLevel);
        }
    }
}
