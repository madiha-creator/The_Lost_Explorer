namespace LostExplorer.Tests;

public class UiLockTests
{
    private sealed class Script(bool on)
    {
        public bool On = on;
    }

    private readonly Script controller = new(true);
    private readonly Script animator = new(true);
    private readonly List<Script> scene;
    private readonly UiLockLogic<Script> uiLock;

    public UiLockTests()
    {
        scene = [controller, animator];
        uiLock = new UiLockLogic<Script>(() => scene, s => s.On, (s, on) => s.On = on);
    }

    [Fact]
    public void Player_is_off_while_a_screen_is_open_and_comes_back()
    {
        var screen = new object();
        uiLock.Open(screen);
        uiLock.Apply();
        Assert.True(uiLock.IsLocked);
        Assert.False(controller.On || animator.On);

        uiLock.Close(screen);
        uiLock.Apply();
        Assert.False(uiLock.IsLocked);
        Assert.True(controller.On && animator.On);
    }

    [Fact]
    public void Player_comes_back_only_after_the_last_screen_closes()
    {
        object dialogue = new(), pause = new();
        uiLock.Open(dialogue);
        uiLock.Open(pause);
        uiLock.Apply();
        uiLock.Close(dialogue);
        uiLock.Apply();
        Assert.False(controller.On);
        uiLock.Close(pause);
        uiLock.Apply();
        Assert.True(controller.On);
    }

    [Fact]
    public void Opening_or_closing_twice_changes_nothing()
    {
        object dialogue = new(), pause = new();
        uiLock.Open(dialogue);
        uiLock.Open(dialogue);
        uiLock.Open(pause);
        uiLock.Close(dialogue);
        uiLock.Close(dialogue);
        uiLock.Close(null);
        Assert.True(uiLock.IsLocked);
        uiLock.Close(pause);
        Assert.False(uiLock.IsLocked);
        Assert.Throws<ArgumentNullException>(() => uiLock.Open(null));
    }

    [Fact]
    public void A_script_that_was_already_off_stays_off()
    {
        animator.On = false;
        var screen = new object();
        uiLock.Open(screen);
        uiLock.Apply();
        uiLock.Close(screen);
        uiLock.Apply();
        Assert.True(controller.On);
        Assert.False(animator.On);
    }

    [Fact]
    public void Works_without_a_player()
    {
        scene.Clear();
        var screen = new object();
        uiLock.Open(screen);
        uiLock.Apply();
        Assert.True(uiLock.IsLocked);
        uiLock.Close(screen);
        uiLock.Apply();
        Assert.False(uiLock.IsLocked);
    }

    [Fact]
    public void Catches_a_player_that_appears_or_is_switched_on_while_locked()
    {
        var screen = new object();
        uiLock.Open(screen);
        uiLock.Apply();
        var newPlayer = new Script(true);
        scene.Add(newPlayer);
        controller.On = true;
        uiLock.Apply();
        Assert.False(newPlayer.On || controller.On);

        uiLock.Close(screen);
        uiLock.Apply();
        Assert.True(newPlayer.On && controller.On);
    }

    [Fact]
    public void Does_not_switch_on_later_what_other_code_switched_off()
    {
        var screen = new object();
        uiLock.Open(screen);
        uiLock.Apply();
        uiLock.Close(screen);
        uiLock.Apply();
        controller.On = false;
        uiLock.Apply();
        Assert.False(controller.On);
    }

    [Fact]
    public void Busy_lasts_until_the_end_of_the_frame_that_closed_the_last_screen()
    {
        Assert.False(uiLock.IsBusy);
        var screen = new object();
        uiLock.Open(screen);
        Assert.True(uiLock.IsBusy);
        uiLock.Apply();
        Assert.True(uiLock.IsBusy);

        uiLock.Close(screen);
        Assert.False(uiLock.IsLocked);
        Assert.True(uiLock.IsBusy);
        uiLock.Apply();
        Assert.False(uiLock.IsBusy);
    }

    [Fact]
    public void Only_the_screen_that_opened_last_is_on_top()
    {
        object dialogue = new(), gameOver = new();
        Assert.False(uiLock.IsTop(dialogue));
        uiLock.Open(dialogue);
        uiLock.Open(gameOver);
        uiLock.Open(dialogue);
        Assert.True(uiLock.IsTop(gameOver));
        Assert.False(uiLock.IsTop(dialogue));
        uiLock.Close(gameOver);
        Assert.True(uiLock.IsTop(dialogue));
    }
}
