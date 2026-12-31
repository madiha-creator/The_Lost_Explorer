using System.Collections.Generic;

namespace LostExplorer
{
    /// <summary>The title and the team. The other lines are in dialogue_lines.json.</summary>
    public static class EndingText
    {
        public const string LinesId = "ending";
        public const string Title = "You awakened the island";

        public static readonly IReadOnlyList<string> Team = new[]
        {
            "Qurat Ul Ain", "Ahamed", "Habib", "Anila", "Ahmed", "Madeha"
        };
    }
}
