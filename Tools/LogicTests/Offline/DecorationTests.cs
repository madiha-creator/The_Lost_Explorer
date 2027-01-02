using System.Text.RegularExpressions;
using LostExplorer.EditorTools;

namespace LostExplorer.Tests;

/// <summary>Where the jungle stands, how much of it there is, and its materials.</summary>
public class DecorationTests
{
    private const string Imported = "Assets/Screens/RealisticTest/Imported/Lost_Explorer_Realistic/";
    private const string Gallery = "Assets/Screens/RealisticTest/MaterialsGallery/";

    private static readonly IReadOnlyList<DecorationItem> Plan = DecorationPlanner.Plan();

    private static string Describe(DecorationItem item) => $"{item.Kind} at ({item.X:0.0}, {item.Z:0.0})";

    private static float Distance(DecorationItem a, DecorationItem b) =>
        DecorationRules.Length(a.X - b.X, a.Z - b.Z);

    [Theory]
    [InlineData(DecorationKind.Grass, 150)]
    [InlineData(DecorationKind.Flowers, 40)]
    [InlineData(DecorationKind.Fern, 25)]
    [InlineData(DecorationKind.Bush, 14)]
    [InlineData(DecorationKind.Rock, 10)]
    [InlineData(DecorationKind.Palm, 7)]
    [InlineData(DecorationKind.Pine, 3)]
    [InlineData(DecorationKind.Log, 2)]
    public void The_plan_has_the_right_count(DecorationKind kind, int count) =>
        Assert.Equal(count, Plan.Count(item => item.Kind == kind));

    [Fact]
    public void All_decoration_together_is_under_the_triangle_limit()
    {
        int path = DecorationPath.Triangles(DecorationPath.Edges()).Length / 3;
        int all = DecorationRules.CountTriangles(Plan) + path;
        Assert.InRange(all, 1, DecorationRules.MaxTriangles - 1);
        Assert.Equal(120000, DecorationRules.MaxTriangles);
    }

    // These numbers are written again here, so a wrong change in the rules fails.
    [Theory]
    [InlineData("Start", 0f, -6f, 3f)]
    [InlineData("Spirit Cage", 8f, 8f, 3f)]
    [InlineData("Shrine", -13f, 12f, 3f)]
    [InlineData("Symbol Stones", -8f, 2f, 3f)]
    [InlineData("Stone at the left", -9.8f, 2.5f, 3f)]
    [InlineData("Stone at the right", -6.2f, 1.5f, 3f)]
    [InlineData("Royal Key", 3f, 10f, 3f)]
    [InlineData("Kings Crest", -3f, 14f, 3f)]
    [InlineData("Bridge, left end", -9.2f, 11.3f, 3f)]
    [InlineData("Bridge, middle", -6.1f, 10.7f, 3f)]
    [InlineData("Bridge, right end", -3f, 10.1f, 3f)]
    [InlineData("Guardian", 0f, 14f, 6f)]
    [InlineData("Gate", 0f, 20f, 3f)]
    [InlineData("Gate, left side", -4.7f, 20f, 3f)]
    [InlineData("Gate, right side", 4.7f, 20f, 3f)]
    public void Nothing_stands_near_a_game_object(string place, float x, float z, float metres)
    {
        foreach (DecorationItem item in Plan)
        {
            float edge = DecorationRules.Length(item.X - x, item.Z - z) - item.Radius;
            Assert.True(edge >= metres - 0.001f, $"{Describe(item)} is {edge:0.0} metres from {place}");
        }
        Assert.False(DecorationRules.IsFree(x, z, 0.1f));
    }

    [Fact]
    public void Nothing_stands_on_the_path_or_in_the_old_scenery()
    {
        foreach (DecorationItem item in Plan)
        {
            Assert.True(DecorationRules.IsFree(item.X, item.Z, item.Radius), Describe(item));
            foreach (GroundPoint edge in DecorationPath.Edges())
                Assert.True(DecorationRules.Length(item.X - edge.X, item.Z - edge.Z) >= item.Radius, Describe(item));
        }
    }

    [Theory]
    [InlineData(17.1f, 0f, true)]
    [InlineData(-17.1f, 0f, true)]
    [InlineData(0f, 22.1f, true)]
    [InlineData(17f, 22f, false)]
    [InlineData(0f, 0f, false)]
    [InlineData(-16f, -20f, false)]
    public void Tall_trees_have_their_own_places(float x, float z, bool allowed) =>
        Assert.Equal(allowed, DecorationRules.IsTreePlace(x, z));

    [Fact]
    public void Every_tree_is_in_a_tree_place_and_never_hides_the_player()
    {
        DecorationItem[] trees = Plan.Where(item => DecorationRules.Model(item.Kind).IsTree).ToArray();
        Assert.Equal(10, trees.Length);
        foreach (DecorationItem tree in trees)
        {
            Assert.True(DecorationRules.IsTreePlace(tree.X, tree.Z), Describe(tree));
            Assert.False(DecorationRules.CanHidePlayer(tree), Describe(tree));
        }
        Assert.True(DecorationRules.CanHidePlayer(new DecorationItem(DecorationKind.Pine, 18f, 0f, 1f, 0f)));
    }

    [Fact]
    public void The_logs_are_near_the_edges() =>
        Assert.All(Plan.Where(item => item.Kind == DecorationKind.Log),
            log => Assert.True(Math.Abs(log.X) >= 17f, Describe(log)));

    [Fact]
    public void Small_plants_grow_in_groups()
    {
        foreach (DecorationItem item in Plan.Where(item => DecorationRules.Model(item.Kind).IsSmallPlant))
            Assert.True(Plan.Any(other => !other.Equals(item) && other.Kind == item.Kind && Distance(item, other) < 3.5f),
                Describe(item) + " stands alone");
    }

    [Fact]
    public void One_plant_does_not_stand_inside_another()
    {
        for (int i = 0; i < Plan.Count; i++)
            for (int j = 0; j < i; j++)
                Assert.True(Distance(Plan[i], Plan[j]) >= (Plan[i].Radius + Plan[j].Radius) * 0.59f,
                    Describe(Plan[i]) + " is inside " + Describe(Plan[j]));
    }

    [Fact]
    public void The_same_seed_makes_the_same_island_with_different_sizes_and_rotations()
    {
        Assert.Equal(Plan, DecorationPlanner.Plan());
        Assert.NotEqual(Plan, DecorationPlanner.Plan(1));
        foreach (IGrouping<DecorationKind, DecorationItem> kind in Plan.GroupBy(item => item.Kind))
        {
            DecorationModel model = DecorationRules.Model(kind.Key);
            Assert.All(kind, item => Assert.InRange(item.Size, model.MinSize, model.MaxSize));
            Assert.Equal(kind.Count(), kind.Select(item => item.Turn).Distinct().Count());
            Assert.True(kind.Select(item => item.Size).Distinct().Count() > 1);
        }
    }

    [Fact]
    public void The_path_visits_the_places_in_the_order_of_the_game()
    {
        (float X, float Z)[] stops = [(0, -6), (8, 8), (-6, 10.7f), (-13, 12), (-8, 2), (0, 14), (0, 20)];
        int from = 0;
        foreach ((float x, float z) in stops)
        {
            int next = Enumerable.Range(from, DecorationPath.Middle.Count - from).First(i =>
                DecorationRules.Length(DecorationPath.Middle[i].X - x, DecorationPath.Middle[i].Z - z) < 0.3f);
            Assert.True(next >= from);
            from = next;
        }
    }

    [Fact]
    public void The_path_is_about_2_metres_wide_has_uneven_edges_and_looks_up()
    {
        GroundPoint[] edges = DecorationPath.Edges();
        List<float> widths = [];
        for (int i = 8; i < edges.Length - 8; i += 2) // Both ends are narrower.
            widths.Add(DecorationRules.Length(edges[i].X - edges[i + 1].X, edges[i].Z - edges[i + 1].Z));
        Assert.InRange(widths.Average(), 1.8f, 2.2f);
        Assert.InRange(widths.Min(), 1.4f, 1.9f);
        Assert.InRange(widths.Max(), 2.1f, 2.6f);

        int[] triangles = DecorationPath.Triangles(edges);
        for (int i = 0; i < triangles.Length; i += 3)
            Assert.True(DecorationPath.UpSide(edges[triangles[i]], edges[triangles[i + 1]], edges[triangles[i + 2]]) >= 0f);
        Assert.InRange(DecorationPath.Height, 0.01f, 0.05f);
    }

    [Fact]
    public void The_path_does_not_go_through_the_old_scenery()
    {
        foreach (GroundPlace scenery in DecorationRules.Scenery)
            foreach (GroundPoint edge in DecorationPath.Edges())
                Assert.True(scenery.DistanceTo(edge.X, edge.Z) > 0f, $"({edge.X:0.0}, {edge.Z:0.0}) {scenery.Name}");
    }

    // The middle of each symbol in RealSymbolStones.fbx, in Unity directions, and the size in Island.unity.
    [Theory]
    [InlineData("sun", 0.99f)]
    [InlineData("leaf", 0.33f)]
    [InlineData("moon", -0.31f)]
    [InlineData("mountain", -0.99f)]
    public void The_turned_stones_look_at_the_camera_and_still_work(string symbol, float middle)
    {
        const float size = 1.8276f, front = 0.125f;
        (string Symbol, float X)[] all = [("sun", 0.99f), ("leaf", 0.33f), ("moon", -0.31f), ("mountain", -0.99f)];

        (float X, float Z) Place(float x, float z, float turn)
        {
            DecorationRules.Turn(x * size, z * size, turn, out float turnedX, out float turnedZ);
            return (-8f + turnedX, 2f + turnedZ);
        }

        // The camera looks to higher z, so the front must be at lower z than the back.
        Assert.True(Place(middle, front, DecorationRules.OldStonesTurn).Z > Place(middle, 0f, 15f).Z);
        Assert.True(Place(middle, front, DecorationRules.NewStonesTurn).Z < Place(middle, 0f, 195f).Z);

        WorldPlace[] places = all.Select(stone =>
        {
            (float x, float z) = Place(stone.X, front, DecorationRules.NewStonesTurn);
            return new WorldPlace(WorldTarget.SymbolStone, stone.Symbol, x - 0.28f, x + 0.28f, z - 0.1f, z + 0.1f);
        }).ToArray();
        foreach (float metres in new[] { 0.8f, 1.5f })
        {
            (float x, float z) = Place(middle, front + metres / size, DecorationRules.NewStonesTurn);
            Assert.Equal(symbol, WorldPlace.Nearest(places, x, z, 2f, _ => true).Symbol);
        }
    }

    [Theory]
    [InlineData("fern", true)]
    [InlineData("fern_asleep", true)]
    [InlineData("grass", true)]
    [InlineData("grass_asleep", true)]
    [InlineData("flowers", true)]
    [InlineData("ivy", false)]
    [InlineData("ivy_asleep", false)]
    [InlineData("portal", false)]
    [InlineData("leaves", false)]
    [InlineData("palm", false)]
    [InlineData("palm_asleep", false)]
    [InlineData("pine", false)]
    [InlineData("pine_asleep", false)]
    public void The_leaf_materials_show_both_sides(string name, bool instancing)
    {
        string material = ProjectFiles.Read(Gallery + name + ".mat");
        Assert.Contains("- _Cull: 0", material);
        if (instancing) Assert.Contains("m_EnableInstancingVariants: 1", material);
    }

    [Fact]
    public void The_ground_repeats_20_times()
    {
        string material = ProjectFiles.Read(Gallery + "grassground.mat");
        Assert.Matches(@"- _BaseMap:\s+m_Texture: [^\n]+\n\s+m_Scale: \{x: 20, y: 20\}", material);
        string texture = Regex.Match(material, @"- _BaseMap:\s+m_Texture: \{fileID: \d+, guid: (\w+)").Groups[1].Value;
        foreach (string name in new[] { "grassground", "soil" })
        {
            string import = ProjectFiles.Read(Imported + "Textures/" + name + ".jpg.meta");
            if (name == "grassground") Assert.Contains("guid: " + texture, import);
            Assert.Contains("wrapU: 0", import); // 0 is Repeat.
            Assert.Contains("wrapV: 0", import);
        }
    }

    [Fact]
    public void The_models_exist_and_have_no_colliders()
    {
        foreach (DecorationModel model in DecorationRules.Models)
        {
            string file = Imported + "Nature/Awake/" + model.File + ".fbx";
            Assert.NotEmpty(ProjectFiles.Read(file));
            Assert.Contains("addColliders: 0", ProjectFiles.Read(file + ".meta"));
        }
    }
}
