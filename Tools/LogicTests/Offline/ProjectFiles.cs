namespace LostExplorer.Tests;

public static class ProjectFiles
{
    public static string Read(string path) => File.ReadAllText(Path.Combine(Root(), path));

    public static string[] Names(string folder, string pattern) =>
        Directory.GetFiles(Path.Combine(Root(), folder), pattern).Select(Path.GetFileName).ToArray();

    public static FallbackHintStore SavedHints() =>
        FallbackHintStore.FromJson(Read("Assets/Resources/fallback_hints.json"), Json.Read<FallbackHintFile>);

    private static string Root()
    {
        string folder = AppContext.BaseDirectory;
        while (!Directory.Exists(Path.Combine(folder, "Assets"))) folder = Directory.GetParent(folder).FullName;
        return folder;
    }
}
