namespace LostExplorer.Tests;

public class GameOverAndEndingTests
{
    private readonly GameOverLogic gameOver = new();
    private readonly EndingTimer timer = new();

    [Fact]
    public void Game_over_opens_once_until_it_is_closed()
    {
        Assert.True(gameOver.Open());
        Assert.False(gameOver.Open());
        gameOver.Close();
        Assert.False(gameOver.IsOpen);
        Assert.True(gameOver.Open());
    }

    [Fact]
    public void Try_again_tells_the_listener_or_says_that_nobody_listens()
    {
        int calls = 0;
        void Restart() => calls++;

        Assert.False(gameOver.SendTryAgain());
        gameOver.TryAgain += Restart;
        Assert.True(gameOver.SendTryAgain());
        gameOver.TryAgain -= Restart;
        Assert.False(gameOver.SendTryAgain());
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Ending_opens_once_three_seconds_after_the_gate()
    {
        Assert.False(timer.Tick(10f, false));
        timer.FlagChanged(GameFlag.GateOpened, true);
        Assert.False(timer.Tick(2.9f, false));
        Assert.True(timer.Tick(0.2f, false));
        Assert.False(timer.Tick(10f, false));
    }

    [Fact]
    public void Ending_waits_until_other_screens_are_closed()
    {
        timer.FlagChanged(GameFlag.GateOpened, true);
        Assert.False(timer.Tick(5f, true));
        Assert.True(timer.Tick(0.01f, false));
    }

    [Fact]
    public void Ending_does_not_open_after_reset_or_stop()
    {
        var progress = new ProgressState();
        progress.FlagChanged += timer.FlagChanged;
        progress.Set(GameFlag.GateOpened);
        progress.Reset();
        Assert.False(timer.Tick(10f, false));

        progress.Set(GameFlag.GateOpened);
        timer.Stop();
        Assert.False(timer.Tick(10f, false));
    }

    [Fact]
    public void Only_the_gate_starts_the_ending()
    {
        foreach (GameFlag flag in Enum.GetValues<GameFlag>())
            if (flag != GameFlag.GateOpened) timer.FlagChanged(flag, true);
        Assert.False(timer.Tick(10f, false));
    }

    [Fact]
    public void Ending_shows_the_right_title_and_the_whole_team()
    {
        Assert.Equal("You awakened the island", EndingText.Title);
        Assert.Equal(["Qurat Ul Ain", "Ahamed", "Habib", "Anila", "Ahmed", "Madeha"], EndingText.Team);
        Assert.Contains("\"" + EndingText.LinesId + "\"",
            ProjectFiles.Read("Assets/Screens/Dialogue/Resources/dialogue_lines.json"));
    }
}
