namespace LostExplorer.Tests;

/// <summary>Which object is near, which area the player is in, and how high the bridge is.</summary>
public class WorldMapTests
{
    private static WorldPlace Box(WorldTarget target, float x, float z, float halfX, float halfZ, string symbol = "") =>
        new(target, symbol, x - halfX, x + halfX, z - halfZ, z + halfZ);

    private static WorldPlace Near(float x, float z, params WorldPlace[] places) =>
        WorldPlace.Nearest(places, x, z, 2f, _ => true);

    [Fact]
    public void Reach_counts_from_the_edge_of_the_object()
    {
        WorldPlace gate = Box(WorldTarget.AncientGate, 0f, 20f, 4.7f, 1.9f);
        Assert.Null(Near(0f, 16f, gate));
        Assert.Same(gate, Near(0f, 16.2f, gate));
        Assert.Same(gate, Near(4.5f, 16.2f, gate));
        Assert.Same(gate, Near(0f, 20f, gate));
        // Near one side and near the other side, but the corner is too far.
        Assert.Null(Near(6.5f, 16.5f, gate));
    }

    [Fact]
    public void The_stone_in_front_of_the_player_wins()
    {
        WorldPlace[] stones =
        [
            Box(WorldTarget.SymbolStone, -9.8f, 2f, 0.7f, 0.5f, "sun"),
            Box(WorldTarget.SymbolStone, -8.6f, 2f, 0.7f, 0.5f, "leaf"),
            Box(WorldTarget.SymbolStone, -7.4f, 2f, 0.7f, 0.5f, "moon"),
            Box(WorldTarget.SymbolStone, -6.2f, 2f, 0.7f, 0.5f, "mountain")
        ];
        Assert.Equal("sun", Near(-9.8f, 0.5f, stones).Symbol);
        Assert.Equal("leaf", Near(-8.7f, 0.5f, stones).Symbol);
        Assert.Equal("moon", Near(-7.5f, 0.5f, stones).Symbol);
        Assert.Equal("mountain", Near(-5f, 3f, stones).Symbol);
        Assert.Null(Near(-8f, -4f, stones));
    }

    [Fact]
    public void A_finished_object_does_not_hide_the_next_one()
    {
        WorldPlace bridge = Box(WorldTarget.VineBridge, -6f, 11f, 3f, 1.5f);
        WorldPlace shrine = Box(WorldTarget.Shrine, -13f, 12f, 3.5f, 3.5f);
        WorldPlace[] both = [bridge, shrine];
        Assert.Same(bridge, Near(-8.5f, 11f, both));
        Assert.Same(shrine, WorldPlace.Nearest(both, -8.5f, 11f, 2f, place => place != bridge));
    }

    [Fact]
    public void The_area_changes_inside_a_circle_and_stays_between_circles()
    {
        AreaCircle[] circles =
        [
            new(GameArea.Mountain, 0f, -8f, 9f),
            new(GameArea.Jungle, 8f, 8f, 8f),
            new(GameArea.Gate, 0f, 20f, 7f)
        ];
        GameArea area = AreaCircle.Find(circles, 0f, -6f, GameArea.Mountain);
        Assert.Equal(GameArea.Mountain, area);
        area = AreaCircle.Find(circles, 8f, 6f, area);
        Assert.Equal(GameArea.Jungle, area);
        area = AreaCircle.Find(circles, -6f, 11f, area);
        Assert.Equal(GameArea.Jungle, area);
        area = AreaCircle.Find(circles, 0f, 17f, area);
        Assert.Equal(GameArea.Gate, area);
    }

    [Fact]
    public void In_two_circles_the_nearer_middle_wins_and_an_empty_circle_never_counts()
    {
        AreaCircle[] circles =
        [
            new(GameArea.Cave, 0f, 0f, 0f),
            new(GameArea.Jungle, 0f, 0f, 10f),
            new(GameArea.Shrine, 8f, 0f, 4f)
        ];
        Assert.Equal(GameArea.Jungle, AreaCircle.Find(circles, 0f, 0f, GameArea.Gate));
        Assert.Equal(GameArea.Shrine, AreaCircle.Find(circles, 7f, 0f, GameArea.Gate));
        Assert.Equal(GameArea.Gate, AreaCircle.Find([], 0f, 0f, GameArea.Gate));
    }

    [Theory]
    [InlineData(0f, 0f, 1.15f)]
    [InlineData(1.25f, 0f, 0.96f)]
    [InlineData(-1.25f, 0.5f, 0.96f)] // Both halves are the same.
    [InlineData(2.66f, 0f, 0f)]
    [InlineData(4f, 0f, 0f)]
    [InlineData(0f, 0.9f, 0f)] // Next to the bridge.
    public void The_bridge_is_high_in_the_middle_and_low_at_the_ends(float x, float z, float height) =>
        Assert.Equal(height, BridgeDeck.HeightAt(x, z), 2);
}
