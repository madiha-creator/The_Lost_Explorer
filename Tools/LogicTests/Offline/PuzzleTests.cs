namespace LostExplorer.Tests;

public class PuzzleTests
{
    private static readonly string[] Order = ["sun", "moon", "star"];
    private readonly List<string> events = [];

    private SymbolPuzzle Listen(SymbolPuzzle puzzle)
    {
        puzzle.Progressed += count => events.Add($"progress {count}");
        puzzle.Failed += () => events.Add("failed");
        puzzle.Solved += () => events.Add("solved");
        return puzzle;
    }

    private static void Press(SymbolPuzzle puzzle, params string[] symbols)
    {
        foreach (string symbol in symbols) puzzle.Press(symbol);
    }

    [Fact]
    public void Correct_order_solves_once_and_later_presses_do_nothing()
    {
        SymbolPuzzle puzzle = Listen(new SymbolPuzzle(Order));
        Press(puzzle, "sun", "moon", "star", "sun", "wrong", "star");
        Assert.True(puzzle.IsSolved);
        Assert.Equal(["progress 1", "progress 2", "progress 3", "solved"], events);
    }

    [Theory]
    [InlineData("star")]
    [InlineData("sun")] // The first symbol again is also wrong, and does not count as a new start.
    [InlineData("unknown")]
    [InlineData("")]
    [InlineData(null)]
    public void Wrong_symbol_fails_and_starts_again(string wrong)
    {
        SymbolPuzzle puzzle = Listen(new SymbolPuzzle(Order));
        Press(puzzle, "sun", wrong);
        Assert.Equal(["progress 1", "failed"], events);
        Assert.Equal(0, puzzle.CorrectCount);

        Press(puzzle, "moon");
        Assert.Equal("failed", events[^1]);
        Press(puzzle, "sun", "moon", "star");
        Assert.Equal("solved", events[^1]);
    }

    [Fact]
    public void The_same_symbol_can_be_used_twice()
    {
        SymbolPuzzle puzzle = Listen(new SymbolPuzzle(["sun", "sun", "moon"]));
        Press(puzzle, "sun", "sun", "moon");
        Assert.Equal("solved", events[^1]);
    }

    [Fact]
    public void Capital_letters_and_spaces_do_not_matter()
    {
        var puzzle = new SymbolPuzzle(["Sun ", "moon"]);
        Press(puzzle, "sun", " MOON");
        Assert.True(puzzle.IsSolved);
    }

    [Fact]
    public void Empty_order_gives_a_clear_error()
    {
        Assert.Contains("no correct order", Assert.Throws<ArgumentException>(() => new SymbolPuzzle([])).Message);
        Assert.Contains("no correct order", Assert.Throws<ArgumentException>(() => new SymbolPuzzle(null)).Message);
        Assert.Contains("Symbol number 2", Assert.Throws<ArgumentException>(() => new SymbolPuzzle(["sun", " "])).Message);
    }

    [Fact]
    public void Shrine_presses_work_only_with_light()
    {
        var progress = new ProgressState();
        var shrine = new ShrinePuzzle(progress, Order, giveCrest: true);
        Listen(shrine.Puzzle);

        foreach (string symbol in Order) Assert.False(shrine.Press(symbol));
        Assert.Empty(events);
        Assert.False(progress.Has(GameFlag.PuzzleSolved));

        progress.Set(GameFlag.HasLight);
        foreach (string symbol in Order) Assert.True(shrine.Press(symbol));
        Assert.True(progress.Has(GameFlag.PuzzleSolved));
        Assert.True(progress.Has(GameFlag.HasCrest));
        Assert.Equal(2, progress.AwakeningLevel);
    }

    [Fact]
    public void Shrine_can_leave_the_crest_to_another_object()
    {
        var progress = new ProgressState();
        var shrine = new ShrinePuzzle(progress, ["sun"], giveCrest: false);
        progress.Set(GameFlag.HasLight);
        shrine.Press("sun");
        Assert.True(progress.Has(GameFlag.PuzzleSolved));
        Assert.False(progress.Has(GameFlag.HasCrest));
    }

    [Fact]
    public void Shrine_can_be_solved_again_after_a_reset()
    {
        var progress = new ProgressState();
        var shrine = new ShrinePuzzle(progress, ["sun"], giveCrest: true);
        progress.Set(GameFlag.HasLight);
        shrine.Press("sun");
        progress.Reset();
        Assert.False(shrine.Puzzle.IsSolved);

        progress.Set(GameFlag.HasLight);
        shrine.Press("sun");
        Assert.True(progress.Has(GameFlag.HasCrest));
    }
}
