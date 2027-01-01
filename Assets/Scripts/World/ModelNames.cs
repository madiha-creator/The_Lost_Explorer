using System;
using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>The names of the parts inside the models. Plain C#, no Unity code.</summary>
    public static class ModelNames
    {
        public const string Bird = "RealSpiritCage_Bird";
        public const string Portal = "RealAncientGate_Portal";

        /// <summary>The model part of each symbol.</summary>
        public static readonly IReadOnlyDictionary<string, string> Symbols = new Dictionary<string, string>
        {
            { "moon", "RealSymbolStones_Symbol3_Moon" },
            { "mountain", "RealSymbolStones_Symbol4_Mountain" },
            { "leaf", "RealSymbolStones_Symbol2_Leaf" },
            { "sun", "RealSymbolStones_Symbol1_Sun" }
        };

        /// <summary>
        /// The files start with "Real", but the parts inside them do not: "SpiritCage_Bird".
        /// Both spellings are the same part.
        /// </summary>
        public static bool IsSame(string first, string second) =>
            string.Equals(WithoutReal(first), WithoutReal(second), StringComparison.OrdinalIgnoreCase);

        private static string WithoutReal(string name)
        {
            const string real = "Real";
            string clean = (name ?? "").Trim();
            return clean.StartsWith(real, StringComparison.OrdinalIgnoreCase) ? clean.Substring(real.Length) : clean;
        }
    }
}
