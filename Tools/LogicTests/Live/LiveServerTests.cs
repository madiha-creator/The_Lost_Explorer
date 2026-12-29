using System.Net;
using System.Text;
using Xunit.Abstractions;

namespace LostExplorer.Tests;

/// <summary>Sends 3 requests to the real server, and one of them uses the real AI. Needs internet.</summary>
public class LiveServerTests(ITestOutputHelper output)
{
    private static readonly string Server =
        Environment.GetEnvironmentVariable("LIVE_SERVER_URL") ?? "https://the-lost-explorer-blue.vercel.app";

    // Unity waits only 8 seconds. Here we wait longer, to see the real reply and its time.
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    [Fact]
    public async Task Health_is_ok()
    {
        (HttpStatusCode status, string body) = await Send(new HttpRequestMessage(HttpMethod.Get, Server + "/health"));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal("{\"status\":\"ok\"}", body);
    }

    [Fact]
    public async Task Shrine_hint_at_level_1_has_hint_and_source()
    {
        var progress = new ProgressState();
        progress.Set(GameFlag.JournalRead);
        progress.Set(GameFlag.BirdFreed);
        HintRequest request = HintRules.CreateRequest(progress, GameArea.Shrine, "What should I do?");

        (HttpStatusCode status, string body) = await PostHint(request);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.NotNull(HintRules.ReadHint(new HintResult((long)status, body), Json.Read<HintReply>));
        Assert.Contains(Json.Read<HintReply>(body).source, new[] { "ai", "fallback" });
    }

    [Fact]
    public async Task Area_beach_is_refused()
    {
        (HttpStatusCode status, _) = await PostHint(new HintRequest { area = "beach", awakening_level = 1 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, status);
    }

    private Task<(HttpStatusCode, string)> PostHint(HintRequest request) =>
        Send(new HttpRequestMessage(HttpMethod.Post, Server + "/v1/hint")
        {
            Content = new StringContent(Json.Write(request), Encoding.UTF8, "application/json")
        });

    private async Task<(HttpStatusCode, string)> Send(HttpRequestMessage message)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        using HttpResponseMessage reply = await Http.SendAsync(message);
        string body = await reply.Content.ReadAsStringAsync();
        output.WriteLine($"{message.Method} {message.RequestUri}");
        output.WriteLine($"{(int)reply.StatusCode} after {watch.Elapsed.TotalSeconds:0.00}s: {body}");
        return (reply.StatusCode, body);
    }
}
