using System.Text.RegularExpressions;
using LostExplorer.EditorTools;

namespace LostExplorer.Tests;

/// <summary>What wakes up when, the waves, the light and the fog, and the files that the awakening needs.</summary>
public class AwakeningTests
{
    private const string Textures = "Assets/Screens/RealisticTest/Imported/Lost_Explorer_Realistic/Textures/";
    private const string Gallery = "Assets/Screens/RealisticTest/MaterialsGallery/";
    private const string Island = "Assets/Screens/Island/Scenes/Island.unity";
    private const string World = "Assets/Scripts/World/";

    private static readonly (float X, float Z) Cage = (8f, 8f), Stones = (-8f, 2f), Gate = (0f, 20f);

    private static readonly int[] Levels = [1, 2, 3];

    private static int WakeLevel(float x, float z) => AwakeningRules.WakeLevel(x, z, Cage.X, Cage.Z);

    private static float From((float X, float Z) start, float x, float z) =>
        AwakeningRules.Distance(start.X, start.Z, x, z);

    private static bool IsAwake(AwakeningClock clock, float x, float z) =>
        clock.IsAwake(WakeLevel(x, z), From(Cage, x, z), From(Stones, x, z), From(Gate, x, z));

    private static string ReadText(string path) => ProjectFiles.Read(path).Replace("\r", "");

    // ---- Which objects wake at which level ----

    [Theory]
    [InlineData("Spirit Cage", 8f, 8f, 1)]
    [InlineData("Palm", 12f, 14f, 1)]
    [InlineData("Bush", 4f, 4f, 1)]
    [InlineData("Symbol Stones", -8f, 2f, 2)]
    [InlineData("Shrine", -13f, 12f, 2)]
    [InlineData("Rock Large", 6f, -8f, 2)]
    [InlineData("Rock Medium", -6f, -10f, 2)]
    [InlineData("Fallen Log", -4f, 7f, 2)]
    [InlineData("Tree A", -16f, -2f, 2)]
    [InlineData("Tree B", 15f, -4f, 2)]
    [InlineData("Ancient Gate", 0f, 20f, 2)] // Exactly 20 metres.
    [InlineData("Pine", -19f, 8f, 3)]
    [InlineData("Tree C", -11f, 18f, 3)]
    [InlineData("Waterfall", 18f, 18f, 3)]
    [InlineData("Cliff", 24f, 28f, 3)]
    [InlineData("Mountain", -26f, 34f, 3)]
    public void Each_object_wakes_at_its_level(string name, float x, float z, int level)
    {
        // The place is also the one in the Island scene.
        string scene = ReadText(Island);
        string model = scene.Split("--- !u!").Single(part => part.Contains("value: " + name + "\n"));
        Assert.Contains($"propertyPath: m_LocalPosition.x\n      value: {x}\n", model);
        Assert.Contains($"propertyPath: m_LocalPosition.z\n      value: {z}\n", model);
        Assert.Equal(level, WakeLevel(x, z));
    }

    [Theory]
    [InlineData(20f, 8f, 1)] // 12 metres from the cage, and more than 20 from the middle.
    [InlineData(20.1f, 8f, 3)]
    [InlineData(-20f, 0f, 2)]
    [InlineData(-20.1f, 0f, 3)]
    public void The_two_circles_end_at_12_and_20_metres(float x, float z, int level) =>
        Assert.Equal(level, WakeLevel(x, z));

    [Fact]
    public void Every_level_wakes_a_part_of_the_decoration()
    {
        var counts = DecorationPlanner.Plan().GroupBy(item => WakeLevel(item.X, item.Z))
            .ToDictionary(group => group.Key, group => group.Count());
        Assert.Equal(Levels, counts.Keys.Order());
        Assert.All(counts.Values, count => Assert.True(count >= 20, $"Only {count} objects"));
    }

    // ---- The waves ----

    [Fact]
    public void A_wave_reaches_near_objects_first_and_all_objects_in_time()
    {
        foreach (int level in Levels)
        {
            float before = 0f;
            for (float metres = 0f; metres < 100f; metres += 1f)
            {
                float delay = AwakeningRules.WaveDelay(level, metres);
                Assert.InRange(delay, before, AwakeningRules.WaveSeconds(level));
                before = delay;
            }
            Assert.True(AwakeningRules.WaveDelay(level, 0f) < 0.3f);
            Assert.True(AwakeningRules.WaveDelay(level, 10f) > AwakeningRules.WaveDelay(level, 5f));
        }
    }

    [Fact]
    public void A_wave_is_long_enough_for_its_circle()
    {
        for (float x = -30f; x <= 30f; x += 0.5f)
            for (float z = -30f; z <= 30f; z += 0.5f)
            {
                int level = WakeLevel(x, z);
                if (level == 1) Assert.True(From(Cage, x, z) <= AwakeningRules.WaveMetres(1) + 0.02f);
                if (level <= 2) Assert.True(From(Stones, x, z) <= AwakeningRules.WaveMetres(2));
                Assert.True(From(Gate, x, z) <= AwakeningRules.WaveMetres(3));
            }
    }

    [Fact]
    public void The_ground_and_the_objects_wake_together()
    {
        foreach (int level in Levels)
        {
            float metres = AwakeningRules.WaveMetres(level) / 2f;
            float ring = AwakeningRules.RingMetres(level, AwakeningRules.WaveDelay(level, metres));
            // The object changes in the middle of the soft edge.
            Assert.Equal(metres + AwakeningRules.SoftMetres / 2f, ring, 2);
            Assert.Equal(0f, AwakeningRules.RingMetres(level, 0f));
            Assert.True(AwakeningRules.RingMetres(level, AwakeningRules.WaveSeconds(level)) > 1000f);
        }
    }

    [Theory]
    [InlineData(1f / 60f)]
    [InlineData(1f / 10f)]
    public void Level_3_is_finished_after_2_and_a_half_seconds_and_before_the_ending(float frame)
    {
        var clock = new AwakeningClock();
        var ending = new EndingTimer();
        clock.JumpTo(2);
        clock.ChangeTo(3);
        ending.FlagChanged(GameFlag.GateOpened, true);
        float time = 0f;
        while (clock.IsMoving)
        {
            clock.Tick(frame);
            time += frame;
            Assert.False(ending.Tick(frame, false));
        }
        Assert.InRange(time, 2f, 2.501f);
        Assert.Equal(1f, clock.Progress);
        Assert.True(IsAwake(clock, -26f, 34f));
        Assert.True(IsAwake(clock, 500f, 500f));
        Assert.True(EndingTimer.DelaySeconds > 2.5f);
    }

    [Fact]
    public void The_game_wakes_the_island_step_by_step()
    {
        var progress = new ProgressState();
        var clock = new AwakeningClock();
        progress.AwakeningLevelChanged += clock.ChangeTo;
        clock.JumpTo(progress.AwakeningLevel);
        Assert.False(clock.IsMoving);
        Assert.False(IsAwake(clock, 8f, 8f));

        progress.Set(GameFlag.BirdFreed);
        Assert.True(clock.IsMoving);
        Assert.False(IsAwake(clock, 8f, 8f)); // Not before the wave.
        clock.Tick(0.5f);
        Assert.True(IsAwake(clock, 8f, 8f));
        Assert.False(IsAwake(clock, 12f, 14f));
        clock.Tick(1.5f);
        Assert.True(IsAwake(clock, 12f, 14f));
        Assert.False(IsAwake(clock, -8f, 2f));
        Assert.False(clock.IsMoving);

        progress.Set(GameFlag.PuzzleSolved);
        Assert.True(IsAwake(clock, 12f, 14f)); // Level 1 stays awake.
        clock.Tick(3f);
        Assert.True(IsAwake(clock, -8f, 2f));
        Assert.False(IsAwake(clock, -26f, 34f));

        progress.Set(GameFlag.GateOpened);
        clock.Tick(2.4f);
        Assert.True(IsAwake(clock, -26f, 34f));
    }

    [Fact]
    public void A_new_wave_does_not_stop_the_one_before()
    {
        var clock = new AwakeningClock();
        clock.ChangeTo(1);
        clock.Tick(1f);
        clock.ChangeTo(2);
        clock.Tick(1f);
        Assert.True(IsAwake(clock, 20f, 8f)); // At the end of wave 1, and wave 2 is not there yet.
        Assert.False(AwakeningRules.WaveDelay(2, From(Stones, 20f, 8f)) <= 1f);
        Assert.True(clock.IsMoving);
    }

    [Fact]
    public void A_jump_over_a_level_wakes_the_lower_level_too()
    {
        var clock = new AwakeningClock();
        clock.ChangeTo(2);
        clock.Tick(3f);
        Assert.True(IsAwake(clock, 8f, 8f));
        Assert.True(IsAwake(clock, 20f, 8f));
        Assert.Equal(0f, clock.RingMetres(1));
    }

    [Fact]
    public void A_reset_puts_the_island_to_sleep_at_once()
    {
        var progress = new ProgressState();
        var clock = new AwakeningClock();
        progress.AwakeningLevelChanged += clock.ChangeTo;
        progress.Set(GameFlag.BirdFreed);
        progress.Set(GameFlag.PuzzleSolved);
        clock.Tick(1f); // In the middle of the wave.
        progress.Reset();
        Assert.Equal(0, clock.Level);
        Assert.False(clock.IsMoving);
        Assert.Equal(1f, clock.Progress);
        Assert.All(Levels, level => Assert.Equal(0f, clock.RingMetres(level)));
        Assert.False(IsAwake(clock, 8f, 8f));

        progress.Set(GameFlag.BirdFreed);
        clock.Tick(2f);
        Assert.True(IsAwake(clock, 8f, 8f));
        Assert.False(IsAwake(clock, -8f, 2f));
    }

    [Fact]
    public void A_game_that_starts_at_a_higher_level_is_awake_at_once()
    {
        var clock = new AwakeningClock();
        clock.JumpTo(2);
        Assert.False(clock.IsMoving);
        Assert.True(IsAwake(clock, -8f, 2f));
        Assert.False(IsAwake(clock, -26f, 34f));
    }

    // ---- The light and the fog ----

    private static float Linear(float value) => MathF.Pow(value, 2.2f);

    private static float Brightness(LookColor color) =>
        0.2126f * Linear(color.Red) + 0.7152f * Linear(color.Green) + 0.0722f * Linear(color.Blue);

    private static float LightOnTheGround(AwakeningLook look) =>
        Brightness(look.Sun) * look.SunStrength * MathF.Sin(48f * MathF.PI / 180f) + Brightness(look.Shade);

    [Fact]
    public void The_light_gets_stronger_and_warmer()
    {
        AwakeningLook asleep = AwakeningLook.ForLevel(0), half = AwakeningLook.ForLevel(2), awake = AwakeningLook.ForLevel(3);
        Assert.True(asleep.SunStrength < half.SunStrength && half.SunStrength < awake.SunStrength);
        Assert.True(asleep.Sun.Blue > asleep.Sun.Red); // Cold.
        Assert.True(half.Sun.Red > half.Sun.Blue); // Warm.
        Assert.True(awake.Sun.Red - awake.Sun.Blue > half.Sun.Red - half.Sun.Blue);
        Assert.Equal(asleep, AwakeningLook.ForLevel(1));
    }

    [Fact]
    public void The_fog_is_light_grey_then_thinner_then_gone()
    {
        AwakeningLook asleep = AwakeningLook.ForLevel(0);
        float[] fog = [asleep.Fog.Red, asleep.Fog.Green, asleep.Fog.Blue];
        Assert.True(fog.Min() > 0.7f && fog.Max() - fog.Min() < 0.05f);
        Assert.True(asleep.FogDensity > AwakeningLook.ForLevel(2).FogDensity);
        Assert.True(AwakeningLook.ForLevel(2).FogDensity > 0f);
        Assert.Equal(0f, AwakeningLook.ForLevel(3).FogDensity);
        Assert.Equal(1f, AwakeningLook.ForLevel(3).Visibility(200f));
    }

    [Fact]
    public void The_player_sees_the_way_at_every_level()
    {
        foreach (int level in new[] { 0, 1, 2, 3 })
        {
            AwakeningLook look = AwakeningLook.ForLevel(level);
            // From the camera at the start to the Ancient Gate.
            Assert.True(look.Visibility(37f) > 0.65f, $"Level {level}: {look.Visibility(37f)}");
            Assert.True(LightOnTheGround(look) > 0.7f * LightOnTheGround(AwakeningLook.ForLevel(3)), $"Level {level}");
        }
    }

    [Fact]
    public void The_light_and_the_fog_change_softly()
    {
        AwakeningLook from = AwakeningLook.ForLevel(2), to = AwakeningLook.ForLevel(3);
        Assert.Equal(from, AwakeningLook.Mix(from, to, 0f));
        Assert.Equal(to.FogDensity, AwakeningLook.Mix(from, to, 1f).FogDensity, 5);
        Assert.Equal(to.SunStrength, AwakeningLook.Mix(from, to, 5f).SunStrength, 5);
        float before = from.FogDensity;
        for (float part = 0.02f; part <= 1f; part += 0.02f)
        {
            float now = AwakeningLook.Mix(from, to, part).FogDensity;
            Assert.InRange(before - now, 0f, from.FogDensity * 0.04f);
            before = now;
        }
    }

    // ---- The materials ----

    [Fact]
    public void Every_asleep_material_is_in_the_gallery()
    {
        string[] files = ProjectFiles.Names(Gallery, "*_asleep.mat");
        Assert.Equal(AwakeningMaterials.Names.Select(name => name + "_asleep.mat").Order(), files.Order());
        foreach (string name in AwakeningMaterials.Names)
        {
            Assert.NotEmpty(ProjectFiles.Read(Gallery + name + ".mat"));
            Assert.Contains($"m_Name: {name}_asleep\n", ReadText(Gallery + name + "_asleep.mat"));
            Assert.Equal(name, AwakeningMaterials.AwakeName(name + "_asleep"));
        }
        Assert.Equal("", AwakeningMaterials.AwakeName("bark"));
        Assert.Equal("", AwakeningMaterials.AwakeName(null));
        Assert.DoesNotContain(AwakeningMaterials.Flowers, AwakeningMaterials.Names);
    }

    private static (string Texture, string Scale) BaseMap(string material)
    {
        Match found = Regex.Match(ReadText(Gallery + material + ".mat"),
            @"- _BaseMap:\n\s+m_Texture: \{fileID: \d+, guid: (\w+), type: 3\}\n\s+m_Scale: (\{.+\})");
        Assert.True(found.Success, material);
        return (found.Groups[1].Value, found.Groups[2].Value);
    }

    [Fact]
    public void The_asleep_ground_has_its_texture_and_the_same_tiling()
    {
        Assert.Contains("guid: " + BaseMap("grassground_asleep").Texture,
            ProjectFiles.Read(Textures + "grassground_asleep.jpg.meta"));
        Assert.Equal(BaseMap("grassground").Scale, BaseMap("grassground_asleep").Scale);
        Assert.Equal(BaseMap("soil").Scale, BaseMap("soil_asleep").Scale);
    }

    [Fact]
    public void The_asleep_leaves_are_grey_brown_and_show_both_sides()
    {
        string leaves = ReadText(Gallery + "leaves_asleep.mat");
        Assert.Contains("- _Cull: 0\n", leaves);
        Assert.Contains("- _AlphaClip: 1\n", leaves);
        Assert.Contains("- _ALPHATEST_ON\n", leaves);
        Assert.Equal(BaseMap("leaves"), BaseMap("leaves_asleep"));

        Match tint = Regex.Match(leaves, @"- _BaseColor: \{r: ([\d.]+), g: ([\d.]+), b: ([\d.]+), a: 1\}");
        // The average colour of leaves.png, measured in the file.
        float[] average = [0.228f, 0.417f, 0.122f];
        float[] color = average.Select((light, i) => light * Linear(float.Parse(tint.Groups[i + 1].Value,
            System.Globalization.CultureInfo.InvariantCulture))).ToArray();
        Assert.True(color[0] > color[1] && color[1] > color[2], string.Join(" ", color)); // Brown.
        Assert.True(color[2] > color[0] * 0.5f); // And grey.
        Assert.InRange(color[1], 0.07f, 0.15f);
    }

    [Fact]
    public void Asleep_is_grey_and_not_dark()
    {
        foreach (string name in AwakeningMaterials.Names)
        {
            Assert.Equal(name != "leaves", AwakeningMaterials.TryGetBrightness(name, out float brightness));
            Assert.InRange(brightness, 0.5f, 10f);
            Assert.InRange(AwakeningMaterials.WantedLight(name), 0.07f, 0.2f);
        }
        Assert.True(AwakeningMaterials.WantedLight("soil") >= 2f * AwakeningMaterials.WantedLight("grassground"),
            "The player must see the path on the ground.");
        Assert.False(AwakeningMaterials.TryGetBrightness("gold", out float same));
        Assert.Equal(1f, same);
    }

    // ---- What never changes ----

    [Theory]
    [InlineData("Player", true)]
    [InlineData("Echo Guardian", true)]
    [InlineData("Royal Key", true)]
    [InlineData("Kings Crest", true)]
    [InlineData("SpiritCage_Bird", true)]
    [InlineData("AncientGate_Portal", true)]
    [InlineData("SymbolStones_Symbol1_Sun", true)]
    [InlineData("SymbolStones_Symbol2_Leaf", true)]
    [InlineData("SymbolStones_Symbol3_Moon", true)]
    [InlineData("SymbolStones_Symbol4_Mountain", true)]
    [InlineData("Vine Bridge", true)]
    [InlineData("Symbol Stones", false)]
    [InlineData("Mountain", false)]
    [InlineData("Decoration", false)]
    [InlineData("Island Ground", false)]
    public void Some_objects_never_change(string name, bool never) =>
        Assert.Equal(never, AwakeningMaterials.IsAlwaysAwake(name));

    // ---- The files ----

    [Fact]
    public void The_fog_is_in_the_web_build()
    {
        // Unity keeps only the fog modes of the scenes in the build. 0 is this automatic mode.
        Assert.Contains("m_FogStripping: 0\n", ReadText("ProjectSettings/GraphicsSettings.asset"));
        string scene = ReadText(Island);
        Assert.Contains("m_Fog: 1\n", scene);
        Assert.Contains("m_FogMode: 3\n", scene); // Exponential Squared.
        Assert.Matches(@"enabled: 1\n\s+path: " + Regex.Escape(Island), ReadText("ProjectSettings/EditorBuildSettings.asset"));
        Assert.Contains("fogMode = FogMode.ExponentialSquared", ProjectFiles.Read(World + "IslandAwakening.cs"));
        Assert.Contains("ShaderLibrary/Fog.hlsl", ProjectFiles.Read(World + "AwakeningGround.shader"));
    }

    [Fact]
    public void The_script_the_shader_and_the_menu_use_the_same_names()
    {
        string script = ProjectFiles.Read(World + "IslandAwakening.cs");
        string shader = ProjectFiles.Read(World + "AwakeningGround.shader");
        string menu = ProjectFiles.Read(World + "Editor/IslandAwakeningMenu.cs");
        string[] properties = Regex.Matches(script, "PropertyToID\\(\"(\\w+)\"\\)").Select(m => m.Groups[1].Value).ToArray();
        Assert.Equal(11, properties.Length);
        Assert.All(properties, name => Assert.Contains(name + "(\"", shader));

        string[] fields = Regex.Matches(script, @"\[SerializeField\] private [\w\[\]]+ (\w+)").Select(m => m.Groups[1].Value).ToArray();
        Assert.Equal(8, fields.Length);
        Assert.All(fields, name => Assert.Contains($"\"{name}\"", menu));
        Assert.Contains($"m_Name: {AwakeningMaterials.GroundName}\n", ReadText(Island));
        string decoration = ProjectFiles.Read(World + "Editor/IslandDecorationMenu.cs");
        Assert.Contains($"new GameObject(\"{AwakeningMaterials.PathName}\"", decoration);
        Assert.Contains($"RootName = \"{AwakeningMaterials.DecorationName}\"", decoration);
    }

    [Fact]
    public void New_files_have_their_own_meta_files()
    {
        string[] files =
        [
            World + "AwakeningRules.cs", World + "AwakeningLook.cs", World + "AwakeningMaterials.cs",
            World + "IslandAwakening.cs", World + "AwakeningGround.shader", World + "Editor/IslandAwakeningMenu.cs",
            Gallery + "grassground_asleep.mat", Gallery + "leaves_asleep.mat"
        ];
        string[] ids = files.Select(file => Regex.Match(ProjectFiles.Read(file + ".meta"), @"guid: ([0-9a-f]{32})\b").Groups[1].Value).ToArray();
        Assert.DoesNotContain("", ids);
        Assert.Equal(ids.Length, ids.Distinct().Count());
    }
}
