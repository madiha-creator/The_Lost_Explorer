using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>One area of the island, as a circle on the ground. Plain C#, no Unity code.</summary>
    public readonly struct AreaCircle
    {
        private readonly GameArea area;
        private readonly float x, z, radius;

        public AreaCircle(GameArea area, float x, float z, float radius)
        {
            this.area = area;
            this.x = x;
            this.z = z;
            this.radius = radius;
        }

        /// <summary>
        /// The area where the player is. Between the circles it stays the last one.
        /// If two circles overlap, the player is in the one whose middle is nearer, compared with its size.
        /// </summary>
        public static GameArea Find(IEnumerable<AreaCircle> circles, float playerX, float playerZ, GameArea last)
        {
            GameArea found = last;
            double best = 1.0;
            foreach (AreaCircle circle in circles)
            {
                if (circle.radius <= 0f) continue;
                double dx = playerX - circle.x, dz = playerZ - circle.z;
                double part = Math.Sqrt(dx * dx + dz * dz) / circle.radius;
                if (part > best) continue;
                best = part;
                found = circle.area;
            }
            return found;
        }
    }
}
