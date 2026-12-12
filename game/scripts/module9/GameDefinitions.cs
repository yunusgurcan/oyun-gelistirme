#nullable enable
using Godot;
using System.Text.Json;

namespace Module9;

public sealed class JsonBalance
{
    public int Version { get; set; } = 1;
    public int StartingWave { get; set; } = 1;
    public int EnemiesPerWave { get; set; } = 4;
    public float SpawnInterval { get; set; } = 1.1f;
    public int MaximumEnemies { get; set; } = 24;
    public bool Valid => Version == 1 && StartingWave is >= 1 and <= 99 && EnemiesPerWave is >= 1 and <= 64 && SpawnInterval is >= 0.1f and <= 20 && MaximumEnemies is >= 1 and <= 128;

    public static JsonBalance Load(string path)
    {
        try
        {
            string json = FileAccess.GetFileAsString(path);
            JsonBalance? value = JsonSerializer.Deserialize<JsonBalance>(json);
            if (value?.Valid == true) return value;
        }
        catch (Exception exception) { GD.PushWarning($"Balance JSON: {exception.Message}"); }
        throw new InvalidOperationException($"Invalid balance data: {path}");
    }
}

public static class DefinitionLoader
{
    public static T Require<T>(string path, Func<T, bool> valid) where T : Resource
    {
        T resource = GD.Load<T>(path) ?? throw new InvalidOperationException($"Missing resource: {path}");
        if (!valid(resource)) throw new InvalidOperationException($"Invalid resource: {path}");
        return resource;
    }
}
