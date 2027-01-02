namespace LostExplorer
{
    /// <summary>
    /// When a walking character makes a step sound: one for each stride on the ground, so faster when it runs.
    /// Plain C#, no Unity code.
    /// </summary>
    public sealed class StepRules
    {
        private const float MinSpeed = 0.3f;
        // Faster than this is not walking: Try Again moved the character to another place.
        private const float MaxSpeed = 15f;

        private readonly float stride;
        private readonly float minSeconds;
        private float walked;
        private float sinceStep;

        /// <summary>The stride is in metres. There are never less than minSeconds between two steps.</summary>
        public StepRules(float stride, float minSeconds)
        {
            this.stride = stride;
            this.minSeconds = minSeconds;
            sinceStep = minSeconds;
            Stop();
        }

        /// <summary>
        /// Call this every frame with the way on the ground since the last frame. True: play one step now.
        /// "quiet" is true while a screen is open.
        /// </summary>
        public bool Tick(float metres, float seconds, bool quiet)
        {
            if (seconds > 0f) sinceStep += seconds;
            if (quiet || seconds <= 0f || metres < MinSpeed * seconds || metres > MaxSpeed * seconds)
            {
                Stop();
                return false;
            }

            walked += metres;
            if (walked < stride || sinceStep < minSeconds) return false;
            walked = 0f;
            sinceStep = 0f;
            return true;
        }

        // The first step comes after half a stride.
        private void Stop() => walked = stride / 2f;
    }
}
