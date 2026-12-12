using Godot;

public partial class MovementLab : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 90f;
    [Export] public bool EightWay { get; set; } = true;
    [Export] public NodePath SpritePath { get; set; } = "AnimatedSprite2D";

    private AnimatedSprite2D _sprite = null!;
    private string _facing = "down";

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>(SpritePath);
        _sprite.SpriteFrames = AnimationLibrary.Load(
            "res://assets/module3/character/explorer_sheet.png",
            "res://assets/module3/character/animations.json");
        _sprite.Play("idle_down");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        if (!EightWay && direction != Vector2.Zero)
        {
            direction = Mathf.Abs(direction.X) >= Mathf.Abs(direction.Y)
                ? new Vector2(Mathf.Sign(direction.X), 0)
                : new Vector2(0, Mathf.Sign(direction.Y));
        }
        Velocity = direction.Normalized() * Speed;
        MoveAndSlide();
        if (direction != Vector2.Zero)
        {
            _facing = Mathf.Abs(direction.X) > Mathf.Abs(direction.Y)
                ? (direction.X < 0 ? "left" : "right")
                : (direction.Y < 0 ? "up" : "down");
        }
        string animation = (direction == Vector2.Zero ? "idle_" : "walk_") + _facing;
        if (_sprite.Animation != animation) _sprite.Play(animation);
        Position = new Vector2(Mathf.Clamp(Position.X, 16, 304), Mathf.Clamp(Position.Y, 16, 164));
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Tab)
        {
            EightWay = !EightWay;
            GetNode<Label>("../Mode").Text = EightWay ? "8 YÖN (TAB: 4 YÖN)" : "4 YÖN (TAB: 8 YÖN)";
        }
    }
}
