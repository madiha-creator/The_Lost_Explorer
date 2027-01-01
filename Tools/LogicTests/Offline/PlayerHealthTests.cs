namespace LostExplorer.Tests;

public class PlayerHealthTests
{
    private readonly PlayerHealthLogic health = new();

    private bool Hit(float now, int amount = 1, bool locked = false) => health.TakeDamage(amount, now, locked);

    [Fact]
    public void Starts_with_five_and_loses_the_damage()
    {
        Assert.Equal(5, health.Current);
        Assert.True(Hit(0f));
        Assert.Equal(4, health.Current);
        Assert.True(Hit(10f, 3));
        Assert.Equal(1, health.Current);
        Assert.False(health.IsDead);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Damage_that_is_not_above_zero_does_nothing(int amount)
    {
        Assert.False(Hit(0f, amount));
        Assert.Equal(5, health.Current);
        // It also gives no protection.
        Assert.True(Hit(0f));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(99)]
    public void Health_stops_at_zero(int amount)
    {
        Assert.True(Hit(0f, amount));
        Assert.Equal(0, health.Current);
        Assert.True(health.IsDead);
    }

    [Fact]
    public void Zero_is_reached_only_once()
    {
        int gameOvers = 0;
        for (float now = 0f; now < 20f; now += 2f)
            if (Hit(now) && health.IsDead) gameOvers++;
        Assert.Equal(1, gameOvers);
        Assert.Equal(0, health.Current);
    }

    [Fact]
    public void Cannot_be_hurt_for_one_second_after_a_hit()
    {
        Assert.True(Hit(10f));
        Assert.False(Hit(10f));
        Assert.False(Hit(10.95f));
        Assert.Equal(4, health.Current);
        Assert.True(Hit(11f));
        Assert.Equal(3, health.Current);
    }

    [Fact]
    public void A_blocked_hit_does_not_make_the_protection_longer()
    {
        Hit(10f);
        Hit(10.9f);
        Assert.True(Hit(11.1f));
    }

    [Fact]
    public void A_dodge_protects_for_half_a_second()
    {
        Assert.True(health.Dodge(10f, false));
        Assert.False(Hit(10f));
        Assert.False(Hit(10.45f));
        Assert.Equal(5, health.Current);
        Assert.True(Hit(10.5f));
    }

    [Fact]
    public void A_dodge_protects_again_one_second_after_the_last_one()
    {
        health.Dodge(10f, false);
        Assert.False(health.Dodge(10.95f, false));
        Assert.True(health.Dodge(11f, false));
        Assert.False(Hit(11.45f));
        Assert.True(Hit(11.5f));
    }

    [Fact]
    public void A_dodge_that_is_too_early_does_not_protect_and_does_not_start_the_wait_again()
    {
        health.Dodge(10f, false);
        Assert.False(health.Dodge(10.6f, false));
        Assert.True(Hit(10.7f));
        Assert.True(health.Dodge(11f, false));
    }

    [Fact]
    public void No_damage_while_a_screen_is_open()
    {
        Assert.False(Hit(0f, 5, locked: true));
        Assert.Equal(5, health.Current);
        // The blocked hit gives no protection after the screen closes.
        Assert.True(Hit(0.1f));
    }

    [Fact]
    public void A_dodge_while_a_screen_is_open_does_not_count()
    {
        Assert.False(health.Dodge(10f, true));
        Assert.True(health.Dodge(10.1f, false));
    }

    [Fact]
    public void Try_again_gives_full_health_and_the_player_can_lose_again()
    {
        var gameOver = new GameOverLogic();
        gameOver.TryAgain += health.Reset;

        Hit(10f, 5);
        Assert.False(health.Dodge(10.1f, false));
        Assert.True(gameOver.SendTryAgain());
        Assert.Equal(5, health.Current);
        Assert.False(health.IsDead);

        // No protection is left from before the reset.
        Assert.True(Hit(10.2f, 5));
        Assert.True(health.IsDead);
    }

    [Fact]
    public void Try_again_makes_the_dodge_ready()
    {
        health.Dodge(10f, false);
        health.Reset();
        Assert.True(Hit(10.1f));
        Assert.True(health.Dodge(10.2f, false));
    }
}
