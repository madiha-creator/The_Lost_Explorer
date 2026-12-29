using System;

namespace LostExplorer
{
    /// <summary>Sends hint requests. AIService does this in the game, and the tests use a fake one.</summary>
    public interface IHintSender
    {
        /// <summary>Must always call done exactly once, also when the request fails.</summary>
        void Send(HintRequest request, Action<HintResult> done);
    }

    /// <summary>What came back from the server.</summary>
    public readonly struct HintResult
    {
        /// <summary>For a timeout, no internet, or any other case without a complete reply.</summary>
        public static readonly HintResult NoReply = new HintResult(0, "");

        public HintResult(long status, string body)
        {
            Status = status;
            Body = body;
        }

        /// <summary>The HTTP status, or 0 when there was no complete reply.</summary>
        public long Status { get; }

        public string Body { get; }
    }
}
