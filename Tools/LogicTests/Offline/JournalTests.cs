namespace LostExplorer.Tests;

public class JournalTests
{
    private readonly ProgressState progress = new();
    private readonly JournalBook book = SavedBook();
    private readonly JournalReader reader;

    public JournalTests()
    {
        reader = new JournalReader(book);
        reader.Use(progress);
        progress.FlagChanged += (_, _) => reader.Refresh();
    }

    private static string SavedJson() => ProjectFiles.Read("Assets/Screens/Journal/Resources/journal_entries.json");
    private static JournalBook SavedBook() => JournalBook.FromJson(SavedJson(), Json.Read<JournalFile>);

    // For example "mountain:1 jungle:2", with the number of parts that can be read.
    private string Visible()
    {
        JournalFile file = Json.Read<JournalFile>(SavedJson());
        return string.Join(" ", book.PagesFor(progress).Select(page =>
            page.Id + ":" + file.pages.Single(p => p.id == page.Id).parts.Count(part => page.Text.Contains(part.text))));
    }

    [Fact]
    public void Every_flag_unlocks_the_right_parts_in_game_order()
    {
        var steps = new List<string> { "start = " + Visible() };
        foreach (GameFlag flag in Enum.GetValues<GameFlag>())
        {
            progress.Set(flag);
            steps.Add(flag + " = " + Visible());
        }
        Assert.Equal([
            "start = mountain:1",
            "JournalRead = mountain:1 jungle:1",
            "BirdFreed = mountain:1 jungle:2",
            "HasLife = mountain:1 jungle:2",
            "HasRoyalKey = mountain:1 jungle:3 shrine:1",
            "HasLight = mountain:1 jungle:3 shrine:1",
            "PuzzleSolved = mountain:1 jungle:3 shrine:1",
            "HasCrest = mountain:1 jungle:3 shrine:1 cave:1",
            "GuardianBeaten = mountain:1 jungle:3 shrine:1 cave:1 gate:1",
            "GateOpened = mountain:1 jungle:3 shrine:1 cave:1 gate:2"
        ], steps);
    }

    [Theory]
    [InlineData(GameFlag.JournalRead, "mountain:1 jungle:1")]
    [InlineData(GameFlag.BirdFreed, "mountain:1 jungle:1")]
    [InlineData(GameFlag.HasLife, "mountain:1")]
    [InlineData(GameFlag.HasRoyalKey, "mountain:1 jungle:1 shrine:1")]
    [InlineData(GameFlag.HasLight, "mountain:1")]
    [InlineData(GameFlag.PuzzleSolved, "mountain:1")]
    [InlineData(GameFlag.HasCrest, "mountain:1 cave:1")]
    [InlineData(GameFlag.GuardianBeaten, "mountain:1 gate:1")]
    [InlineData(GameFlag.GateOpened, "mountain:1 gate:1")]
    public void One_flag_alone_unlocks_only_its_own_parts(GameFlag flag, string expected)
    {
        progress.Set(flag);
        Assert.Equal(expected, Visible());
    }

    [Fact]
    public void Parts_keep_their_order_with_an_empty_line_between_them()
    {
        foreach (GameFlag flag in Enum.GetValues<GameFlag>()) progress.Set(flag);
        JournalFile file = Json.Read<JournalFile>(SavedJson());
        Assert.Equal(
            file.pages.Select(page => (page.title, string.Join("\n\n", page.parts.Select(part => part.text)))),
            book.PagesFor(progress).Select(page => (page.Title, page.Text)));
    }

    [Fact]
    public void Saved_file_has_no_problems()
    {
        Assert.Empty(book.Problems);
        Assert.Equal("The stones are shining. The King's Crest is mine.", book.PuzzleSolvedMessage);
    }

    [Theory]
    [InlineData("NoSuchFlag")]
    [InlineData("birdfreed")]
    [InlineData("1")]
    public void An_unknown_unlock_stays_hidden_and_is_reported(string unlock)
    {
        var wrong = new JournalBook(new JournalFile
        {
            pages = [new JournalPage { id = "p", title = "P", parts = [new JournalPart { unlock = unlock, text = "secret" }] }]
        });
        foreach (GameFlag flag in Enum.GetValues<GameFlag>()) progress.Set(flag);
        Assert.Empty(wrong.PagesFor(progress));
        Assert.Contains("\"" + unlock + "\"", Assert.Single(wrong.Problems));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"pages\":[null,{\"id\":\"x\"}]}")]
    public void A_broken_file_is_reported_and_the_journal_still_opens(string json)
    {
        JournalBook broken = JournalBook.FromJson(json, Json.Read<JournalFile>);
        Assert.Contains("journal_entries.json", Assert.Single(broken.Problems));
        Assert.Equal("", broken.PuzzleSolvedMessage);

        var empty = new JournalReader(broken);
        empty.Open();
        empty.Next();
        empty.Back();
        Assert.True(empty.IsOpen);
        Assert.Equal(("", "", 0, 0), (empty.Title, empty.Text, empty.PageNumber, empty.PageCount));
        Assert.False(empty.CanGoNext || empty.CanGoBack);
    }

    [Fact]
    public void Opening_sets_JournalRead_only_the_first_time()
    {
        int events = 0;
        progress.FlagChanged += (_, _) => events++;
        Assert.False(progress.Has(GameFlag.JournalRead));
        reader.Open();
        Assert.True(progress.Has(GameFlag.JournalRead));
        Assert.Equal(("mountain", 1, 2), (reader.PageId, reader.PageNumber, reader.PageCount));
        reader.Close();
        reader.Open();
        Assert.Equal(1, events);
    }

    [Fact]
    public void Works_without_progress()
    {
        reader.Use(null);
        reader.Open();
        Assert.True(reader.IsOpen);
        Assert.Equal(2, reader.PageCount);
        Assert.False(progress.Has(GameFlag.JournalRead));
    }

    [Fact]
    public void J_opens_and_J_or_Esc_closes()
    {
        reader.KeysPressed(false, true, false);
        Assert.False(reader.IsOpen);
        reader.KeysPressed(true, false, false);
        Assert.True(reader.IsOpen);
        reader.KeysPressed(true, false, false);
        Assert.False(reader.IsOpen);
        reader.KeysPressed(true, false, false);
        reader.KeysPressed(false, true, false);
        Assert.False(reader.IsOpen);
    }

    [Fact]
    public void Keys_do_nothing_when_another_screen_is_in_front()
    {
        reader.KeysPressed(true, false, true);
        Assert.False(reader.IsOpen);
        reader.Open();
        reader.KeysPressed(true, true, true);
        Assert.True(reader.IsOpen);
    }

    // The order of the scripts in a frame is not known, so both orders must work.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_Esc_that_closes_the_journal_does_not_open_pause(bool journalRunsFirst)
    {
        var uiLock = new UiLockLogic<object>(() => [], _ => true, (_, _) => { });
        var pause = new PauseLogic();
        reader.Changed += () =>
        {
            if (reader.IsOpen) uiLock.Open(reader);
            else uiLock.Close(reader);
        };
        reader.KeysPressed(true, false, uiLock.IsBusy);
        uiLock.Apply();

        void Journal() => reader.KeysPressed(false, true, !uiLock.IsTop(reader));
        void Pause() => pause.EscPressed(uiLock.IsBusy);
        if (journalRunsFirst) { Journal(); Pause(); }
        else { Pause(); Journal(); }
        Assert.False(reader.IsOpen || pause.IsOpen);

        uiLock.Apply();
        Pause();
        Assert.True(pause.IsOpen);
    }

    [Fact]
    public void Next_and_Back_stop_at_the_ends_and_the_last_page_is_remembered()
    {
        reader.Open();
        Assert.True(reader.CanGoNext && !reader.CanGoBack);
        reader.Back();
        Assert.Equal("mountain", reader.PageId);
        reader.Next();
        reader.Next();
        Assert.Equal("jungle", reader.PageId);
        Assert.True(reader.CanGoBack && !reader.CanGoNext);

        reader.Close();
        progress.Set(GameFlag.HasRoyalKey);
        reader.Open();
        Assert.Equal(("jungle", 2, 3), (reader.PageId, reader.PageNumber, reader.PageCount));
    }

    [Fact]
    public void A_flag_that_changes_while_open_updates_the_page()
    {
        reader.Open();
        reader.Next();
        string before = reader.Text;
        progress.Set(GameFlag.BirdFreed);
        Assert.Equal("jungle", reader.PageId);
        Assert.StartsWith(before, reader.Text);
        Assert.True(reader.Text.Length > before.Length);

        progress.Reset();
        Assert.Equal(("mountain", 1, 1), (reader.PageId, reader.PageNumber, reader.PageCount));
    }

    [Fact]
    public void Puzzle_message_is_shown_for_five_seconds()
    {
        var message = new PuzzleMessage();
        foreach (GameFlag flag in Enum.GetValues<GameFlag>())
            if (flag != GameFlag.PuzzleSolved) message.FlagChanged(flag, true);
        Assert.False(message.IsVisible);

        message.FlagChanged(GameFlag.PuzzleSolved, true);
        message.Tick(4.9f, false);
        Assert.True(message.IsVisible);
        message.Tick(0.2f, false);
        Assert.False(message.IsVisible);
    }

    [Fact]
    public void Puzzle_message_waits_for_other_screens_and_reset_hides_it()
    {
        var message = new PuzzleMessage();
        message.FlagChanged(GameFlag.PuzzleSolved, true);
        message.Tick(60f, true);
        Assert.True(message.IsVisible);
        message.FlagChanged(GameFlag.PuzzleSolved, false);
        Assert.False(message.IsVisible);
    }
}
