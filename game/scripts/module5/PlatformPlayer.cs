#nullable enable
using Godot;

public partial class PlatformPlayer : CharacterBody2D
{
    [Export] public float MaxSpeed { get; set; } = 110f;
    [Export] public float Acceleration { get; set; } = 750f;
    [Export] public float Gravity { get; set; } = 650f;
    [Export] public float JumpVelocity { get; set; } = -235f;
    [Export] public float CoyoteSeconds { get; set; } = 0.11f;
    [Export] public float BufferSeconds { get; set; } = 0.12f;
    [Export] public int MaxJumps { get; set; } = 2;

    public event System.Action? AttackRequested;
    public Vector2 AimDirection { get; private set; } = Vector2.Right;
    public int JumpCount => _jumpCount;
    public bool WasReady { get; private set; }

    private AnimatedSprite2D _sprite = null!;
    private Camera2D _camera = null!;
    private float _coyote;
    private float _buffer;
    private int _jumpCount;
    private bool _attacking;

    public override void _EnterTree()
    {
        AddToGroup("platform_player");
    }

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _camera = GetNode<Camera2D>("Camera2D");
        _sprite.SpriteFrames = AnimationLibrary.Load(
            "res://assets/module3/character/explorer_sheet.png",
            "res://assets/module3/character/animations.json");
        _sprite.AnimationFinished += OnAnimationFinished;
        _sprite.Play("idle_down");
        WasReady = true;
    }

    public override void _Process(double delta)
    {
        float targetZoom = Mathf.Abs(Velocity.X) > 85f ? 1.15f : 1.25f;
        float zoom = Mathf.Lerp(_camera.Zoom.X, targetZoom, Mathf.Min(1f, (float)delta * 4f));
        _camera.Zoom = new Vector2(zoom, zoom);
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        bool grounded = IsOnFloor();
        if (grounded)
        {
            _coyote = CoyoteSeconds;
            _jumpCount = 0;
        }
        else
        {
            _coyote = Mathf.Max(0, _coyote - dt);
            if (_coyote == 0 && _jumpCount == 0) _jumpCount = 1;
        }

        if (Input.IsActionJustPressed("platform_jump")) _buffer = BufferSeconds;
        else _buffer = Mathf.Max(0, _buffer - dt);

        float axis = Input.GetAxis("platform_left", "platform_right");
        Vector2 direction = new Vector2(axis, 0).Normalized();
        float blend = Mathf.Min(1f, Acceleration * dt / MaxSpeed);
        Velocity = new Vector2(
            Mathf.Lerp(Velocity.X, direction.X * MaxSpeed, blend),
            Velocity.Y + Gravity * dt);

        if (_buffer > 0 && (grounded || _coyote > 0 || _jumpCount < MaxJumps || IsOnWall()))
        {
            if (IsOnWall() && !grounded)
                Velocity = new Vector2(GetWallNormal().X * MaxSpeed * 1.4f, JumpVelocity);
            else
                Velocity = new Vector2(Velocity.X, JumpVelocity);
            _jumpCount++;
            _coyote = 0;
            _buffer = 0;
        }

        MoveAndSlide();
        if (axis != 0) _sprite.FlipH = axis < 0;
        if (Input.IsActionJustPressed("platform_attack"))
        {
            PlayAttack();
            AttackRequested?.Invoke();
        }
        if (!_attacking)
        {
            string animation = !IsOnFloor() ? "jump_down" : Mathf.Abs(Velocity.X) > 4 ? "walk_down" : "idle_down";
            if (_sprite.Animation != animation) _sprite.Play(animation);
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion)
        {
            Vector2 towardMouse = GetGlobalMousePosition() - GlobalPosition;
            if (towardMouse.LengthSquared() > 1) AimDirection = towardMouse.Normalized();
        }
    }

    public override void _ExitTree()
    {
        if (WasReady) _sprite.AnimationFinished -= OnAnimationFinished;
    }

    public void PlayAttack(string animation = "sword_down")
    {
        _attacking = true;
        _sprite.Play(animation);
    }

    private void OnAnimationFinished()
    {
        string animation = _sprite.Animation.ToString();
        if (animation is "sword_down" or "combo_down" or "ranged_down" or "magic_down") _attacking = false;
    }
}
