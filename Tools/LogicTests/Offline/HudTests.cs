namespace LostExplorer.Tests;

public class HudTests
{
    private readonly ProgressState progress = new();
    private readonly HudProgress shown = new();
    private readonly HealthLogic health = new();
    private readonly HintPanelLogic hint = new();

    private static readonly GameFlag[] SlotFlags =
        [GameFlag.HasRoyalKey, GameFlag.HasCrest, GameFlag.HasLife, GameFlag.HasLight];

    [Fact]
    public void Objective_follows_the_game_order()
    {
        var texts = new List<string> { Objectives.For(progress) };
        foreach (GameFlag flag in Enum.GetValues<GameFlag>())
        {
            progress.Set(flag);
            texts.Add(Objectives.For(progress));
        }
        Assert.Equal([
            "Read the journal", "Free the spirit bird", "Take the power of Life", "Take the Royal Key",
            "Open the Shrine and find Light", "Solve the symbol puzzle", "Take the King's Crest",
            "Defeat the Echo Guardian", "Open the Ancient Gate", "The island is awake"
        ], texts);
    }

    [Fact]
    public void Objective_does_not_send_the_player_back_to_a_step_that_no_longer_helps()
    {
        foreach (GameFlag flag in new[] { GameFlag.BirdFreed, GameFlag.HasLife, GameFlag.HasLight, GameFlag.HasCrest })
            progress.Set(flag);
        Assert.Equal("Defeat the Echo Guardian", Objectives.For(progress));
    }

    [Fact]
    public void Objective_says_open_the_gate_only_when_the_gate_can_open()
    {
        GameFlag[] flags = Enum.GetValues<GameFlag>();
        for (int mask = 0; mask < 1 << flags.Length; mask++)
        {
            progress.Reset();
            for (int i = 0; i < flags.Length; i++)
                if ((mask & 1 << i) != 0) progress.Set(flags[i]);
            if (Objectives.For(progress) == "Open the Ancient Gate") Assert.True(progress.CanOpenGate);
        }
    }

    [Fact]
    public void Slots_light_up_one_by_one()
    {
        int changes = 0;
        shown.Changed += () => changes++;
        shown.Watch(progress);
        Assert.Equal(1, changes);
        Assert.All(SlotFlags, flag => Assert.False(shown.IsLit(flag)));

        progress.Set(GameFlag.HasRoyalKey);
        Assert.Equal(2, changes);
        Assert.Equal([GameFlag.HasRoyalKey], SlotFlags.Where(shown.IsLit));
    }

    [Fact]
    public void A_late_start_shows_what_the_player_already_has()
    {
        foreach (GameFlag flag in SlotFlags) progress.Set(flag);
        progress.Set(GameFlag.BirdFreed);
        shown.Watch(progress);
        Assert.All(SlotFlags, flag => Assert.True(shown.IsLit(flag)));
        Assert.Equal("Defeat the Echo Guardian", shown.Objective);
    }

    [Fact]
    public void A_reset_makes_everything_dim_again()
    {
        shown.Watch(progress);
        foreach (GameFlag flag in Enum.GetValues<GameFlag>()) progress.Set(flag);

        // What the HUD shows when the last event of the reset arrives.
        (string objective, int lit) seen = default;
        shown.Changed += () => seen = (shown.Objective, SlotFlags.Count(shown.IsLit));
        progress.Reset();
        Assert.Equal(("Read the journal", 0), seen);
    }

    [Fact]
    public void Without_progress_it_shows_the_start_and_stop_removes_the_listener()
    {
        shown.Watch(null);
        Assert.Equal("Read the journal", shown.Objective);

        shown.Watch(progress);
        int changes = 0;
        shown.Changed += () => changes++;
        shown.Stop();
        progress.Set(GameFlag.JournalRead);
        Assert.Equal(0, changes);
    }

    [Theory]
    [InlineData(5, 5, 1f, "5 / 5")]
    [InlineData(2, 5, 0.4f, "2 / 5")]
    [InlineData(0, 5, 0f, "0 / 5")]
    [InlineData(-3, 5, 0f, "0 / 5")]
    [InlineData(9, 5, 1f, "5 / 5")]
    public void Health_stays_between_zero_and_max(int current, int max, float fraction, string text)
    {
        Assert.True(health.Set(current, max));
        Assert.Equal(fraction, health.Fraction, 4);
        Assert.Equal(text, health.Text);
    }

    [Fact]
    public void Health_is_full_at_the_start_and_ignores_a_wrong_max()
    {
        Assert.Equal((1f, ""), (health.Fraction, health.Text));
        health.Set(2, 4);
        Assert.False(health.Set(1, 0));
        Assert.False(health.Set(1, -1));
        Assert.Equal((0.5f, "2 / 4"), (health.Fraction, health.Text));
    }

    [Fact]
    public void Hint_is_shown_for_eight_seconds()
    {
        Assert.False(hint.IsVisible);
        hint.ShowHint("Look up.");
        hint.Tick(7.9f);
        Assert.Equal("Look up.", hint.Text);
        hint.Tick(0.2f);
        Assert.False(hint.IsVisible);
    }

    [Fact]
    public void Loading_text_stays_until_the_hint_comes()
    {
        hint.SetLoading(true);
        hint.Tick(60f);
        Assert.Equal("Listening to the island...", hint.Text);
        hint.SetLoading(false);
        Assert.False(hint.IsVisible);
        hint.ShowHint("Look up.");
        hint.Tick(7.9f);
        Assert.Equal("Look up.", hint.Text);
    }

    [Fact]
    public void A_new_hint_replaces_the_old_one_and_gets_the_full_time()
    {
        hint.ShowHint("one");
        hint.Tick(7f);
        hint.ShowHint("two");
        hint.Tick(7f);
        Assert.Equal("two", hint.Text);
        hint.Clear();
        Assert.False(hint.IsVisible);
        hint.ShowHint(null);
        Assert.False(hint.IsVisible);
    }

    private sealed class Server : IHintSender
    {
        public Action<HintResult> Done;
        public void Send(HintRequest request, Action<HintResult> done) => Done = done;
    }

    [Fact]
    public void Works_with_the_real_guide_logic()
    {
        var server = new Server();
        var guide = new GuideLogic(progress, () => GameArea.Jungle, ProjectFiles.SavedHints(), server,
            Json.Read<HintReply>, () => 100);
        guide.HintLoading += hint.SetLoading;
        guide.HintReady += hint.ShowHint;

        guide.RequestHint("");
        Assert.Equal(ProjectFiles.SavedHints().Get(GameArea.Jungle, 0), hint.Text);

        progress.Set(GameFlag.BirdFreed);
        guide.RequestHint("");
        Assert.Equal(HintPanelLogic.LoadingText, hint.Text);
        guide.RequestHint("");
        server.Done(new HintResult(200, "{\"hint\":\"Look up.\"}"));
        Assert.Equal("Look up.", hint.Text);
    }

    [Fact]
    public void Test_scene_builder_uses_the_real_field_names_of_the_guide()
    {
        string builder = ProjectFiles.Read("Assets/Screens/HUD/Scripts/Editor/HudSceneBuilder.cs");
        string guide = ProjectFiles.Read("Assets/Scripts/AI/GuideController.cs");
        foreach ((string type, string name) in new[] { ("ProgressManager", "progress"), ("AIService", "ai") })
        {
            Assert.Contains($"FindProperty(\"{name}\")", builder);
            Assert.Contains($"[SerializeField] private {type} {name};", guide);
        }
    }
}
