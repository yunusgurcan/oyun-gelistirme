#nullable enable
using Godot;

public partial class SpawnManager : Node
{
    [Export] public float BaseWaveSeconds { get; set; } = 15f;
    [Export] public int MaximumWaves { get; set; } = 3;

    public int Wave { get; private set; }
    public int LiveEnemies { get; private set; }
    public int Spawned { get; private set; }
    public int SpawnQuota => 3 + Wave * 2;
    public float SecondsRemaining => (float)(_waveTimer?.TimeLeft ?? 0);
    public event System.Action<int, Vector2>? SpawnRequested;
    public event System.Action<int>? WaveCompleted;

    private Timer _spawnTimer = null!;
    private Timer _waveTimer = null!;
    private readonly Vector2[] _points = [new(212, 152), new(254, 152), new(286, 152)];
    private readonly RandomNumberGenerator _random = new();
    private bool _timeExpired;

    public override void _Ready()
    {
        _random.Randomize();
        _spawnTimer = new Timer { Name = "SpawnTimer", OneShot = false };
        _waveTimer = new Timer { Name = "WaveTimer", OneShot = true };
        AddChild(_spawnTimer);
        AddChild(_waveTimer);
        _spawnTimer.Timeout += SpawnOne;
        _waveTimer.Timeout += () => { _timeExpired = true; CheckCompletion(); };
    }

    public void StartWave(int wave)
    {
        Wave = Mathf.Clamp(wave, 1, MaximumWaves);
        Spawned = 0;
        LiveEnemies = 0;
        _timeExpired = false;
        _spawnTimer.WaitTime = Mathf.Max(0.55f, 1.6f - Wave * 0.2f);
        _waveTimer.Start(BaseWaveSeconds + Wave * 2f);
        _spawnTimer.Start();
    }

    public void Stop()
    {
        _spawnTimer.Stop();
        _waveTimer.Stop();
    }

    public void ForceSpawn() => SpawnOne();

    public void NotifyDefeat()
    {
        LiveEnemies = Mathf.Max(0, LiveEnemies - 1);
        CheckCompletion();
    }

    private void SpawnOne()
    {
        if (Spawned >= SpawnQuota) { _spawnTimer.Stop(); return; }
        Vector2 location = _points[_random.RandiRange(0, _points.Length - 1)];
        Spawned++;
        LiveEnemies++;
        SpawnRequested?.Invoke(Mathf.Min(20, Wave + _random.RandiRange(0, 1)), location);
        if (Spawned >= SpawnQuota) _spawnTimer.Stop();
    }

    private void CheckCompletion()
    {
        if (!_timeExpired || Spawned < SpawnQuota || LiveEnemies > 0) return;
        _timeExpired = false;
        WaveCompleted?.Invoke(Wave);
    }
}
