using System;

namespace LostExplorer
{
    // The field names are the JSON names used by the server. Do not rename them.

    [Serializable]
    public sealed class HintRequest
    {
        public string area;
        public int awakening_level;
        public string[] discovered_clues = new string[0];
        public string question = "";
        public string guide_style = "wise";
    }

    [Serializable]
    public sealed class HintReply
    {
        public string hint;
        public string source;
    }

    /// <summary>One saved hint in Resources/fallback_hints.json.</summary>
    [Serializable]
    public sealed class FallbackHint
    {
        public string area;
        public int awakening_level;
        public string text;
    }

    [Serializable]
    public sealed class FallbackHintFile
    {
        public FallbackHint[] hints = new FallbackHint[0];
    }
}
