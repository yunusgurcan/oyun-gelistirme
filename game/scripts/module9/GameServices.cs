#nullable enable
using Godot;
using System.Text.Json;

namespace Module9;

public sealed class SessionState
{
    public int Wave { get; private set; } = 1;
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public void Reset(int wave = 1) { Wave = Math.Max(1, wave); Score = 0; }
    public void AddScore(int amount) { Score = Math.Max(0, Score + amount); HighScore = Math.Max(HighScore, Score); }
    public void NextWave() => Wave++;
    public void Restore(int wave, int score, int highScore)
    {
        Wave = Math.Clamp(wave, 1, 99); Score = Math.Max(0, score); HighScore = Math.Max(score, highScore);
    }
}

public sealed class SessionSnapshot
{
    public int Version { get; set; } = 1;
    public int Wave { get; set; } = 1;
    public int Score { get; set; }
    public int HighScore { get; set; }
    public int Health { get; set; } = 80;
    public Dictionary<string, int> Inventory { get; set; } = new();
    public bool Valid => Version == 1 && Wave is >= 1 and <= 99 && Score is >= 0 and <= 1_000_000 && HighScore >= Score && Health is >= 1 and <= 10000 && Inventory != null && Inventory.Count <= 32 && Inventory.All(item => !string.IsNullOrWhiteSpace(item.Key) && item.Value is >= 1 and <= 999);
}

public sealed class SessionSaveManager(string? path = null)
{
    public string Path { get; } = path ?? ProjectSettings.GlobalizePath("user://module9_session.json");
    public void Save(SessionSnapshot snapshot)
    {
        if (!snapshot.Valid) throw new InvalidOperationException("Invalid session snapshot");
        string? directory = System.IO.Path.GetDirectoryName(Path);
        if (directory != null) System.IO.Directory.CreateDirectory(directory);
        System.IO.File.WriteAllText(Path, JsonSerializer.Serialize(snapshot, new JsonSerializerOptions { WriteIndented = true }));
    }
    public bool TryLoad(out SessionSnapshot? snapshot)
    {
        snapshot = null;
        try
        {
            if (!System.IO.File.Exists(Path)) return false;
            SessionSnapshot? parsed = JsonSerializer.Deserialize<SessionSnapshot>(System.IO.File.ReadAllText(Path));
            if (parsed?.Valid != true) return false;
            snapshot = parsed; return true;
        }
        catch (Exception exception) { GD.PushWarning($"Session load failed: {exception.Message}"); return false; }
    }
}

public sealed class SceneManager(SceneTree tree)
{
    public bool CanOpen(string path) => path.StartsWith("res://scenes/", StringComparison.Ordinal) && path.EndsWith(".tscn", StringComparison.Ordinal) && ResourceLoader.Exists(path);
    public bool Open(string path)
    {
        if (!CanOpen(path)) return false;
        tree.CallDeferred(SceneTree.MethodName.ChangeSceneToFile, path);
        return true;
    }
}

public sealed class AudioService(Node owner)
{
    private Module8Audio? _manager;
    private Module8Audio Get()
    {
        if (_manager != null) return _manager;
        _manager = new Module8Audio { Name = "SharedAudioManager" };
        owner.AddChild(_manager);
        _manager.Apply(Module8Settings.Load());
        return _manager;
    }
    public void BattleMusic() => Get().PlayBattle();
    public void MenuMusic() => Get().PlayMenu();
    public void Effect(string name, Vector2 at) => Get().PlayWorld(name, at);
}

public sealed class GameLogger
{
    private readonly Queue<string> _lines = new();
    public IReadOnlyCollection<string> Lines => _lines;
    public void Info(string message)
    {
        _lines.Enqueue($"{DateTime.UtcNow:O} INFO {message}");
        while (_lines.Count > 100) _lines.Dequeue();
        GD.Print($"[Module9] {message}");
    }
    public void Error(Exception exception)
    {
        _lines.Enqueue($"{DateTime.UtcNow:O} ERROR {exception}");
        while (_lines.Count > 100) _lines.Dequeue();
        GD.PushError($"[Module9] {exception}");
    }
    public string Report(string context) => $"Context: {context}\n" + string.Join("\n", _lines);
}

public partial class GameServices : Node
{
    public static GameServices Instance { get; private set; } = null!;
    public IEventBus Events { get; } = new EventBus();
    public SessionState Session { get; } = new();
    public SessionSaveManager Saves { get; } = new();
    public GameLogger Log { get; } = new();
    public SceneManager Scenes { get; private set; } = null!;
    public AudioService Audio { get; private set; } = null!;
    public override void _Ready()
    {
        Instance = this;
        Scenes = new SceneManager(GetTree());
        Audio = new AudioService(this);
        Log.Info("Service root ready");
    }
    public override void _ExitTree() { if (ReferenceEquals(Instance, this)) Instance = null!; }
}
