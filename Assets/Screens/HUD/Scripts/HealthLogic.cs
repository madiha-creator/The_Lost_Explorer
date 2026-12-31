using System;

namespace LostExplorer
{
    /// <summary>The numbers of the health bar. Plain C#, no Unity code.</summary>
    public sealed class HealthLogic
    {
        private int current;
        private int max; // 0 until Set is called.

        /// <summary>From 0 to 1. Full until Set is called.</summary>
        public float Fraction => max == 0 ? 1f : (float)current / max;

        public string Text => max == 0 ? "" : current + " / " + max;

        /// <summary>Keeps current between 0 and max. False, and no change, when max is not above 0.</summary>
        public bool Set(int newCurrent, int newMax)
        {
            if (newMax <= 0) return false;
            max = newMax;
            current = Math.Max(0, Math.Min(newCurrent, newMax));
            return true;
        }
    }
}
