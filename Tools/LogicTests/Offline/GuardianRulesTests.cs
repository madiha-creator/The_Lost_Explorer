using System.Globalization;
using System.Text.RegularExpressions;

namespace LostExplorer.Tests;

/// <summary>When the guardian fights, which keys kick, and which hint the guide gives at the guardian.</summary>
public class GuardianRulesTests
{
    private const string Menu = "Assets/Scripts/World/Editor/IslandGameplayMenu.cs";
    private const string Setup = "Assets/Scripts/Enemies/Editor/GuardianSceneSetup.cs";

    [Fact]
    public void The_guardian_fights_only_after_the_crest()
    {
        Assert.False(GuardianRules.CanFight(null));

        var state = new ProgressState();
        Assert.False(GuardianRules.CanFight(state));
        foreach (GameFlag flag in Enum.GetValues<GameFlag>())
            if (flag != GameFlag.HasCrest) state.Set(flag);
        Assert.False(GuardianRules.CanFight(state));

        state.Set(GameFlag.HasCrest);
        Assert.True(GuardianRules.CanFight(state));
        state.Reset();
        Assert.False(GuardianRules.CanFight(state));
    }

    [Theory]
    [InlineData("Assets/Screens/Island/Scripts/IslandPlayerController.cs")]
    [InlineData("Assets/Screens/Island/Scripts/Player/ExplorerAnimator.cs")]
    [InlineData("Assets/Scripts/Enemies/GuardianFight.cs")]
    public void Every_kick_uses_the_shared_keys(string script)
    {
        string code = ProjectFiles.Read(script);
        Assert.Single(Regex.Matches(code, @"PlayerKeys\.KickPressed"));
        Assert.DoesNotContain("jKey", code);
        Assert.DoesNotContain("kKey", code);
        Assert.DoesNotContain("leftButton", code);
    }

    [Fact]
    public void J_is_not_a_kick_key()
    {
        string code = ProjectFiles.Read("Assets/Scripts/Player/PlayerKeys.cs");
        Assert.Contains("kKey", code);
        Assert.Contains("leftButton", code);
        Assert.Contains("UiLock.IsBusy", code);
        Assert.DoesNotContain("jKey", code);
    }

    // The guardian stands at (0, 14), and a kick reaches 2.4 metres.
    [Theory]
    [InlineData(0f, 14f, GameArea.Cave)]
    [InlineData(0f, 11.6f, GameArea.Cave)]
    [InlineData(0f, 16.4f, GameArea.Cave)]
    [InlineData(2.4f, 14f, GameArea.Cave)]
    [InlineData(-2.4f, 14f, GameArea.Cave)]
    [InlineData(4f, 14f, GameArea.Cave)] // The ends of its walk.
    [InlineData(-4f, 14f, GameArea.Cave)]
    [InlineData(0f, 17.5f, GameArea.Gate)] // Right in front of the gate.
    public void The_area_at_the_guardian_is_the_cave_and_not_the_gate(float x, float z, GameArea expected) =>
        Assert.Equal(expected, AreaCircle.Find(MenuAreas(), x, z, GameArea.Mountain));

    [Fact]
    public void The_cave_area_is_at_the_guardian()
    {
        Assert.Contains("new Vector3(0f, 0f, 14f)", ProjectFiles.Read(Setup));
        Assert.Contains("\"Area Cave\", GameArea.Cave, 0f, 14f,", ProjectFiles.Read(Menu));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void The_cave_hints_are_about_the_guardian(int level) =>
        Assert.Contains("Echo Guardian", ProjectFiles.SavedHints().Get(GameArea.Cave, level));

    // The real circles, read from the menu that puts them in the scene.
    private static List<AreaCircle> MenuAreas()
    {
        static float Number(Group group) => float.Parse(group.Value, CultureInfo.InvariantCulture);
        MatchCollection found = Regex.Matches(ProjectFiles.Read(Menu),
            @"AddArea\(scene, ""[^""]+"", GameArea\.(\w+), (-?[\d.]+)f, (-?[\d.]+)f, ([\d.]+)f, changes\)");
        Assert.Equal(6, found.Count);
        return found.Select(match => new AreaCircle(Enum.Parse<GameArea>(match.Groups[1].Value),
            Number(match.Groups[2]), Number(match.Groups[3]), Number(match.Groups[4]))).ToList();
    }
}
