namespace LostExplorer.Tests;

public class ProgressStateTests
{
    private readonly ProgressState progress = new();
    private readonly List<string> events = [];

    public ProgressStateTests()
    {
        progress.FlagChanged += (flag, isSet) => events.Add($"{flag} {isSet}");
        progress.AwakeningLevelChanged += level => events.Add($"level {level}");
    }

    [Fact]
    public void Level_follows_the_game_order()
    {
        var levels = new List<int> { progress.AwakeningLevel };
        foreach (GameFlag flag in Enum.GetValues<GameFlag>())
        {
            progress.Set(flag);
            levels.Add(progress.AwakeningLevel);
        }
        //            start journal bird life key light puzzle crest guardian gate
        Assert.Equal([0, 0, 1, 1, 1, 1, 2, 2, 2, 3], levels);
        Assert.Equal(["level 1", "level 2", "level 3"], events.Where(e => e.StartsWith("level")));
    }

    [Fact]
    public void Level_never_goes_down_when_flags_come_in_another_order()
    {
        progress.Set(GameFlag.PuzzleSolved);
        progress.Set(GameFlag.BirdFreed);
        Assert.Equal(2, progress.AwakeningLevel);
        progress.Set(GameFlag.GateOpened);
        Assert.Equal(["level 2", "level 3"], events.Where(e => e.StartsWith("level")));
    }

    [Fact]
    public void Level_events_never_go_down_when_a_listener_sets_a_flag()
    {
        progress.FlagChanged += (flag, _) =>
        {
            if (flag == GameFlag.BirdFreed) progress.Set(GameFlag.PuzzleSolved);
        };
        progress.Set(GameFlag.BirdFreed);
        Assert.Equal(["level 2"], events.Where(e => e.StartsWith("level")));
    }

    [Fact]
    public void Setting_the_same_flag_twice_sends_one_event()
    {
        progress.Set(GameFlag.JournalRead);
        progress.Set(GameFlag.JournalRead);
        Assert.Equal(["JournalRead True"], events);
    }

    [Fact]
    public void Reset_clears_everything_and_tells_the_listeners()
    {
        progress.Set(GameFlag.BirdFreed);
        events.Clear();
        progress.Reset();
        Assert.False(progress.Has(GameFlag.BirdFreed));
        Assert.Equal(0, progress.AwakeningLevel);
        Assert.Equal(["BirdFreed False", "level 0"], events);

        progress.Set(GameFlag.BirdFreed);
        Assert.Equal(1, progress.AwakeningLevel);
    }

    [Fact]
    public void Shrine_opens_only_with_the_royal_key()
    {
        foreach (GameFlag flag in Enum.GetValues<GameFlag>())
            if (flag != GameFlag.HasRoyalKey) progress.Set(flag);
        Assert.False(progress.CanOpenShrine);

        progress.Reset();
        progress.Set(GameFlag.HasRoyalKey);
        Assert.True(progress.CanOpenShrine);
    }

    [Fact]
    public void Gate_opens_only_with_all_four_things()
    {
        GameFlag[] needed = [GameFlag.HasCrest, GameFlag.HasLife, GameFlag.HasLight, GameFlag.GuardianBeaten];
        foreach (GameFlag missing in needed)
        {
            progress.Reset();
            foreach (GameFlag flag in Enum.GetValues<GameFlag>())
                if (flag != missing) progress.Set(flag);
            Assert.False(progress.CanOpenGate, $"The gate opened without {missing}");
        }

        progress.Reset();
        foreach (GameFlag flag in needed) progress.Set(flag);
        Assert.True(progress.CanOpenGate);
    }
}
