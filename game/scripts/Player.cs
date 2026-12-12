using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed { get; set; } = 80.0f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        Vector2 size = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 8.0f, size.X - 8.0f),
            Mathf.Clamp(Position.Y, 8.0f, size.Y - 8.0f)
        );
    }
}
