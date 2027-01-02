using System;
using System.Collections.Generic;

namespace LostExplorer.EditorTools
{
    /// <summary>One plant, rock or log: where it stands, its size and its Y rotation.</summary>
    public readonly struct DecorationItem
    {
        public DecorationItem(DecorationKind kind, float x, float z, float size, float turn)
        {
            Kind = kind;
            X = x;
            Z = z;
            Size = size;
            Turn = turn;
        }

        public DecorationKind Kind { get; }
        public float X { get; }
        public float Z { get; }
        public float Size { get; }
        public float Turn { get; }
        public float Radius => DecorationRules.Model(Kind).Radius * Size;
    }

    /// <summary>
    /// Chooses the place of every plant. The same seed always makes the same island.
    /// Plain C#, no Unity code.
    /// </summary>
    public sealed class DecorationPlanner
    {
        public const int Seed = 2027;

        private const int MaxTries = 20000;

        // Leaves of two plants may touch, but one plant never stands inside another.
        private const float Closeness = 0.6f;

        private readonly List<DecorationItem> items = new List<DecorationItem>();
        private uint random;

        private DecorationPlanner(int seed) => random = (uint)seed * 2654435761u + 1u;

        public static IReadOnlyList<DecorationItem> Plan(int seed = Seed)
        {
            var planner = new DecorationPlanner(seed);
            planner.PlaceAll();
            return planner.items;
        }

        // The big things first, because the small plants grow around them.
        private void PlaceAll()
        {
            int side = 0;
            PlaceGroups(DecorationKind.Palm, 1, 1, 0f, () => TreeSpot(side++));
            PlaceGroups(DecorationKind.Pine, 1, 1, 0f, () => TreeSpot(side++));
            PlaceGroups(DecorationKind.Log, 1, 1, 0f, () => Spot(side++ % 2 == 0 ? -21f : 17f, 4f, -14f, 20f));
            PlaceGroups(DecorationKind.Bush, 1, 2, 2f, () => Spot(-21f, 42f, -15f, 39f));
            PlaceGroups(DecorationKind.Rock, 1, 3, 1.6f, () => Spot(-20f, 40f, -14f, 37f));
            PlaceGroups(DecorationKind.Fern, 2, 4, 1.8f, NextToSomething);
            PlaceGroups(DecorationKind.Flowers, 3, 6, 1.4f, NextToPath);
            PlaceGroups(DecorationKind.Grass, 4, 8, 1.7f,
                () => Next() < 0.6f ? NextToPath() : Spot(-24f, 48f, -17f, 43f));
        }

        private void PlaceGroups(DecorationKind kind, int smallest, int biggest, float spread, Func<GroundPoint> middle)
        {
            int left = DecorationRules.Model(kind).Count;
            for (int tries = 0; left > 0; tries++)
            {
                if (tries == MaxTries) throw new InvalidOperationException("There is no free place for " + kind + ".");
                int size = Math.Min(left, smallest + (int)(Next() * (biggest - smallest + 1)));
                if (left - size < smallest) size = left; // No plant stays alone at the end.
                if (PlaceGroup(kind, size, spread, middle())) left -= size;
            }
        }

        private bool PlaceGroup(DecorationKind kind, int size, float spread, GroundPoint middle)
        {
            int before = items.Count;
            for (int tries = 0; tries < size * 12 && items.Count < before + size; tries++)
            {
                float distance = spread * (float)Math.Sqrt(Next());
                DecorationRules.Turn(0f, distance, Next() * 360f, out float x, out float z);
                DecorationModel model = DecorationRules.Model(kind);
                float scale = model.MinSize + Next() * (model.MaxSize - model.MinSize);
                var item = new DecorationItem(kind, middle.X + x, middle.Z + z, scale, Next() * 360f);
                if (CanStand(item, model)) items.Add(item);
            }
            if (items.Count == before + size) return true;
            items.RemoveRange(before, items.Count - before);
            return false;
        }

        private bool CanStand(DecorationItem item, DecorationModel model)
        {
            if (!DecorationRules.IsFree(item.X, item.Z, item.Radius)) return false;
            if (model.IsTree && (!DecorationRules.IsTreePlace(item.X, item.Z) || DecorationRules.CanHidePlayer(item)))
                return false;
            foreach (DecorationItem other in items)
                if (DecorationRules.Length(other.X - item.X, other.Z - item.Z)
                    < (other.Radius + item.Radius) * Closeness) return false;
            return true;
        }

        private GroundPoint TreeSpot(int side)
        {
            switch (side % 3)
            {
                case 0: return Spot(-28.5f, 5f, -22f, 32f);
                case 1: return Spot(23.5f, 5f, -22f, 34f);
                default: return Spot(-4f, 18f, 25f, 3.5f);
            }
        }

        private GroundPoint NextToSomething()
        {
            DecorationItem item = items[(int)(Next() * items.Count)];
            return new GroundPoint(item.X, item.Z);
        }

        private GroundPoint NextToPath()
        {
            GroundPoint point = DecorationPath.Middle[(int)(Next() * DecorationPath.Middle.Count)];
            DecorationRules.Turn(0f, 2.5f + Next() * 4f, Next() * 360f, out float x, out float z);
            return new GroundPoint(point.X + x, point.Z + z);
        }

        private GroundPoint Spot(float x, float width, float z, float depth) =>
            new GroundPoint(x + Next() * width, z + Next() * depth);

        // From 0 to just below 1. Not System.Random, so Unity and the tests always get the same island.
        private float Next()
        {
            random ^= random << 13;
            random ^= random >> 17;
            random ^= random << 5;
            return (random >> 8) / 16777216f;
        }
    }
}
