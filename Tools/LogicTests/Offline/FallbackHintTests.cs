namespace LostExplorer.Tests;

public class FallbackHintTests
{
    private static FallbackHint Hint(string area, int level, string text) =>
        new() { area = area, awakening_level = level, text = text };

    [Fact]
    public void All_20_areas_and_levels_have_their_own_saved_hint()
    {
        var file = Json.Read<FallbackHintFile>(ProjectFiles.Read("Assets/Resources/fallback_hints.json"));
        FallbackHintStore store = ProjectFiles.SavedHints();
        var found = new HashSet<string>();
        foreach (GameArea area in Enum.GetValues<GameArea>())
            for (int level = 0; level <= 3; level++)
            {
                FallbackHint exact = Assert.Single(
                    file.hints, h => h.area == area.ToServerName() && h.awakening_level == level);
                Assert.Equal(exact.text, store.Get(area, level));
                found.Add(exact.text);
            }
        Assert.Equal(20, found.Count);
    }

    [Fact]
    public void Game_and_server_have_the_same_hints()
    {
        static string Clean(string text) => text.Replace("\r", "");
        Assert.Equal(
            Clean(ProjectFiles.Read("Backend/data/fallback_hints.json")),
            Clean(ProjectFiles.Read("Assets/Resources/fallback_hints.json")));
    }

    [Fact]
    public void Uses_exact_hint_then_same_area_then_general()
    {
        var store = new FallbackHintStore([
            Hint("cave", 0, "cave 0"), Hint("cave", 2, "cave 2"), Hint("gate", 1, "gate 1")]);
        Assert.Equal("cave 2", store.Get(GameArea.Cave, 2));
        Assert.Equal("cave 2", store.Get(GameArea.Cave, 3));
        Assert.Equal("gate 1", store.Get(GameArea.Gate, 3));
        Assert.Equal(FallbackHintStore.GeneralHint, store.Get(GameArea.Jungle, 1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"hints\":null}")]
    [InlineData("{\"hints\":[null,{\"area\":\"cave\",\"awakening_level\":1,\"text\":\"\"}]}")]
    public void Broken_hint_file_gives_the_general_hint(string json)
    {
        FallbackHintStore store = FallbackHintStore.FromJson(json, Json.Read<FallbackHintFile>);
        Assert.Equal(FallbackHintStore.GeneralHint, store.Get(GameArea.Cave, 1));
    }
}
