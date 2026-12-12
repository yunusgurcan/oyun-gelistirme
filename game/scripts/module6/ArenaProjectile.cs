#nullable enable
using Godot;

public partial class ArenaProjectile : Area2D
{
    [Export] public float Speed { get; set; } = 190f;
    [Export] public float Lifetime { get; set; } = 2.2f;
    [Export] public float TurnRate { get; set; } = 4.0f;

    public Vector2 Direction { get; set; } = Vector2.Right;
    public DamageInfo Hit { get; set; }
    public Node2D? Target { get; set; }
    public bool Homing { get; set; }
    private float _elapsed;

    public override void _Ready() => AreaEntered += OnAreaEntered;

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        _elapsed += dt;
        if (_elapsed >= Lifetime) { QueueFree(); return; }
        if (Homing && IsInstanceValid(Target) && Target is not null)
        {
            Vector2 toward = (Target.GlobalPosition - GlobalPosition).Normalized();
            Direction = Direction.Lerp(toward, Mathf.Min(1, TurnRate * dt)).Normalized();
        }
        Position += Direction * Speed * dt;
        Rotation = Direction.Angle();
    }

    private void OnAreaEntered(Area2D area)
    {
        if (area is Hurtbox hurtbox)
        {
            hurtbox.Apply(Hit);
            QueueFree();
        }
    }
}
