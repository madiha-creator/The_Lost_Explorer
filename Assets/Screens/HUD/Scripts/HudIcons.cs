using System;
using UnityEngine;

namespace LostExplorer
{
    /// <summary>Draws the white icons of the HUD from code. The HUD gives them their color.</summary>
    public static class HudIcons
    {
        private const int Size = 96;
        private const int Samples = 3; // For each pixel and direction. It makes the edges smooth.

        public static Sprite Make(Func<float, float, bool> shape)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                pixels[y * Size + x] = new Color(1f, 1f, 1f, Coverage(shape, x, y));
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect);
        }

        // x and y go from 0 to 1. y is 0 at the bottom. True is inside the shape.

        public static bool Key(float x, float y)
        {
            float ring = Distance(x - 0.27f, y - 0.52f);
            bool handle = ring < 0.20f && ring > 0.10f;
            bool shaft = x > 0.45f && x < 0.94f && Mathf.Abs(y - 0.52f) < 0.045f;
            bool teeth = y > 0.33f && y < 0.52f && (x > 0.70f && x < 0.77f || x > 0.86f && x < 0.94f);
            return handle || shaft || teeth;
        }

        /// <summary>A shield with a crown cut out of it.</summary>
        public static bool Crest(float x, float y)
        {
            float side = Mathf.Abs(x - 0.5f);
            float width = y > 0.50f ? 0.34f : 0.34f * Mathf.Sqrt(Mathf.Max(0f, (y - 0.08f) / 0.42f));
            bool shield = y < 0.90f && side < width;
            // Three points: one in the middle and one at each side.
            float point = Mathf.Abs(side - 0.10f) / 0.10f;
            bool crown = side < 0.20f && y > 0.42f && y < 0.54f + 0.16f * point;
            return shield && !crown;
        }

        public static bool Leaf(float x, float y)
        {
            // a goes along the leaf, b across it.
            float a = (x + y - 1f) * 0.7071f;
            float b = (y - x) * 0.7071f;
            bool blade = Distance(a, b + 0.26f) < 0.50f && Distance(a, b - 0.26f) < 0.50f;
            bool vein = Mathf.Abs(b) < 0.018f && a < 0.24f;
            bool stem = Mathf.Abs(b) < 0.025f && a > -0.58f && a < -0.40f;
            return blade && !vein || stem;
        }

        public static bool Sun(float x, float y)
        {
            float dx = x - 0.5f, dy = y - 0.5f;
            float distance = Distance(dx, dy);
            if (distance < 0.21f) return true;
            // Eight rays. Each one is thin at its outer end.
            const float step = Mathf.PI / 4f;
            float angle = Mathf.Atan2(dy, dx);
            float fromRay = Mathf.Abs(angle - Mathf.Round(angle / step) * step);
            return distance > 0.27f && distance < 0.45f && fromRay * distance < 0.055f * (0.50f - distance) / 0.23f;
        }

        private static float Coverage(Func<float, float, bool> shape, int x, int y)
        {
            int inside = 0;
            for (int i = 0; i < Samples; i++)
            for (int j = 0; j < Samples; j++)
                if (shape((x + (i + 0.5f) / Samples) / Size, (y + (j + 0.5f) / Samples) / Size)) inside++;
            return inside / (float)(Samples * Samples);
        }

        private static float Distance(float x, float y) => Mathf.Sqrt(x * x + y * y);
    }
}
