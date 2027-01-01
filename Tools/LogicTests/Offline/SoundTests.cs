using System.Text.RegularExpressions;

namespace LostExplorer.Tests;

/// <summary>Which sound plays when, how loud it is, and if every sound file is there.</summary>
public class SoundTests
{
    private const string Folder = "Assets/Audio/Resources/Sounds/";
    private const float PlayerWalk = 4f, PlayerRun = 7f, GuardianPatrol = 1.5f, GuardianChase = 3f, GuardianRush = 6f;

    // How loud the loudest 0.05 seconds of each file are (RMS, from 0 to 1). Measured in the files.
    private static readonly Dictionary<GameSound, float> Loudness = new()
    {
        [GameSound.Footstep] = 0.008f, [GameSound.Kick] = 0.247f, [GameSound.Dodge] = 0.221f,
        [GameSound.PlayerHit] = 0.130f, [GameSound.BirdFree] = 0.026f, [GameSound.BridgeGrow] = 0.083f,
        [GameSound.StoneTouch] = 0.033f, [GameSound.PuzzleSolved] = 0.133f, [GameSound.GuardianStep] = 0.495f,
        [GameSound.GuardianAttack] = 0.200f, [GameSound.GuardianFall] = 0.196f, [GameSound.GateOpen] = 0.087f,
        [GameSound.JungleLoop] = 0.007f
    };

    private static StepRules PlayerSteps() => new(1.9f, 0.2f);
    private static StepRules GuardianSteps() => new(1.3f, 0.35f);

    private static int Count(StepRules steps, float speed, float seconds, bool quiet = false, int fps = 60)
    {
        int count = 0;
        for (int i = 0; i < seconds * fps; i++)
            if (steps.Tick(speed / fps, 1f / fps, quiet)) count++;
        return count;
    }

    [Fact]
    public void Every_sound_has_its_file_and_no_file_is_extra()
    {
        string[] names = Enum.GetValues<GameSound>().Select(SoundRules.FileName).ToArray();
        Assert.Equal(13, names.Distinct().Count());
        Assert.Equal(names.Order(), ProjectFiles.Names(Folder, "*.mp3").Select(Path.GetFileNameWithoutExtension).Order());
        Assert.StartsWith("Assets/Audio/Resources/" + SoundRules.Folder, Folder);
    }

    [Fact]
    public void Every_new_file_has_a_meta_file_with_its_own_guid()
    {
        var metas = ProjectFiles.Names(Folder, "*.mp3").Select(name => Folder + name)
            .Concat(ProjectFiles.Names("Assets/Scripts/Audio/", "*.cs").Select(name => "Assets/Scripts/Audio/" + name))
            .Concat(["Assets/Audio", "Assets/Audio/Resources", "Assets/Audio/Resources/Sounds", "Assets/Scripts/Audio"]);
        string[] guids = metas.Select(path => Regex.Match(ProjectFiles.Read(path + ".meta"), "guid: ([0-9a-f]{32})\\b").Groups[1].Value).ToArray();
        Assert.Equal(20, guids.Length);
        Assert.DoesNotContain("", guids);
        Assert.Equal(guids.Length, guids.Distinct().Count());
    }

    [Fact]
    public void Only_three_flags_have_a_sound_and_a_reset_is_silent()
    {
        var found = Enum.GetValues<GameFlag>().Where(flag => SoundRules.ForFlag(flag, true) != null)
            .ToDictionary(flag => flag, flag => SoundRules.ForFlag(flag, true).Value);
        Assert.Equal(new Dictionary<GameFlag, GameSound>
        {
            [GameFlag.BirdFreed] = GameSound.BirdFree,
            [GameFlag.PuzzleSolved] = GameSound.PuzzleSolved,
            [GameFlag.GateOpened] = GameSound.GateOpen
        }, found);
        foreach (GameFlag flag in Enum.GetValues<GameFlag>()) Assert.Null(SoundRules.ForFlag(flag, false));
    }

    [Fact]
    public void Each_touch_of_a_stone_is_one_sound_and_a_reset_is_silent()
    {
        int sounds = 0;
        var puzzle = new SymbolPuzzle(SymbolStones.Order);
        puzzle.Progressed += correct => { if (SoundRules.IsStoneTouch(correct)) sounds++; };
        puzzle.Failed += () => sounds++;

        puzzle.Press("moon");
        puzzle.Press("sun"); // Wrong.
        Assert.Equal(2, sounds);
        foreach (string symbol in SymbolStones.Order) puzzle.Press(symbol);
        Assert.Equal(6, sounds);
        puzzle.Press("moon"); // Already solved.
        puzzle.Reset();
        Assert.Equal(6, sounds);
    }

    [Fact]
    public void Steps_kicks_and_the_guardian_are_silent_while_a_screen_is_open()
    {
        GameSound[] stopped = Enum.GetValues<GameSound>().Where(sound => !SoundRules.CanStart(sound, true)).ToArray();
        Assert.Equal([GameSound.Footstep, GameSound.Kick, GameSound.Dodge,
            GameSound.GuardianStep, GameSound.GuardianAttack, GameSound.GuardianFall], stopped);
        foreach (GameSound sound in Enum.GetValues<GameSound>())
        {
            Assert.True(SoundRules.CanStart(sound, false));
            Assert.Equal(stopped.Contains(sound), SoundRules.StopsForScreens(sound));
        }
    }

    [Fact]
    public void Only_the_jungle_uses_the_music_slider() =>
        Assert.Equal([GameSound.JungleLoop], Enum.GetValues<GameSound>().Where(SoundRules.IsMusic));

    [Theory]
    [InlineData(GameSound.Kick, 0f, 1f, 0f)]
    [InlineData(GameSound.Kick, 1f, 1f, 0.4f)]
    [InlineData(GameSound.Kick, 0.5f, 1f, 0.2f)]
    [InlineData(GameSound.Kick, 7f, 1f, 0.4f)]
    [InlineData(GameSound.Kick, -1f, 1f, 0f)]
    [InlineData(GameSound.GuardianStep, 1f, 0.5f, 0.25f)]
    public void The_volume_follows_the_slider(GameSound sound, float slider, float nearness, float expected) =>
        Assert.Equal(expected, SoundRules.Volume(sound, slider, nearness), 4);

    [Fact]
    public void The_guardian_is_loud_and_the_footsteps_and_the_jungle_are_quiet()
    {
        float Heard(GameSound sound) => Loudness[sound] * SoundRules.Volume(sound, 1f);
        GameSound[] quiet = [GameSound.Footstep, GameSound.JungleLoop];
        GameSound[] loud = [GameSound.GuardianStep, GameSound.GuardianAttack, GameSound.GuardianFall];
        GameSound[] others = Enum.GetValues<GameSound>().Except(quiet).Except(loud).ToArray();

        Assert.True(quiet.Max(Heard) < others.Min(Heard));
        Assert.True(others.Max(Heard) < loud.Min(Heard));
        foreach (GameSound sound in Enum.GetValues<GameSound>()) Assert.InRange(SoundRules.Level(sound), 0.01f, 1f);
    }

    [Fact]
    public void The_guardian_steps_are_louder_when_it_is_near()
    {
        Assert.Equal((1f, 1f, 0f, 0f), (SoundRules.Nearness(0f), SoundRules.Nearness(3f),
            SoundRules.Nearness(18f), SoundRules.Nearness(40f)));
        for (float metres = 3f; metres < 18f; metres++)
            Assert.True(SoundRules.Nearness(metres) > SoundRules.Nearness(metres + 1f));
    }

    [Theory]
    [InlineData(20)]
    [InlineData(60)]
    [InlineData(144)]
    public void The_player_steps_faster_while_running(int fps)
    {
        Assert.InRange(Count(PlayerSteps(), PlayerWalk, 10f, fps: fps), 19, 22);
        Assert.InRange(Count(PlayerSteps(), PlayerRun, 10f, fps: fps), 32, 38);
    }

    [Fact]
    public void The_guardian_steps_faster_while_it_hunts_but_never_too_fast()
    {
        int patrol = Count(GuardianSteps(), GuardianPatrol, 10f);
        int chase = Count(GuardianSteps(), GuardianChase, 10f);
        int rush = Count(GuardianSteps(), GuardianRush, 10f);
        Assert.InRange(patrol, 11, 13);
        Assert.InRange(chase, 21, 24);
        Assert.InRange(rush, chase + 1, 29);
    }

    [Fact]
    public void The_first_step_comes_soon()
    {
        Assert.Equal(1, Count(PlayerSteps(), PlayerWalk, 0.3f));
        Assert.Equal(0, Count(PlayerSteps(), PlayerWalk, 0.1f));
    }

    [Fact]
    public void Standing_an_open_screen_and_stopped_time_make_no_steps()
    {
        StepRules steps = PlayerSteps();
        Assert.Equal(0, Count(steps, 0f, 10f));
        Assert.Equal(0, Count(steps, PlayerWalk, 10f, quiet: true));
        for (int i = 0; i < 100; i++) Assert.False(steps.Tick(1f, 0f, false));
    }

    [Fact]
    public void Try_Again_moves_the_player_without_a_step()
    {
        StepRules steps = PlayerSteps();
        Assert.False(steps.Tick(12f, 1f / 60f, false));
        Assert.Equal(0, Count(steps, 0f, 1f));
    }

    [Fact]
    public void Health_sends_Hurt_only_after_a_real_loss_and_before_Game_Over()
    {
        string code = ProjectFiles.Read("Assets/Scripts/Player/PlayerHealth.cs");
        int check = code.IndexOf("if (!logic.TakeDamage(", StringComparison.Ordinal);
        int hurt = code.IndexOf("Hurt?.Invoke()", StringComparison.Ordinal);
        int gameOver = code.IndexOf("gameOver.Show()", StringComparison.Ordinal);
        Assert.True(0 < check && check < hurt && hurt < gameOver);
        Assert.Single(Regex.Matches(code, @"Hurt\?\.Invoke"));
    }

    [Fact]
    public void The_loading_screen_reads_the_saved_music_volume()
    {
        string code = ProjectFiles.Read("Assets/Screens/Loading/Scripts/LoadingController.cs");
        Assert.Contains("PlayerPrefs.GetFloat(VolumeKeys.Music, VolumeKeys.MusicDefault)", code);
        Assert.DoesNotContain("\"MusicVolume\"", code);
    }
}
