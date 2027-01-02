namespace LostExplorer.Tests;

public class MoveTrackerTests
{
    private readonly MoveTracker tracker = new();

    private void Record(params PlayerMove[] moves)
    {
        foreach (PlayerMove move in moves) tracker.Record(move);
    }

    [Fact]
    public void Two_repeats_are_not_a_habit()
    {
        Record(PlayerMove.Kick, PlayerMove.Kick);
        Assert.False(tracker.TryGetHabit(out _));
    }

    [Fact]
    public void Three_repeats_are_a_habit()
    {
        Record(PlayerMove.Dodge, PlayerMove.Kick, PlayerMove.Dodge, PlayerMove.Dodge);
        Assert.True(tracker.TryGetHabit(out PlayerMove habit));
        Assert.Equal(PlayerMove.Dodge, habit);
    }

    [Fact]
    public void Only_the_last_six_moves_count()
    {
        Record(PlayerMove.Kick, PlayerMove.Kick, PlayerMove.Kick,
            PlayerMove.Dodge, PlayerMove.Dodge, PlayerMove.Power, PlayerMove.Power);
        Assert.False(tracker.TryGetHabit(out _));
    }

    [Fact]
    public void The_newest_move_wins_a_tie()
    {
        Record(PlayerMove.Kick, PlayerMove.Kick, PlayerMove.Kick,
            PlayerMove.Dodge, PlayerMove.Dodge, PlayerMove.Dodge);
        Assert.True(tracker.TryGetHabit(out PlayerMove habit));
        Assert.Equal(PlayerMove.Dodge, habit);
    }

    [Fact]
    public void Clear_forgets_the_moves()
    {
        Record(PlayerMove.Kick, PlayerMove.Kick, PlayerMove.Kick);
        tracker.Clear();
        Assert.False(tracker.TryGetHabit(out _));
    }
}
