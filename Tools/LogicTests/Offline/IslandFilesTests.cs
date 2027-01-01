namespace LostExplorer.Tests;

/// <summary>
/// The names in the code must be the names in the model files, the Island scene and the scripts.
/// A wrong name would only show an error inside Unity.
/// </summary>
public class IslandFilesTests
{
    private const string Props = "Assets/Screens/RealisticTest/Imported/Lost_Explorer_Realistic/Props/";
    private const string Menu = "Assets/Scripts/World/Editor/IslandGameplayMenu.cs";

    private static void AssertPart(string model, string part)
    {
        string inFile = part.Substring("Real".Length);
        Assert.True(ModelNames.IsSame(part, inFile));
        // In an FBX file, a zero byte ends the name.
        Assert.Contains(inFile + "\0", ProjectFiles.Read(Props + model), StringComparison.Ordinal);
    }

    [Fact]
    public void The_models_have_the_parts()
    {
        AssertPart("RealSpiritCage.fbx", ModelNames.Bird);
        AssertPart("RealAncientGate.fbx", ModelNames.Portal);
        foreach (string part in ModelNames.Symbols.Values) AssertPart("RealSymbolStones.fbx", part);
        Assert.NotEmpty(ProjectFiles.Read(Props + "RealVineBridge.fbx"));
    }

    [Fact]
    public void Every_symbol_has_one_stone_with_its_own_name()
    {
        Assert.Equal(SymbolStones.Order.Order(), ModelNames.Symbols.Keys.Order());
        foreach ((string symbol, string part) in ModelNames.Symbols)
            Assert.EndsWith("_" + symbol, part, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("SpiritCage_Bird", "RealSpiritCage_Bird", true)]
    [InlineData("realspiritcage_bird ", "RealSpiritCage_Bird", true)]
    [InlineData("SpiritCage", "RealSpiritCage_Bird", false)]
    [InlineData("", "RealSpiritCage_Bird", false)]
    [InlineData(null, "RealSpiritCage_Bird", false)]
    public void A_part_is_found_with_and_without_Real(string name, string wanted, bool same) =>
        Assert.Equal(same, ModelNames.IsSame(name, wanted));

    [Theory]
    [InlineData("Spirit Cage")]
    [InlineData("Royal Key")]
    [InlineData("Shrine")]
    [InlineData("Symbol Stones")]
    [InlineData("Kings Crest")]
    [InlineData("Ancient Gate")]
    public void The_scene_has_the_objects_that_the_menu_looks_for(string name)
    {
        string scene = ProjectFiles.Read("Assets/Screens/Island/Scenes/Island.unity").Replace("\r", "");
        Assert.Contains("propertyPath: m_Name\n      value: " + name + "\n", scene);
        Assert.Contains("FindModel(scene, \"" + name + "\")", ProjectFiles.Read(Menu));
    }

    [Theory]
    [InlineData("AI/GuideController.cs", "ProgressManager progress;")]
    [InlineData("AI/GuideController.cs", "AIService ai;")]
    [InlineData("Puzzle/SymbolPuzzleController.cs", "ProgressManager progress;")]
    [InlineData("Puzzle/SymbolPuzzleController.cs", "string[] correctOrder ")]
    [InlineData("World/WorldController.cs", "GameObject spiritCage;")]
    [InlineData("World/WorldController.cs", "GameObject royalKey;")]
    [InlineData("World/WorldController.cs", "GameObject vineBridge;")]
    [InlineData("World/WorldController.cs", "GameObject shrine;")]
    [InlineData("World/WorldController.cs", "GameObject symbolStones;")]
    [InlineData("World/WorldController.cs", "GameObject kingsCrest;")]
    [InlineData("World/WorldController.cs", "GameObject ancientGate;")]
    public void The_menu_fills_fields_that_exist(string script, string field)
    {
        Assert.Contains("[SerializeField] private " + field, ProjectFiles.Read("Assets/Scripts/" + script));
        string name = field.TrimEnd(';', ' ').Split(' ')[1];
        Assert.Contains("\"" + name + "\"", ProjectFiles.Read(Menu));
    }
}
