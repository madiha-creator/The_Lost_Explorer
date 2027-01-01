using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>Where an object stands on the ground, seen from above. Plain C#, no Unity code.</summary>
    public sealed class WorldPlace
    {
        private readonly float minX, maxX, minZ, maxZ;

        /// <summary>The symbol is only needed for a stone.</summary>
        public WorldPlace(WorldTarget target, string symbol, float minX, float maxX, float minZ, float maxZ)
        {
            Target = target;
            Symbol = symbol;
            this.minX = minX;
            this.maxX = maxX;
            this.minZ = minZ;
            this.maxZ = maxZ;
        }

        public WorldTarget Target { get; }
        public string Symbol { get; }

        /// <summary>
        /// The nearest useful place, or null. An object is near when its edge is not farther than reach,
        /// so big objects like the gate also work. If more are near, the one with the nearest middle wins.
        /// </summary>
        public static WorldPlace Nearest(IEnumerable<WorldPlace> places, float x, float z, float reach,
            Func<WorldPlace, bool> isUseful)
        {
            WorldPlace best = null;
            float bestDistance = float.MaxValue;
            foreach (WorldPlace place in places)
            {
                if (place.ToEdge(x, z) > reach || !isUseful(place)) continue;
                float distance = place.ToMiddle(x, z);
                if (distance >= bestDistance) continue;
                best = place;
                bestDistance = distance;
            }
            return best;
        }

        private float ToEdge(float x, float z) =>
            Length(Math.Max(0f, Math.Max(minX - x, x - maxX)), Math.Max(0f, Math.Max(minZ - z, z - maxZ)));

        private float ToMiddle(float x, float z) => Length(x - (minX + maxX) / 2f, z - (minZ + maxZ) / 2f);

        private static float Length(float x, float z) => (float)Math.Sqrt(x * x + z * z);
    }
}
