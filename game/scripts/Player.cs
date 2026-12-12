using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed { get; set; } = 80.0f;

    private AnimatedSprite2D _sprite = null!;
    private string _facing = "down";

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _sprite.SpriteFrames = AnimationLibrary.Load(
            "res://assets/module3/character/explorer_sheet.png",
            "res://assets/module3/character/animations.json");
        _sprite.Play("idle_down");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        Velocity = direction * Speed;
        MoveAndSlide();

        if (direction != Vector2.Zero)
        {
            _facing = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y)
                ? (direction.X < 0 ? "left" : "right")
                : (direction.Y < 0 ? "up" : "down");
        }
        string animation = (direction == Vector2.Zero ? "idle_" : "walk_") + _facing;
        if (_sprite.Animation != animation)
            _sprite.Play(animation);

        Vector2 size = GetViewportRect().Size;
        Position = new Vector2(
            Mathf.Clamp(Position.X, 16.0f, size.X - 16.0f),
            Mathf.Clamp(Position.Y, 16.0f, size.Y - 16.0f)
        );
    }
}
