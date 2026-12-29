using System.Text.Json;

namespace LostExplorer.Tests;

/// <summary>Takes the place of Unity's JsonUtility, which only runs inside Unity.</summary>
public static class Json
{
    private static readonly JsonSerializerOptions Options = new() { IncludeFields = true };

    public static string Write(object value) => JsonSerializer.Serialize(value, Options);

    public static T Read<T>(string json) => JsonSerializer.Deserialize<T>(json, Options);
}
