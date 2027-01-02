using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>
    /// Which materials and objects can sleep, and how bright the asleep materials are. Plain C#, no Unity code.
    /// The materials are in MaterialsGallery. The asleep one of "bark" is "bark_asleep".
    /// </summary>
    public static class AwakeningMaterials
    {
        public const string AsleepEnd = "_asleep";

        /// <summary>There are no asleep flowers, so they are hidden.</summary>
        public const string Flowers = "flowers";

        public const string GroundName = "Island Ground";

        /// <summary>The path of "Add Decoration", inside the object "Decoration".</summary>
        public const string PathName = "Path";
        public const string DecorationName = "Decoration";

        // The average light of each asleep texture, from 0 (black) to 1 (white), measured in the files.
        // They are very dark, and the ground and the path are the same dark grey.
        private static readonly Dictionary<string, float> Measured = new Dictionary<string, float>
        {
            { "bark", 0.055f },
            { "barkplain", 0.055f }, // The same texture as bark.
            { "fern", 0.136f },
            { "grass", 0.066f },
            { "grassground", 0.023f },
            { "ivy", 0.043f },
            { "moss", 0.036f },
            { "mountain", 0.041f },
            { "palm", 0.085f },
            { "pine", 0.033f },
            { "rock", 0.117f },
            { "soil", 0.020f },
            { "stone", 0.114f },
            { "wood", 0.052f }
        };

        /// <summary>The names of the awake materials that have an asleep one.</summary>
        public static readonly IReadOnlyList<string> Names = MakeNames();

        // The parts of a model are found with and without "Real" at the start of the name.
        private static readonly string[] AlwaysAwake = MakeAlwaysAwake();

        /// <summary>How bright an asleep material looks in the game. The path is brighter, so the player sees the way.</summary>
        public static float WantedLight(string name)
        {
            if (name == "soil") return 0.16f;
            return name == "grassground" ? 0.07f : 0.1f;
        }

        /// <summary>
        /// The asleep texture times this number has the wanted light.
        /// False for leaves: leaves_asleep.mat already has the right colour.
        /// </summary>
        public static bool TryGetBrightness(string name, out float brightness)
        {
            bool found = Measured.TryGetValue(name, out float light);
            brightness = found ? WantedLight(name) / light : 1f;
            return found;
        }

        /// <summary>"bark" for "bark_asleep". Empty when it is not an asleep material.</summary>
        public static string AwakeName(string asleepName) =>
            asleepName != null && asleepName.EndsWith(AsleepEnd, StringComparison.Ordinal)
                ? asleepName.Substring(0, asleepName.Length - AsleepEnd.Length)
                : "";

        /// <summary>
        /// Objects that never change, with everything inside them. The player and the guardian are found
        /// by their components. The vine bridge grows from the power of Life, so it is never asleep.
        /// </summary>
        public static bool IsAlwaysAwake(string objectName)
        {
            foreach (string name in AlwaysAwake)
                if (ModelNames.IsSame(objectName, name)) return true;
            return false;
        }

        private static IReadOnlyList<string> MakeNames()
        {
            var names = new List<string>(Measured.Keys) { "leaves" };
            names.Sort(StringComparer.Ordinal);
            return names;
        }

        private static string[] MakeAlwaysAwake()
        {
            var names = new List<string>
            {
                "Player", "Echo Guardian", "Royal Key", "Kings Crest", "Vine Bridge", ModelNames.Bird, ModelNames.Portal
            };
            names.AddRange(ModelNames.Symbols.Values);
            return names.ToArray();
        }
    }
}
