using System;

namespace LostExplorer
{
    /// <summary>A colour from 0 to 1, the same numbers as in the Inspector.</summary>
    public readonly struct LookColor
    {
        public LookColor(float red, float green, float blue)
        {
            Red = red;
            Green = green;
            Blue = blue;
        }

        public float Red { get; }
        public float Green { get; }
        public float Blue { get; }

        public static LookColor Mix(LookColor from, LookColor to, float part) => new LookColor(
            from.Red + (to.Red - from.Red) * part,
            from.Green + (to.Green - from.Green) * part,
            from.Blue + (to.Blue - from.Blue) * part);
    }

    /// <summary>The light, the fog and the sky of one awakening level. Plain C#, no Unity code.</summary>
    public readonly struct AwakeningLook
    {
        // Weak cold sunlight, but a lot of light from all sides: grey and not dark.
        private static readonly AwakeningLook Asleep = new AwakeningLook(
            new LookColor(0.72f, 0.82f, 1f), 0.7f, new LookColor(0.8f, 0.84f, 0.9f),
            new LookColor(0.74f, 0.76f, 0.78f), 0.016f, new LookColor(0.74f, 0.76f, 0.78f));

        private static readonly AwakeningLook HalfAwake = new AwakeningLook(
            new LookColor(1f, 0.88f, 0.72f), 1.1f, new LookColor(0.7f, 0.72f, 0.74f),
            new LookColor(0.7f, 0.76f, 0.8f), 0.008f, new LookColor(0.6f, 0.68f, 0.76f));

        // The sunlight and the sky that the Island scene is saved with.
        private static readonly AwakeningLook Awake = new AwakeningLook(
            new LookColor(1f, 0.82f, 0.62f), 1.35f, new LookColor(0.64f, 0.66f, 0.68f),
            new LookColor(0.55f, 0.62f, 0.72f), 0f, new LookColor(0.45f, 0.58f, 0.72f));

        public AwakeningLook(LookColor sun, float sunStrength, LookColor shade, LookColor fog, float fogDensity,
            LookColor sky)
        {
            Sun = sun;
            SunStrength = sunStrength;
            Shade = shade;
            Fog = fog;
            FogDensity = fogDensity;
            Sky = sky;
        }

        public LookColor Sun { get; }
        public float SunStrength { get; }

        /// <summary>The light from all sides.</summary>
        public LookColor Shade { get; }

        public LookColor Fog { get; }

        /// <summary>For the fog mode Exponential Squared. 0 is no fog.</summary>
        public float FogDensity { get; }

        public LookColor Sky { get; }

        /// <summary>Level 1 only wakes the plants near the cage. The light and the fog change at level 2 and 3.</summary>
        public static AwakeningLook ForLevel(int level)
        {
            if (level <= 1) return Asleep;
            return level == 2 ? HalfAwake : Awake;
        }

        /// <summary>From one look to the other, with a slow start and a slow end. Part goes from 0 to 1.</summary>
        public static AwakeningLook Mix(AwakeningLook from, AwakeningLook to, float part)
        {
            part = Math.Max(0f, Math.Min(1f, part));
            float soft = part * part * (3f - 2f * part);
            return new AwakeningLook(
                LookColor.Mix(from.Sun, to.Sun, soft),
                from.SunStrength + (to.SunStrength - from.SunStrength) * soft,
                LookColor.Mix(from.Shade, to.Shade, soft),
                LookColor.Mix(from.Fog, to.Fog, soft),
                from.FogDensity + (to.FogDensity - from.FogDensity) * soft,
                LookColor.Mix(from.Sky, to.Sky, soft));
        }

        /// <summary>How much of an object is visible through the fog, from 0 to 1.</summary>
        public float Visibility(float metres) => (float)Math.Exp(-Math.Pow(FogDensity * metres, 2.0));
    }
}
