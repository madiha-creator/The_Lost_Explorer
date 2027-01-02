using System;

namespace LostExplorer
{
    /// <summary>
    /// What wakes up at which awakening level, and how the wave spreads. Plain C#, no Unity code.
    /// x and z are metres in the Island scene, seen from above.
    /// The level itself comes from ProgressState.
    /// </summary>
    public static class AwakeningRules
    {
        public const int LastLevel = 3;

        /// <summary>Level 1 wakes everything up to here from the Spirit Cage.</summary>
        public const float CageMetres = 12f;

        /// <summary>Level 2 wakes everything up to here from the middle of the island.</summary>
        public const float MiddleMetres = 20f;

        public const float MiddleX = 0f;
        public const float MiddleZ = 0f;

        /// <summary>How wide the soft edge of the wave is on the ground.</summary>
        public const float SoftMetres = 4f;

        // So a position like 20.000001 still counts as 20.
        private const float Tolerance = 0.01f;

        // Large enough for every place of the island.
        private const float Everywhere = 10000f;

        /// <summary>The level at which an object at this place wakes up, from 1 to 3.</summary>
        public static int WakeLevel(float x, float z, float cageX, float cageZ)
        {
            if (Distance(x, z, cageX, cageZ) <= CageMetres + Tolerance) return 1;
            if (Distance(x, z, MiddleX, MiddleZ) <= MiddleMetres + Tolerance) return 2;
            return LastLevel;
        }

        /// <summary>
        /// How long the wave, the light and the fog need. The last one is shorter than 2.5 seconds,
        /// because the ending opens 3 seconds after the gate.
        /// </summary>
        public static float WaveSeconds(int level)
        {
            switch (level)
            {
                case 1: return 2f;
                case 2: return 3f;
                case 3: return 2.4f;
                default: throw new ArgumentOutOfRangeException(nameof(level));
            }
        }

        /// <summary>
        /// How far the wave of this level goes: from the cage to its 12 metres, from the stones to the far side
        /// of both circles, and from the gate to the far corners of the ground.
        /// </summary>
        public static float WaveMetres(int level)
        {
            switch (level)
            {
                case 1: return CageMetres;
                case 2: return 30f;
                case 3: return 60f;
                default: throw new ArgumentOutOfRangeException(nameof(level));
            }
        }

        /// <summary>
        /// The seconds until the wave reaches an object. Never later than WaveSeconds,
        /// so also an object far outside the island is awake in time.
        /// </summary>
        public static float WaveDelay(int level, float metres)
        {
            float part = (metres + SoftMetres / 2f) / (WaveMetres(level) + SoftMetres);
            return Math.Min(1f, part) * WaveSeconds(level);
        }

        /// <summary>The size of the wave on the ground. Behind its soft edge the ground is awake.</summary>
        public static float RingMetres(int level, float seconds)
        {
            if (seconds >= WaveSeconds(level)) return Everywhere;
            return Math.Max(0f, seconds) / WaveSeconds(level) * (WaveMetres(level) + SoftMetres);
        }

        public static float Distance(float x, float z, float toX, float toZ) =>
            (float)Math.Sqrt((x - toX) * (x - toX) + (z - toZ) * (z - toZ));
    }

    /// <summary>
    /// The time of each wave. Every level has its own wave, so a new one never stops the one before.
    /// Plain C#, no Unity code.
    /// </summary>
    public sealed class AwakeningClock
    {
        private const float NotStarted = -1f;

        private readonly float[] seconds = { 0f, NotStarted, NotStarted, NotStarted };

        /// <summary>The level of the game, also while its wave is still on the way.</summary>
        public int Level { get; private set; }

        public bool IsMoving
        {
            get
            {
                for (int level = 1; level <= AwakeningRules.LastLevel; level++)
                    if (IsRunning(level)) return true;
                return false;
            }
        }

        /// <summary>From 0 to 1, for the newest wave. The light and the fog follow it.</summary>
        public float Progress =>
            Level == 0 ? 1f : Math.Min(1f, seconds[Level] / AwakeningRules.WaveSeconds(Level));

        /// <summary>At once, without a wave. For the start of the game and after a reset.</summary>
        public void JumpTo(int level)
        {
            Level = Clamp(level);
            for (int i = 1; i <= AwakeningRules.LastLevel; i++)
                seconds[i] = i <= Level ? AwakeningRules.WaveSeconds(i) : NotStarted;
        }

        /// <summary>A higher level starts its wave. A lower level can only be a reset, so it is there at once.</summary>
        public void ChangeTo(int level)
        {
            level = Clamp(level);
            if (level < Level) JumpTo(level);
            if (level <= Level) return;
            Level = level;
            seconds[level] = 0f;
        }

        /// <summary>Call this every frame with the game time.</summary>
        public void Tick(float passed)
        {
            for (int level = 1; level <= AwakeningRules.LastLevel; level++)
                if (IsRunning(level)) seconds[level] += passed;
        }

        /// <summary>
        /// True when a wave has reached an object. The distances are from the cage, the stones and the gate.
        /// A wave wakes the objects of its own level, and also those of a lower level that still sleep.
        /// </summary>
        public bool IsAwake(int wakeLevel, float fromCage, float fromStones, float fromGate) =>
            HasReached(1, wakeLevel, fromCage) || HasReached(2, wakeLevel, fromStones)
            || HasReached(3, wakeLevel, fromGate);

        /// <summary>The size of the wave of this level on the ground. 0 when it has not started.</summary>
        public float RingMetres(int level) => AwakeningRules.RingMetres(level, seconds[level]);

        private bool HasReached(int level, int wakeLevel, float metres) =>
            level >= wakeLevel && seconds[level] >= AwakeningRules.WaveDelay(level, metres);

        private bool IsRunning(int level) =>
            seconds[level] >= 0f && seconds[level] < AwakeningRules.WaveSeconds(level);

        private static int Clamp(int level) => Math.Max(0, Math.Min(AwakeningRules.LastLevel, level));
    }
}
