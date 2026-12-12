using Godot;

public partial class MovingPlatform : AnimatableBody2D
{
    [Export] public float Travel { get; set; } = 48f;
    [Export] public float Frequency { get; set; } = 1.2f;

    private Vector2 _origin;
    private float _time;

    public override void _Ready() => _origin = Position;

    public override void _PhysicsProcess(double delta)
    {
        _time += (float)delta;
        Position = _origin + Vector2.Right * Mathf.Sin(_time * Frequency) * Travel;
    }
}
