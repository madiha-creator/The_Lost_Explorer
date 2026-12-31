namespace LostExplorer.Tests;

public class DialogueTests
{
    private readonly DialogueQueue queue = new();
    private readonly List<string> events = [];

    public DialogueTests()
    {
        queue.Started += id => events.Add("start " + id);
        queue.Ended += id => events.Add("end " + id);
    }

    private static DialogueStore SavedLines() => DialogueStore.FromJson(
        ProjectFiles.Read("Assets/Screens/Dialogue/Resources/dialogue_lines.json"), Json.Read<DialogueFile>);

    [Fact]
    public void Shows_every_line_then_closes_and_sends_start_and_end_once()
    {
        Assert.False(queue.IsOpen);
        Assert.True(queue.Show("a", "Bird", ["one", "two"]));
        Assert.True(queue.IsOpen);
        Assert.Equal(("Bird", "one"), (queue.Speaker, queue.Line));
        queue.Next();
        Assert.Equal("two", queue.Line);
        Assert.Equal(["start a"], events);
        queue.Next();
        Assert.False(queue.IsOpen);
        Assert.Equal(("", ""), (queue.Speaker, queue.Line));
        queue.Next();
        Assert.Equal(["start a", "end a"], events);
    }

    [Fact]
    public void Show_while_open_waits_for_its_turn()
    {
        queue.Show("a", "A", ["a1", "a2"]);
        queue.Show("b", "B", ["b1"]);
        queue.Show("c", "C", ["c1"]);
        Assert.Equal("a1", queue.Line);

        var lines = new List<string>();
        while (queue.IsOpen)
        {
            lines.Add(queue.Speaker + ":" + queue.Line);
            queue.Next();
        }
        Assert.Equal(["A:a1", "A:a2", "B:b1", "C:c1"], lines);
        Assert.Equal(["start a", "end a", "start b", "end b", "start c", "end c"], events);
    }

    [Fact]
    public void Show_from_an_end_listener_goes_behind_the_waiting_ones()
    {
        queue.Ended += id =>
        {
            if (id == "a") queue.Show("late", "", ["late"]);
        };
        queue.Show("a", "", ["a1"]);
        queue.Show("b", "", ["b1"]);
        queue.Next();
        Assert.Equal("b1", queue.Line);
        queue.Next();
        Assert.Equal("late", queue.Line);
        queue.Next();
        Assert.False(queue.IsOpen);
    }

    [Fact]
    public void An_error_in_a_listener_does_not_leave_the_box_open()
    {
        int changes = 0;
        queue.Show("a", "", ["a1"]);
        queue.Changed += () => changes++;
        queue.Ended += _ => throw new InvalidOperationException();
        Assert.Throws<InvalidOperationException>(queue.Next);
        Assert.False(queue.IsOpen);
        Assert.Equal(1, changes);
        Assert.True(queue.Show("b", "", ["b1"]));
        Assert.Equal("b1", queue.Line);
    }

    [Fact]
    public void Changed_is_sent_for_every_line_and_for_the_close()
    {
        var seen = new List<string>();
        queue.Changed += () => seen.Add(queue.IsOpen ? queue.Line : "closed");
        queue.Show("a", "", ["a1", "a2"]);
        queue.Show("b", "", ["b1"]);
        queue.Next();
        queue.Next();
        queue.Next();
        Assert.Equal(["a1", "a2", "b1", "closed"], seen);
    }

    [Fact]
    public void Nothing_opens_without_text()
    {
        Assert.False(queue.Show("a", "Bird", null));
        Assert.False(queue.Show("a", "Bird", []));
        Assert.False(queue.Show("a", "Bird", ["", "  ", null]));
        Assert.False(queue.IsOpen);
        Assert.Empty(events);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Empty_speaker_becomes_an_empty_name(string speaker)
    {
        queue.Show(null, speaker, ["one"]);
        Assert.Equal("", queue.Speaker);
        Assert.Equal(["start "], events);
    }

    [Fact]
    public void Changing_the_array_later_does_not_change_the_dialogue()
    {
        string[] lines = ["one"];
        queue.Show("a", "", lines);
        lines[0] = "changed";
        Assert.Equal("one", queue.Line);
    }

    [Fact]
    public void Clear_drops_everything_without_an_end_event()
    {
        queue.Show("a", "", ["a1"]);
        queue.Show("b", "", ["b1"]);
        queue.Clear();
        Assert.False(queue.IsOpen);
        Assert.Equal(["start a"], events);
        queue.Show("c", "", ["c1"]);
        Assert.Equal("c1", queue.Line);
    }

    [Fact]
    public void Saved_file_has_three_complete_conversations()
    {
        DialogueStore store = SavedLines();
        Assert.Equal(["bird_freed", "game_over", "ending"], store.Ids);
        foreach ((string id, string speaker, int count) in new[]
                 { ("bird_freed", "Spirit Bird", 5), ("game_over", "", 2), ("ending", "Spirit Bird", 3) })
        {
            Assert.True(store.TryGet(id, out DialogueConversation conversation, out string error));
            Assert.Null(error);
            Assert.Equal(speaker, conversation.speaker);
            Assert.Equal(count, conversation.lines.Length);
            Assert.All(conversation.lines, line => Assert.False(string.IsNullOrWhiteSpace(line)));
        }
    }

    [Theory]
    [InlineData("bird")]
    [InlineData("")]
    [InlineData(null)]
    public void Unknown_id_gives_a_clear_error(string id)
    {
        Assert.False(SavedLines().TryGet(id, out DialogueConversation conversation, out string error));
        Assert.Null(conversation);
        Assert.Contains("\"" + id + "\"", error);
        Assert.Contains("bird_freed, game_over, ending", error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"conversations\":[null,{\"id\":\"\"}]}")]
    public void Broken_file_gives_an_error_that_names_the_file(string json)
    {
        DialogueStore store = DialogueStore.FromJson(json, Json.Read<DialogueFile>);
        Assert.Empty(store.Ids);
        Assert.False(store.TryGet("ending", out _, out string error));
        Assert.Contains("dialogue_lines.json", error);
    }

    [Fact]
    public void Only_freeing_the_bird_shows_a_conversation_and_it_exists()
    {
        var progress = new ProgressState();
        var shown = new List<string>();
        progress.FlagChanged += (flag, isSet) =>
        {
            string id = DialogueTriggers.ForFlag(flag, isSet);
            if (id != null) shown.Add(id);
        };
        foreach (GameFlag flag in Enum.GetValues<GameFlag>()) progress.Set(flag);
        progress.Set(GameFlag.BirdFreed);
        progress.Reset();
        Assert.Equal(["bird_freed"], shown);
        Assert.True(SavedLines().TryGet(shown[0], out _, out _));
    }
}
