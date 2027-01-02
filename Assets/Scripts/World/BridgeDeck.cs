using System;

namespace LostExplorer
{
    /// <summary>
    /// How high the planks of RealVineBridge are. Plain C#, no Unity code.
    /// The numbers were measured in the model file. The bridge goes along x, and 0 is its middle.
    /// </summary>
    public static class BridgeDeck
    {
        private const float HalfWidth = 0.72f;

        // From the middle to the end. Both halves are the same.
        private static readonly float[] Along = { 0f, 0.5f, 1f, 1.5f, 2f, 2.66f };
        private static readonly float[] Height = { 1.15f, 1.12f, 1.02f, 0.90f, 0.70f, 0f };

        /// <summary>In the units of the model. 0 when the point is not on the bridge.</summary>
        public static float HeightAt(float x, float z)
        {
            float distance = Math.Abs(x);
            if (Math.Abs(z) > HalfWidth) return 0f;
            for (int i = 1; i < Along.Length; i++)
            {
                if (distance > Along[i]) continue;
                float part = (distance - Along[i - 1]) / (Along[i] - Along[i - 1]);
                return Height[i - 1] + (Height[i] - Height[i - 1]) * part;
            }
            return 0f;
        }
    }
}
