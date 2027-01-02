using System;
using System.Collections.Generic;

namespace LostExplorer.EditorTools
{
    public enum DecorationKind { Grass, Flowers, Fern, Bush, Rock, Palm, Pine, Log }

    /// <summary>One model of the decoration. The sizes and triangles were measured in the model files.</summary>
    public sealed class DecorationModel
    {
        public DecorationModel(DecorationKind kind, string file, int count, int triangles, float radius, float below,
            float minSize, float maxSize)
        {
            Kind = kind;
            File = file;
            Count = count;
            Triangles = triangles;
            Radius = radius;
            Below = below;
            MinSize = minSize;
            MaxSize = maxSize;
        }

        public DecorationKind Kind { get; }
        public string File { get; }
        public int Count { get; }
        public int Triangles { get; }

        /// <summary>In metres at size 1. For a tree this is the crown.</summary>
        public float Radius { get; }

        /// <summary>How deep the roots, or the bottom of a rock, are in the ground. In metres at size 1.</summary>
        public float Below { get; }

        public float MinSize { get; }
        public float MaxSize { get; }

        public bool IsTree => Kind == DecorationKind.Palm || Kind == DecorationKind.Pine;
        public bool IsSmallPlant =>
            Kind == DecorationKind.Grass || Kind == DecorationKind.Flowers || Kind == DecorationKind.Fern;
    }

    /// <summary>A line on the ground with a width. With one point it is a circle.</summary>
    public readonly struct GroundPlace
    {
        private readonly float fromX, fromZ, toX, toZ;

        public GroundPlace(string name, float x, float z, float radius) : this(name, x, z, x, z, radius) { }

        public GroundPlace(string name, float fromX, float fromZ, float toX, float toZ, float radius)
        {
            Name = name;
            this.fromX = fromX;
            this.fromZ = fromZ;
            this.toX = toX;
            this.toZ = toZ;
            Radius = radius;
        }

        public string Name { get; }
        public float Radius { get; }

        /// <summary>In metres from the edge. Below 0 is inside.</summary>
        public float DistanceTo(float x, float z)
        {
            float alongX = toX - fromX, alongZ = toZ - fromZ;
            float length = alongX * alongX + alongZ * alongZ;
            float part = length > 0f ? ((x - fromX) * alongX + (z - fromZ) * alongZ) / length : 0f;
            part = Math.Max(0f, Math.Min(1f, part));
            return DecorationRules.Length(x - fromX - alongX * part, z - fromZ - alongZ * part) - Radius;
        }
    }

    /// <summary>
    /// What the decoration of the island may use, and where it may stand. Plain C#, no Unity code.
    /// x and z are metres in the Island scene, seen from above.
    /// </summary>
    public static class DecorationRules
    {
        /// <summary>For all decoration together, because the game runs in a browser.</summary>
        public const int MaxTriangles = 120000;

        /// <summary>The ground goes from -30 to 30.</summary>
        public const float GroundEdge = 29f;

        // IslandPlayerController keeps the player between -22 and 22, and not behind z 24.
        private const float PlayerMaxX = 22f;
        private const float PlayerMaxZ = 24f;

        /// <summary>The symbols were on the far side of the stones. Now they look at the camera.</summary>
        public const float OldStonesTurn = 15f;
        public const float NewStonesTurn = 195f;

        public static readonly IReadOnlyList<DecorationModel> Models = new[]
        {
            new DecorationModel(DecorationKind.Grass, "RealGrass_Awake", 150, 8, 0.43f, 0.02f, 0.9f, 1.6f),
            new DecorationModel(DecorationKind.Flowers, "RealFlowers_Awake", 40, 10, 0.63f, 0.02f, 0.55f, 0.95f),
            new DecorationModel(DecorationKind.Fern, "RealFern_Awake", 25, 312, 1.04f, 0.05f, 0.8f, 1.4f),
            new DecorationModel(DecorationKind.Bush, "RealBush_Awake", 14, 564, 1f, 0.06f, 0.75f, 1.2f),
            new DecorationModel(DecorationKind.Rock, "RealRock_Small_Awake", 10, 3480, 0.35f, 0.08f, 1f, 2.2f),
            new DecorationModel(DecorationKind.Palm, "RealPalm_Awake", 7, 2496, 2.3f, 0.13f, 0.9f, 1.2f),
            new DecorationModel(DecorationKind.Pine, "RealPine_Awake", 3, 2390, 2.43f, 0.13f, 0.9f, 1.15f),
            new DecorationModel(DecorationKind.Log, "RealFallenLog_Awake", 2, 1716, 2.1f, 0.06f, 0.8f, 1.1f)
        };

        /// <summary>The size of each object from above, and 3 metres around it. The path is in DecorationPath.</summary>
        public static readonly IReadOnlyList<GroundPlace> KeepFree = new[]
        {
            new GroundPlace("Start", 0f, -6f, 3f),
            new GroundPlace("Spirit Cage", 8f, 8f, 1.35f + 3f),
            new GroundPlace("Vine Bridge", -9.2f, 11.3f, -3f, 10.1f, 1f + 3f),
            new GroundPlace("Shrine", -13f, 12f, 3.45f + 3f),
            new GroundPlace("Symbol Stones", -10.3f, 2.6f, -5.7f, 1.4f, 1.35f + 3f),
            new GroundPlace("Royal Key", 3f, 10f, 0.5f + 3f),
            new GroundPlace("Kings Crest", -3f, 14f, 0.5f + 3f),
            new GroundPlace("Echo Guardian", 0f, 14f, 6f),
            new GroundPlace("Ancient Gate", -4.7f, 20f, 4.7f, 20f, 2f + 3f)
        };

        /// <summary>The scenery that is already in the scene. Nothing may stand inside it.</summary>
        public static readonly IReadOnlyList<GroundPlace> Scenery = new[]
        {
            new GroundPlace("Waterfall", 18f, 18f, 6.75f),
            new GroundPlace("Mountain", -26f, 34f, 23.5f),
            new GroundPlace("Cliff", 24f, 28f, 8.95f),
            new GroundPlace("Tree A", -16f, -2f, 0.6f),
            new GroundPlace("Tree B", 15f, -4f, 0.6f),
            new GroundPlace("Tree C", -11f, 18f, 0.6f),
            new GroundPlace("Palm", 12f, 14f, 0.5f),
            new GroundPlace("Pine", -19f, 8f, 1f),
            new GroundPlace("Rock Large", 6f, -8f, 1.6f),
            new GroundPlace("Rock Medium", -6f, -10f, 1.2f),
            new GroundPlace("Bush", 4f, 4f, 0.95f),
            new GroundPlace("Fallen Log", -4.9f, 8.2f, -3.1f, 5.8f, 0.7f)
        };

        public static DecorationModel Model(DecorationKind kind)
        {
            foreach (DecorationModel model in Models)
                if (model.Kind == kind) return model;
            throw new ArgumentException("There is no model for " + kind + ".");
        }

        /// <summary>True when a plant with this radius is on the ground, and outside every free place.</summary>
        public static bool IsFree(float x, float z, float radius)
        {
            if (Math.Abs(x) > GroundEdge || Math.Abs(z) > GroundEdge) return false;
            return IsOutside(KeepFree, x, z, radius) && IsOutside(DecorationPath.Places, x, z, radius)
                && IsOutside(Scenery, x, z, radius);
        }

        /// <summary>Tall trees stand only at the left, right and far side of the island.</summary>
        public static bool IsTreePlace(float x, float z) => Math.Abs(x) > 17f || z > 22f;

        /// <summary>
        /// The camera is straight behind the player, so a tree can only hide the player
        /// when its crown is over the ground where the player walks.
        /// </summary>
        public static bool CanHidePlayer(DecorationItem tree)
        {
            float radius = tree.Radius, x = tree.X, z = tree.Z;
            if (tree.Kind == DecorationKind.Palm) // It leans, so its crown is not above its roots.
            {
                Turn(-1.6f * tree.Size, 0.1f * tree.Size, tree.Turn, out float crownX, out float crownZ);
                x += crownX;
                z += crownZ;
            }
            return Math.Abs(x) - radius < PlayerMaxX && z - radius < PlayerMaxZ;
        }

        public static int CountTriangles(IEnumerable<DecorationItem> items)
        {
            int sum = 0;
            foreach (DecorationItem item in items) sum += Model(item.Kind).Triangles;
            return sum;
        }

        /// <summary>Turns a point like the Y rotation of a Unity object.</summary>
        public static void Turn(float x, float z, float degrees, out float turnedX, out float turnedZ)
        {
            double angle = degrees * Math.PI / 180.0;
            float sin = (float)Math.Sin(angle), cos = (float)Math.Cos(angle);
            turnedX = x * cos + z * sin;
            turnedZ = z * cos - x * sin;
        }

        public static float Length(float x, float z) => (float)Math.Sqrt(x * x + z * z);

        private static bool IsOutside(IReadOnlyList<GroundPlace> places, float x, float z, float radius)
        {
            foreach (GroundPlace place in places)
                if (place.DistanceTo(x, z) < radius) return false;
            return true;
        }
    }
}
