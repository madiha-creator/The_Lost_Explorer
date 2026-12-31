namespace LostExplorer
{
    /// <summary>What the hint panel shows, and for how long. Plain C#, no Unity code.</summary>
    public sealed class HintPanelLogic
    {
        public const float ShowSeconds = 8f;
        public const string LoadingText = "Listening to the island...";

        private bool loading;
        private float secondsLeft;

        /// <summary>Empty when the panel is hidden.</summary>
        public string Text { get; private set; } = "";

        public bool IsVisible => Text.Length > 0;

        /// <summary>For GuideController.HintLoading. The hint comes right after false.</summary>
        public void SetLoading(bool isLoading)
        {
            loading = isLoading;
            Text = isLoading ? LoadingText : "";
        }

        /// <summary>For GuideController.HintReady. A new hint replaces the old one and starts the time again.</summary>
        public void ShowHint(string hint)
        {
            loading = false;
            Text = hint ?? "";
            secondsLeft = ShowSeconds;
        }

        /// <summary>Call this every frame. The loading text has no time limit.</summary>
        public void Tick(float seconds)
        {
            if (loading || !IsVisible) return;
            secondsLeft -= seconds;
            if (secondsLeft <= 0f) Text = "";
        }

        public void Clear()
        {
            loading = false;
            Text = "";
        }
    }
}
