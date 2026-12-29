using System.Text.Json;

namespace LostExplorer.Tests;

public class GuideLogicTests
{
    private const string GoodReply = "{\"hint\":\"From the server\",\"source\":\"ai\"}";

    private sealed class FakeSender : IHintSender
    {
        public readonly List<HintRequest> Requests = [];
        public Action<HintResult> Done;

        public void Send(HintRequest request, Action<HintResult> done)
        {
            Requests.Add(request);
            Done = done;
        }
    }

    private readonly ProgressState progress = new();
    private readonly FakeSender server = new();
    private readonly FallbackHintStore saved = ProjectFiles.SavedHints();
    private readonly List<string> events = [];
    private readonly GuideLogic guide;
    private double now = 100;

    public GuideLogicTests()
    {
        guide = new GuideLogic(progress, () => GameArea.Shrine, saved, server, Json.Read<HintReply>, () => now);
        guide.HintLoading += loading => events.Add($"loading {loading}");
        guide.HintReady += events.Add;
    }

    private string SavedHint => saved.Get(GameArea.Shrine, progress.AwakeningLevel);

    [Fact]
    public void Shows_the_hint_from_the_server()
    {
        progress.Set(GameFlag.BirdFreed);
        guide.RequestHint("Help?");
        Assert.Equal(["loading True"], events);
        server.Done(new HintResult(200, GoodReply));
        Assert.Equal(["loading True", "loading False", "From the server"], events);
    }

    [Fact]
    public void Level_0_shows_a_saved_hint_without_the_server()
    {
        progress.Set(GameFlag.JournalRead);
        guide.RequestHint("Help?");
        Assert.Empty(server.Requests);
        Assert.Equal([SavedHint], events);
    }

    [Theory]
    [InlineData(422, "{\"detail\":[]}")]
    [InlineData(429, "{\"detail\":\"Too many requests. Please wait a moment.\"}")]
    [InlineData(500, "")]
    [InlineData(422, GoodReply)]
    [InlineData(0, "")] // Timeout or no internet.
    [InlineData(200, "")]
    [InlineData(200, null)]
    [InlineData(200, "<html>")]
    [InlineData(200, "{\"hint\":\"cut o")]
    [InlineData(200, "null")]
    [InlineData(200, "{}")]
    [InlineData(200, "{\"hint\":\" \",\"source\":\"ai\"}")]
    public void Every_failure_shows_a_saved_hint_and_the_guide_still_works(int status, string body)
    {
        progress.Set(GameFlag.BirdFreed);
        guide.RequestHint("Help?");
        server.Done(new HintResult(status, body));
        Assert.Equal(["loading True", "loading False", SavedHint], events);

        now += 6;
        guide.RequestHint("Help?");
        server.Done(new HintResult(200, GoodReply));
        Assert.Equal("From the server", events[^1]);
    }

    [Fact]
    public void Only_one_request_at_a_time()
    {
        progress.Set(GameFlag.BirdFreed);
        guide.RequestHint("one");
        now += 60;
        guide.RequestHint("two");
        Assert.Single(server.Requests);
        Assert.Equal(["loading True"], events);
    }

    [Fact]
    public void Unity_waits_8_seconds_for_the_server()
    {
        Assert.Equal(8, GuideLogic.RequestTimeoutSeconds);
    }

    // The wait can now be longer than the 6 seconds between requests.
    [Fact]
    public void Slow_reply_after_7_seconds_is_shown_and_no_second_request_starts()
    {
        progress.Set(GameFlag.BirdFreed);
        guide.RequestHint("one");
        now += 7;
        guide.RequestHint("two");
        Assert.Single(server.Requests);

        server.Done(new HintResult(200, GoodReply));
        Assert.Equal(["loading True", "loading False", "From the server"], events);
    }

    [Fact]
    public void At_least_6_seconds_between_requests()
    {
        progress.Set(GameFlag.BirdFreed);
        guide.RequestHint("one");
        server.Done(new HintResult(200, GoodReply));

        now += 5.9;
        guide.RequestHint("two");
        Assert.Single(server.Requests);
        Assert.Equal(SavedHint, events[^1]);

        now += 0.1;
        guide.RequestHint("three");
        Assert.Equal(["one", "three"], server.Requests.Select(r => r.question));
    }

    [Fact]
    public void Request_json_matches_the_server_contract()
    {
        progress.Set(GameFlag.BirdFreed);
        string json = Json.Write(HintRules.CreateRequest(progress, GameArea.Shrine, null));
        Assert.Equal(
            "{\"area\":\"shrine\",\"awakening_level\":1,\"discovered_clues\":[],\"question\":\"\",\"guide_style\":\"wise\"}",
            json);

        progress.Set(GameFlag.JournalRead);
        json = Json.Write(HintRules.CreateRequest(progress, GameArea.Shrine, "Help?"));
        Assert.Contains("\"discovered_clues\":[\"journal_clue\"]", json);
        Assert.Contains("\"question\":\"Help?\"", json);
    }

    [Fact]
    public void Reply_field_names_match_the_server_contract()
    {
        var names = JsonDocument.Parse(Json.Write(new HintReply())).RootElement.EnumerateObject().Select(p => p.Name);
        Assert.Equal(["hint", "source"], names);
    }

    [Fact]
    public void Area_names_match_the_server_contract()
    {
        Assert.Equal(
            ["mountain", "jungle", "shrine", "cave", "gate"],
            Enum.GetValues<GameArea>().Select(area => area.ToServerName()));
    }

    [Fact]
    public void Long_question_is_cut_without_breaking_an_emoji()
    {
        Assert.Equal(200, HintRules.CreateRequest(progress, GameArea.Cave, new string('a', 300)).question.Length);
        string cut = HintRules.CreateRequest(progress, GameArea.Cave, new string('a', 199) + "😀").question;
        Assert.Equal(new string('a', 199), cut);
    }
}
