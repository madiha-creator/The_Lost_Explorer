using System;

namespace LostExplorer
{
    /// <summary>
    /// Decides when to ask the server and when to show a saved hint. Plain C#, no Unity code.
    /// The player gets an answer every time, except while an earlier hint is still loading.
    /// </summary>
    public sealed class GuideLogic
    {
        /// <summary>The server allows about 10 requests per minute.</summary>
        public const double SecondsBetweenRequests = 6;

        /// <summary>The first hint after a quiet time took 4.97 seconds, so 5 was too short.</summary>
        public const int RequestTimeoutSeconds = 8;

        private readonly ProgressState progress;
        private readonly Func<GameArea> currentArea;
        private readonly FallbackHintStore savedHints;
        private readonly IHintSender sender;
        private readonly Func<string, HintReply> parseReply;
        private readonly Func<double> clock;

        private bool waiting;
        private double lastRequestAt = double.NegativeInfinity;

        public GuideLogic(
            ProgressState progress,
            Func<GameArea> currentArea,
            FallbackHintStore savedHints,
            IHintSender sender,
            Func<string, HintReply> parseReply,
            Func<double> clock)
        {
            this.progress = progress;
            this.currentArea = currentArea;
            this.savedHints = savedHints;
            this.sender = sender;
            this.parseReply = parseReply;
            this.clock = clock;
        }

        /// <summary>True when a request starts, false when it ends. Not sent for hints that need no request.</summary>
        public event Action<bool> HintLoading;

        public event Action<string> HintReady;

        public void RequestHint(string question)
        {
            if (waiting) return;

            GameArea area = currentArea();
            string saved = savedHints.Get(area, progress.AwakeningLevel);
            double now = clock();

            // At level 0 the bird is still trapped, so there is no AI guide yet.
            if (progress.AwakeningLevel == 0 || now - lastRequestAt < SecondsBetweenRequests)
            {
                HintReady?.Invoke(saved);
                return;
            }

            lastRequestAt = now;
            HintLoading?.Invoke(true);
            waiting = true;
            sender.Send(HintRules.CreateRequest(progress, area, question), result =>
            {
                waiting = false;
                string hint = HintRules.ReadHint(result, parseReply) ?? saved;
                HintLoading?.Invoke(false);
                HintReady?.Invoke(hint);
            });
        }
    }
}
