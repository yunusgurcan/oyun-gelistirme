#nullable enable
using Godot;

public partial class AttackHitbox : Area2D
{
    public DamageInfo Hit { get; set; }
    public float Lifetime { get; set; } = 0.12f;
    public float RepeatSeconds { get; set; } = -1f;
    private readonly Dictionary<ulong, float> _lastHit = new();
    private float _elapsed;

    public override void _Ready() => AreaEntered += TryHit;

    public override void _PhysicsProcess(double delta)
    {
        _elapsed += (float)delta;
        if (Lifetime > 0 && _elapsed >= Lifetime) { QueueFree(); return; }
        if (RepeatSeconds < 0) return;
        foreach (Area2D area in GetOverlappingAreas()) TryHit(area);
    }

    private void TryHit(Area2D area)
    {
        if (area is not Hurtbox hurtbox) return;
        ulong id = area.GetInstanceId();
        if (_lastHit.TryGetValue(id, out float last) && (RepeatSeconds < 0 || _elapsed - last < RepeatSeconds)) return;
        if (hurtbox.Apply(Hit) > 0) _lastHit[id] = _elapsed;
    }
}
