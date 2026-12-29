using System;
using System.Collections.Generic;
using System.Linq;

namespace LostExplorer
{
    /// <summary>The hints saved inside the game, for when the server cannot help. Plain C#, no Unity code.</summary>
    public sealed class FallbackHintStore
    {
        public const string GeneralHint = "Take your time. The island shows its path to those who look closely.";

        private readonly List<FallbackHint> hints;

        public FallbackHintStore(IEnumerable<FallbackHint> hints)
        {
            this.hints = (hints ?? Enumerable.Empty<FallbackHint>())
                .Where(hint => hint != null && !string.IsNullOrWhiteSpace(hint.text))
                .ToList();
        }

        public int Count => hints.Count;

        /// <summary>Broken JSON gives an empty store, which still returns the general hint.</summary>
        public static FallbackHintStore FromJson(string json, Func<string, FallbackHintFile> parse)
        {
            try
            {
                return new FallbackHintStore(parse(json)?.hints);
            }
            catch (Exception)
            {
                return new FallbackHintStore(null);
            }
        }

        /// <summary>The hint for this area and level, else the nearest level in this area, else the general hint.</summary>
        public string Get(GameArea area, int level)
        {
            string name = area.ToServerName();
            FallbackHint best = hints
                .Where(hint => hint.area == name)
                .OrderBy(hint => Math.Abs(hint.awakening_level - level))
                .FirstOrDefault();
            return best == null ? GeneralHint : best.text;
        }
    }
}
