namespace LostExplorer.Tests;

public class WorldRulesTests
{
    private readonly ProgressState state = new();
    private readonly ShrinePuzzle puzzle;
    private readonly WorldRules rules;

    public WorldRulesTests()
    {
        puzzle = new ShrinePuzzle(state, SymbolStones.Order, giveCrest: true);
        rules = new WorldRules(state, symbol => puzzle.Press(symbol));
    }

    private string Text(WorldTarget target, string symbol = "") => rules.PromptFor(target, symbol).Text;

    private void GrowBridge()
    {
        Assert.True(rules.Interact(WorldTarget.VineBridge));
        rules.Tick(WorldRules.BridgeSeconds);
    }

    private void PlayToTheShrine()
    {
        Assert.True(rules.Interact(WorldTarget.SpiritCage));
        GrowBridge();
        Assert.True(rules.Interact(WorldTarget.Shrine));
    }

    private void TouchStones(params string[] symbols)
    {
        foreach (string symbol in symbols) Assert.True(rules.Interact(WorldTarget.SymbolStone, symbol));
    }

    [Fact]
    public void The_full_order_opens_the_gate()
    {
        Assert.Equal("Press E to free the spirit bird", Text(WorldTarget.SpiritCage));
        Assert.True(rules.Interact(WorldTarget.SpiritCage));
        Assert.True(state.Has(GameFlag.BirdFreed));
        Assert.True(state.Has(GameFlag.HasLife));
        Assert.True(state.Has(GameFlag.HasRoyalKey));

        Assert.Equal("Press E to grow the vine bridge", Text(WorldTarget.VineBridge));
        GrowBridge();
        Assert.True(rules.IsBridgeReady);

        Assert.Equal("Press E to open the Shrine", Text(WorldTarget.Shrine));
        Assert.True(rules.Interact(WorldTarget.Shrine));
        Assert.True(state.Has(GameFlag.HasLight));

        Assert.Equal("Press E to touch the moon stone", Text(WorldTarget.SymbolStone, "moon"));
        TouchStones("moon", "mountain", "leaf");
        Assert.False(state.Has(GameFlag.PuzzleSolved));
        TouchStones("sun");
        Assert.True(state.Has(GameFlag.PuzzleSolved));
        Assert.True(state.Has(GameFlag.HasCrest));

        Assert.False(rules.Interact(WorldTarget.AncientGate));
        state.Set(GameFlag.GuardianBeaten);

        Assert.Equal("Press E to open the Ancient Gate", Text(WorldTarget.AncientGate));
        Assert.True(rules.Interact(WorldTarget.AncientGate));
        Assert.True(state.Has(GameFlag.GateOpened));
        Assert.Equal(3, state.AwakeningLevel);
    }

    [Fact]
    public void The_other_screens_react_to_the_flags()
    {
        var dialogues = new List<string>();
        var ending = new EndingTimer();
        state.FlagChanged += (flag, isSet) => dialogues.Add(DialogueTriggers.ForFlag(flag, isSet));
        state.FlagChanged += ending.FlagChanged;
        state.Set(GameFlag.JournalRead);

        Assert.Equal("Free the spirit bird", Objectives.For(state));
        rules.Interact(WorldTarget.SpiritCage);
        Assert.Equal([DialogueTriggers.BirdFreedId], dialogues.Where(id => id != null));
        Assert.Equal("Open the Shrine and find Light", Objectives.For(state));
        GrowBridge();
        rules.Interact(WorldTarget.Shrine);
        Assert.Equal("Solve the symbol puzzle", Objectives.For(state));
        TouchStones("moon", "mountain", "leaf", "sun");
        Assert.Equal("Defeat the Echo Guardian", Objectives.For(state));
        state.Set(GameFlag.GuardianBeaten);
        Assert.Equal("Open the Ancient Gate", Objectives.For(state));
        Assert.False(ending.Tick(10f, false));
        rules.Interact(WorldTarget.AncientGate);
        Assert.Equal(Objectives.AllDone, Objectives.For(state));
        Assert.True(ending.Tick(EndingTimer.DelaySeconds, false));
    }

    [Theory]
    [InlineData(WorldTarget.VineBridge, "the power of Life")]
    [InlineData(WorldTarget.Shrine, "the Royal Key, the vine bridge")]
    [InlineData(WorldTarget.SymbolStone, "the power of Light")]
    [InlineData(WorldTarget.AncientGate,
        "the King's Crest, the power of Life, the power of Light, a win against the Echo Guardian")]
    public void At_the_start_everything_after_the_cage_is_locked_and_says_why(WorldTarget target, string missing)
    {
        WorldPrompt prompt = rules.PromptFor(target, "moon");
        Assert.False(prompt.CanPress);
        Assert.EndsWith("Missing: " + missing + ".", prompt.Text);

        Assert.False(rules.Interact(target, "moon"));
        rules.Tick(10f);
        Assert.Equal(0f, rules.BridgeGrowth);
        Assert.All(Enum.GetValues<GameFlag>(), flag => Assert.False(state.Has(flag)));
    }

    [Fact]
    public void The_shrine_waits_for_the_whole_bridge()
    {
        rules.Interact(WorldTarget.SpiritCage);
        Assert.Equal("The Shrine is locked. Missing: the vine bridge.", Text(WorldTarget.Shrine));

        rules.Interact(WorldTarget.VineBridge);
        rules.Tick(1f);
        Assert.Equal(0.5f, rules.BridgeGrowth, 3);
        Assert.Equal("The vine bridge is growing...", Text(WorldTarget.VineBridge));
        Assert.False(rules.Interact(WorldTarget.VineBridge));
        Assert.False(rules.Interact(WorldTarget.Shrine));
        Assert.False(state.Has(GameFlag.HasLight));

        rules.Tick(1f);
        Assert.Equal(1f, rules.BridgeGrowth);
        Assert.True(rules.Interact(WorldTarget.Shrine));
    }

    [Fact]
    public void The_shrine_also_needs_the_key()
    {
        state.Set(GameFlag.HasLife);
        GrowBridge();
        Assert.Equal("The Shrine is locked. Missing: the Royal Key.", Text(WorldTarget.Shrine));
        Assert.False(rules.Interact(WorldTarget.Shrine));
    }

    [Fact]
    public void Stones_in_a_wrong_order_start_again()
    {
        PlayToTheShrine();
        int failed = 0;
        puzzle.Puzzle.Failed += () => failed++;

        TouchStones("sun", "moon", "leaf", "moon", "mountain", "sun");
        Assert.Equal(3, failed);
        Assert.False(state.Has(GameFlag.PuzzleSolved));
        Assert.False(state.Has(GameFlag.HasCrest));

        TouchStones("moon", "mountain", "leaf", "sun");
        Assert.True(state.Has(GameFlag.HasCrest));
    }

    [Fact]
    public void Things_that_are_done_have_no_text_and_do_nothing()
    {
        PlayToTheShrine();
        TouchStones("moon", "mountain", "leaf", "sun");
        state.Set(GameFlag.GuardianBeaten);
        rules.Interact(WorldTarget.AncientGate);

        foreach (WorldTarget target in Enum.GetValues<WorldTarget>())
        {
            Assert.True(rules.PromptFor(target, "moon").IsEmpty);
            Assert.False(rules.Interact(target, "moon"));
        }
    }

    [Fact]
    public void The_gate_opens_only_when_the_progress_allows_it_and_else_says_why()
    {
        GameFlag[] needed = [GameFlag.HasCrest, GameFlag.HasLife, GameFlag.HasLight, GameFlag.GuardianBeaten];
        for (int set = 0; set < 16; set++)
        {
            var some = new ProgressState();
            for (int i = 0; i < needed.Length; i++)
                if ((set & 1 << i) != 0) some.Set(needed[i]);

            WorldPrompt prompt = new WorldRules(some, _ => { }).PromptFor(WorldTarget.AncientGate);
            Assert.Equal(some.CanOpenGate, prompt.CanPress);
            Assert.Equal(!some.CanOpenGate, prompt.Text.Contains("Missing: the") || prompt.Text.Contains("Missing: a"));
        }
    }

    [Fact]
    public void After_a_reset_the_full_order_works_again()
    {
        PlayToTheShrine();
        TouchStones("moon");
        state.Reset();

        Assert.Equal(0f, rules.BridgeGrowth);
        rules.Tick(5f);
        Assert.Equal(0f, rules.BridgeGrowth);
        Assert.False(rules.Interact(WorldTarget.Shrine));
        The_full_order_opens_the_gate();
    }

    [Theory]
    [InlineData(0, "")]
    [InlineData(1, "Correct: 1 of 4")]
    [InlineData(3, "Correct: 3 of 4")]
    [InlineData(4, "")]
    public void A_correct_stone_shows_how_many_are_done(int correct, string text) =>
        Assert.Equal(text, SymbolStones.CorrectStone(correct));
}
