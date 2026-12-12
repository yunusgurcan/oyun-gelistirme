#nullable enable
using Godot;

public partial class Module8Audio : Node
{
    private const string Root = "res://assets/module8/audio/";
    private AudioStreamPlayer _menu = null!;
    private AudioStreamPlayer _battle = null!;
    private AudioStreamPlayer _ui = null!;
    private readonly Dictionary<string, AudioStream> _effects = new();
    private Tween? _musicTween;
    private Module8Settings _settings = null!;

    public override void _Ready()
    {
        EnsureBus("Music"); EnsureBus("SFX");
        _menu = MusicPlayer("menu_loop.wav");
        _battle = MusicPlayer("battle_loop.wav");
        _ui = new AudioStreamPlayer { Bus = "SFX" }; AddChild(_ui);
        foreach (string name in new[] { "hit", "collect", "quest", "death", "ui", "boss" })
            _effects[name] = GD.Load<AudioStream>(Root + name + ".wav");
    }

    private static void EnsureBus(string name)
    {
        if (AudioServer.GetBusIndex(name) >= 0) return;
        int index = AudioServer.BusCount;
        AudioServer.AddBus(index);
        AudioServer.SetBusName(index, name);
        AudioServer.SetBusSend(index, "Master");
    }

    private AudioStreamPlayer MusicPlayer(string file)
    {
        var stream = GD.Load<AudioStreamWav>(Root + file);
        stream.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        var player = new AudioStreamPlayer { Stream = stream, Bus = "Music", VolumeDb = -60 };
        AddChild(player);
        return player;
    }

    public void Apply(Module8Settings settings)
    {
        _settings = settings;
        SetVolume("Master", settings.Master);
        SetVolume("Music", settings.Music);
        SetVolume("SFX", settings.Sfx);
    }

    private static void SetVolume(string bus, float amount)
    {
        int index = AudioServer.GetBusIndex(bus);
        if (index < 0) return;
        AudioServer.SetBusMute(index, amount <= 0.001f);
        AudioServer.SetBusVolumeDb(index, Mathf.LinearToDb(Mathf.Max(amount, 0.001f)));
    }

    public void PlayMenu() => Transition(_menu, _battle);
    public void PlayBattle() => Transition(_battle, _menu);
    private void Transition(AudioStreamPlayer incoming, AudioStreamPlayer outgoing)
    {
        _musicTween?.Kill();
        if (!incoming.Playing) incoming.Play();
        _musicTween = CreateTween().SetParallel(true);
        _musicTween.TweenProperty(incoming, "volume_db", 0f, 0.7f);
        _musicTween.TweenProperty(outgoing, "volume_db", -60f, 0.7f);
        _musicTween.Finished += () => { if (outgoing.Playing) outgoing.Stop(); };
    }

    public void PlayUi(string name = "ui")
    {
        if (!_effects.TryGetValue(name, out AudioStream? stream)) return;
        _ui.Stream = stream; _ui.Play();
    }

    public void PlayWorld(string name, Vector2 position)
    {
        if (!_effects.TryGetValue(name, out AudioStream? stream)) return;
        var sound = new AudioStreamPlayer2D { Stream = stream, Bus = "SFX", GlobalPosition = position, MaxDistance = 190 };
        AddChild(sound);
        sound.Play();
        sound.Finished += sound.QueueFree;
    }

    public override void _ExitTree()
    {
        _musicTween?.Kill();
        _menu?.Stop(); _battle?.Stop(); _ui?.Stop();
        foreach (AudioStreamPlayer2D world in GetChildren().OfType<AudioStreamPlayer2D>()) world.Stop();
        _effects.Clear();
    }
}
