using System;
using System.Collections.Generic;

namespace LostExplorer.EditorTools
{
    public readonly struct GroundPoint
    {
        public GroundPoint(float x, float z)
        {
            X = x;
            Z = z;
        }

        public float X { get; }
        public float Z { get; }
    }

    /// <summary>The brown path, in the order of the game. Plain C#, no Unity code.</summary>
    public static class DecorationPath
    {
        public const float HalfWidth = 1f;

        /// <summary>How much wider or narrower each edge can be.</summary>
        public const float Uneven = 0.28f;

        /// <summary>Above the ground, so the two do not flicker.</summary>
        public const float Height = 0.03f;

        private const float Step = 0.5f;
        private const float EndLength = 1.5f;

        /// <summary>The places of the game, in their order.</summary>
        public static readonly IReadOnlyList<GroundPoint> Stops = new[]
        {
            new GroundPoint(0f, -6f), // Start
            new GroundPoint(8f, 8f), // Spirit Cage
            new GroundPoint(-6f, 10.7f), // Vine Bridge
            new GroundPoint(-13f, 12f), // Shrine
            new GroundPoint(-8f, 2f), // Symbol Stones
            new GroundPoint(0f, 14f), // Echo Guardian
            new GroundPoint(0f, 20f) // Ancient Gate
        };

        // The stops, and bends between them: around the bush and the fallen log, straight under the bridge,
        // and along the symbol stones.
        private static readonly GroundPoint[] Bends =
        {
            Stops[0], new GroundPoint(5.5f, 1f),
            Stops[1], new GroundPoint(2.5f, 9f), new GroundPoint(-3f, 10.1f),
            Stops[2], new GroundPoint(-9.2f, 11.3f),
            Stops[3], new GroundPoint(-12.8f, 5.5f),
            Stops[4], new GroundPoint(-3.5f, 2.2f), new GroundPoint(-0.5f, 7f),
            Stops[5],
            Stops[6]
        };

        /// <summary>The middle of the path, about every half metre.</summary>
        public static readonly IReadOnlyList<GroundPoint> Middle = MakeMiddle();

        /// <summary>The ground under the path, with its widest edges.</summary>
        public static readonly IReadOnlyList<GroundPlace> Places = MakePlaces();

        /// <summary>Two points for each point of the middle: the left edge, then the right edge.</summary>
        public static GroundPoint[] Edges()
        {
            var edges = new GroundPoint[Middle.Count * 2];
            float length = (Middle.Count - 1) * Step;
            for (int i = 0; i < Middle.Count; i++)
            {
                GroundPoint before = Middle[Math.Max(0, i - 1)], after = Middle[Math.Min(Middle.Count - 1, i + 1)];
                float x = after.X - before.X, z = after.Z - before.Z;
                float size = DecorationRules.Length(x, z);
                x /= size;
                z /= size;

                float along = i * Step;
                float end = Math.Min(1f, Math.Min(along, length - along) / EndLength);
                float narrow = 0.4f + 0.6f * end; // Both ends are narrower, so they are not a straight cut.
                float left = narrow * (HalfWidth + Wave(along, 0f)), right = narrow * (HalfWidth + Wave(along, 2.3f));
                edges[i * 2] = new GroundPoint(Middle[i].X - z * left, Middle[i].Z + x * left);
                edges[i * 2 + 1] = new GroundPoint(Middle[i].X + z * right, Middle[i].Z - x * right);
            }
            return edges;
        }

        /// <summary>The numbers of the edge points. Every triangle looks up, also in a narrow bend.</summary>
        public static int[] Triangles(IReadOnlyList<GroundPoint> edges)
        {
            var triangles = new List<int>();
            for (int i = 0; i + 3 < edges.Count; i += 2)
            {
                AddTriangle(triangles, edges, i, i + 2, i + 1);
                AddTriangle(triangles, edges, i + 1, i + 2, i + 3);
            }
            return triangles.ToArray();
        }

        /// <summary>Above 0 when Unity shows the triangle from above.</summary>
        public static float UpSide(GroundPoint a, GroundPoint b, GroundPoint c) =>
            (b.Z - a.Z) * (c.X - a.X) - (b.X - a.X) * (c.Z - a.Z);

        private static void AddTriangle(List<int> triangles, IReadOnlyList<GroundPoint> edges, int a, int b, int c)
        {
            bool up = UpSide(edges[a], edges[b], edges[c]) >= 0f;
            triangles.Add(a);
            triangles.Add(up ? b : c);
            triangles.Add(up ? c : b);
        }

        // Two waves that do not fit together look random, but are always the same.
        private static float Wave(float along, float start) =>
            Uneven * (float)(0.6 * Math.Sin(along * 1.3 + start) + 0.4 * Math.Sin(along * 3.1 + start * 2.0));

        private static IReadOnlyList<GroundPoint> MakeMiddle()
        {
            // A smooth line through all bends, in very small steps.
            var fine = new List<GroundPoint>();
            for (int i = 0; i + 1 < Bends.Length; i++)
                for (int part = 0; part < 100; part++)
                    fine.Add(Smooth(Bends[Math.Max(0, i - 1)], Bends[i], Bends[i + 1],
                        Bends[Math.Min(Bends.Length - 1, i + 2)], part / 100f));
            fine.Add(Bends[Bends.Length - 1]);

            var middle = new List<GroundPoint> { fine[0] };
            float walked = 0f;
            for (int i = 1; i < fine.Count; i++)
            {
                walked += DecorationRules.Length(fine[i].X - fine[i - 1].X, fine[i].Z - fine[i - 1].Z);
                if (walked < Step) continue;
                middle.Add(fine[i]);
                walked -= Step;
            }
            middle.Add(fine[fine.Count - 1]);
            return middle;
        }

        // Catmull-Rom: the line goes through b and c.
        private static GroundPoint Smooth(GroundPoint a, GroundPoint b, GroundPoint c, GroundPoint d, float t) =>
            new GroundPoint(Smooth(a.X, b.X, c.X, d.X, t), Smooth(a.Z, b.Z, c.Z, d.Z, t));

        private static float Smooth(float a, float b, float c, float d, float t) =>
            0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t
                + (3f * b - a - 3f * c + d) * t * t * t);

        private static IReadOnlyList<GroundPlace> MakePlaces()
        {
            var places = new List<GroundPlace>();
            for (int i = 0; i + 1 < Middle.Count; i++)
                places.Add(new GroundPlace("Path", Middle[i].X, Middle[i].Z, Middle[i + 1].X, Middle[i + 1].Z,
                    HalfWidth + Uneven));
            return places;
        }
    }
}
