using System;
using UnityEngine;

namespace LostExplorer
{
    /// <summary>Draws the sunrise from code: the sky, the sun, and dark hills in front of it.</summary>
    public static class SunrisePicture
    {
        public static Sprite MakeSky() => Draw(4, 256, (_, y) => SkyColor(y));
        public static Sprite MakeSun() => Draw(256, 256, SunColor);
        public static Sprite MakeHills() => Draw(960, 270, HillColor);

        // x and y go from 0 to 1. y is 0 at the bottom.

        public static Color SkyColor(float y)
        {
            var low = new Color(1f, 0.80f, 0.42f);
            var middle = new Color(0.95f, 0.47f, 0.28f);
            var high = new Color(0.62f, 0.24f, 0.33f);
            var top = new Color(0.24f, 0.12f, 0.30f);
            if (y < 0.40f) return Color.Lerp(low, middle, y / 0.40f);
            if (y < 0.70f) return Color.Lerp(middle, high, (y - 0.40f) / 0.30f);
            return Color.Lerp(high, top, (y - 0.70f) / 0.30f);
        }

        public static Color SunColor(float x, float y)
        {
            float distance = Mathf.Sqrt((x - 0.5f) * (x - 0.5f) + (y - 0.5f) * (y - 0.5f)) * 2f;
            float disc = Mathf.Clamp01((0.36f - distance) / 0.02f);
            float glow = Mathf.Clamp01(1f - distance);
            var color = Color.Lerp(new Color(1f, 0.82f, 0.45f), new Color(1f, 0.95f, 0.74f), disc);
            color.a = Mathf.Max(disc, 0.75f * glow * glow);
            return color;
        }

        public static Color HillColor(float x, float y)
        {
            float far = 0.62f + 0.16f * Mathf.Sin(x * 7f + 0.6f) + 0.05f * Mathf.Sin(x * 19f);
            float near = 0.34f + 0.12f * Mathf.Sin(x * 5f + 2.4f) + 0.04f * Mathf.Sin(x * 23f + 1f);
            var color = Color.Lerp(new Color(0.42f, 0.18f, 0.24f), new Color(0.17f, 0.09f, 0.14f), Edge(near, y));
            color.a = Mathf.Max(Edge(far, y), Edge(near, y));
            return color;
        }

        // 1 below the line, 0 above it, with a soft edge.
        private static float Edge(float height, float y) => Mathf.Clamp01((height - y) / 0.008f + 0.5f);

        private static Sprite Draw(int w, int h, Func<float, float, Color> colorAt)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                pixels[y * w + x] = colorAt((x + 0.5f) / w, (y + 0.5f) / h);
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect);
        }
    }
}
