namespace LostExplorer.Tests;

/// <summary>TEMPORARY. Delete this file together with TemporaryGuardianKey and TemporaryGuardianRule.</summary>
public class TemporaryGuardianTests
{
    private readonly ProgressState state = new();

    [Fact]
    public void G_works_once_and_only_after_the_crest()
    {
        Assert.Equal("", TemporaryGuardianRule.Prompt(state));
        Assert.Contains("King's Crest", TemporaryGuardianRule.Press(state));
        Assert.False(state.Has(GameFlag.GuardianBeaten));

        state.Set(GameFlag.HasCrest);
        Assert.Contains("Press G", TemporaryGuardianRule.Prompt(state));
        Assert.Contains("beaten", TemporaryGuardianRule.Press(state));
        Assert.True(state.Has(GameFlag.GuardianBeaten));

        Assert.Equal("", TemporaryGuardianRule.Prompt(state));
        Assert.Equal("", TemporaryGuardianRule.Press(state));
    }
}
