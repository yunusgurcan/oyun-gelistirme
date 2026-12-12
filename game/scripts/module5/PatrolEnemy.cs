#nullable enable
using Godot;

public partial class PatrolEnemy : Area2D
{
    [Export] public float PatrolDistance { get; set; } = 24f;
    [Export] public float PatrolSpeed { get; set; } = 30f;

    public event System.Action? TouchedPlayer;
    private float _startX;
    private int _direction = 1;

    public override void _Ready()
    {
        _startX = Position.X;
        BodyEntered += body => { if (body is PlatformPlayer) TouchedPlayer?.Invoke(); };
    }

    public override void _PhysicsProcess(double delta)
    {
        Position += Vector2.Right * (_direction * PatrolSpeed * (float)delta);
        if (Mathf.Abs(Position.X - _startX) >= PatrolDistance) _direction *= -1;
    }

    public void Defeat() => QueueFree();
}
