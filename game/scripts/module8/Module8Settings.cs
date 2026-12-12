#nullable enable
using Godot;
using System.Text.Json;

public sealed class Module8Settings
{
    public const int Version = 1;
    public int DataVersion { get; set; } = Version;
    public float Master { get; set; } = 0.8f;
    public float Music { get; set; } = 0.55f;
    public float Sfx { get; set; } = 0.8f;
    public bool Fullscreen { get; set; }
    public int Resolution { get; set; } = 1;
    public string Language { get; set; } = "tr";
    public bool HighContrast { get; set; }
    public bool ReducedMotion { get; set; }
    public bool RetroFilter { get; set; } = true;
    public Dictionary<string, long> Keys { get; set; } = new();

    public static readonly Dictionary<string, Key> Defaults = new()
    {
        ["move_up"] = Key.W, ["move_down"] = Key.S, ["move_left"] = Key.A, ["move_right"] = Key.D,
        ["attack"] = Key.Space, ["magic"] = Key.Q, ["interact"] = Key.E, ["journal"] = Key.J, ["restart"] = Key.R, ["new_seed"] = Key.N
    };

    public void Validate()
    {
        DataVersion = Version;
        Master = Mathf.Clamp(Master, 0, 1);
        Music = Mathf.Clamp(Music, 0, 1);
        Sfx = Mathf.Clamp(Sfx, 0, 1);
        Resolution = Mathf.Clamp(Resolution, 0, 2);
        Language = Language == "en" ? "en" : "tr";
        Keys ??= new();
        foreach (var entry in Defaults)
            if (!Keys.TryGetValue(entry.Key, out long value) || value <= 0 || !Enum.IsDefined(typeof(Key), (Key)value)) Keys[entry.Key] = (long)entry.Value;
        // Escape stays reserved for the pause menu and cannot be remapped.
        foreach (string action in Defaults.Keys)
            if (Keys[action] == (long)Key.Escape) Keys[action] = (long)Defaults[action];
    }

    public static Module8Settings Load(string? path = null)
    {
        path ??= ProjectSettings.GlobalizePath("user://module8_settings.json");
        try
        {
            if (System.IO.File.Exists(path))
            {
                var loaded = JsonSerializer.Deserialize<Module8Settings>(System.IO.File.ReadAllText(path));
                if (loaded != null && loaded.DataVersion == Version) { loaded.Validate(); return loaded; }
            }
        }
        catch (Exception exception) { GD.PushWarning($"Settings defaults used: {exception.Message}"); }
        var defaults = new Module8Settings(); defaults.Validate(); return defaults;
    }

    public void Save(string? path = null)
    {
        path ??= ProjectSettings.GlobalizePath("user://module8_settings.json");
        Validate();
        string? directory = System.IO.Path.GetDirectoryName(path);
        if (directory != null) System.IO.Directory.CreateDirectory(directory);
        System.IO.File.WriteAllText(path, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }

    public void ApplyInputMap()
    {
        Validate();
        foreach (var entry in Defaults)
        {
            if (!InputMap.HasAction(entry.Key)) InputMap.AddAction(entry.Key);
            InputMap.ActionEraseEvents(entry.Key);
            InputMap.ActionAddEvent(entry.Key, new InputEventKey { Keycode = (Key)Keys[entry.Key] });
        }
    }
}
