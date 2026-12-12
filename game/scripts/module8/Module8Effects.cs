#nullable enable
using Godot;

public partial class Module8Effects : Node2D
{
    public bool ReducedMotion { get; set; }
    private readonly List<(Node Node, double Left)> _temporary = new();
    private Camera2D? _camera;
    private Sprite2D? _playerSprite;
    private ShaderMaterial? _flashMaterial;
    private Texture2D _pixel = null!;
    private readonly List<LightOccluder2D> _occluders = new();
    private CpuParticles2D? _fire;

    public override void _Ready()
    {
        _pixel = GD.Load<Texture2D>("res://assets/module8/ui/spark.png");
    }

    public void Attach(DungeonGame game)
    {
        foreach (LightOccluder2D old in _occluders) old.QueueFree();
        _occluders.Clear();
        _fire?.QueueFree();
        _camera = game.Player.GetChildren().OfType<Camera2D>().FirstOrDefault();
        _playerSprite = game.Player.GetChildren().OfType<Sprite2D>().FirstOrDefault();
        _flashMaterial = new ShaderMaterial { Shader = GD.Load<Shader>("res://assets/module8/shaders/damage_flash.gdshader") };
        if (_playerSprite != null) _playerSprite.Material = _flashMaterial;
        var light = new PointLight2D { Name = "ExplorerLight", Texture = LightTexture(), TextureScale = 2.2f, Energy = 0.65f, Color = new Color("f5d895"), ShadowEnabled = true };
        game.Player.AddChild(light);
        Sprite2D? bossSprite = game.Enemies.FirstOrDefault(enemy => enemy.Kind == EnemyKind.Boss)?.GetChildren().OfType<Sprite2D>().FirstOrDefault();
        if (bossSprite != null) bossSprite.Material = new ShaderMaterial { Shader = GD.Load<Shader>("res://assets/module8/shaders/pixel_outline.gdshader") };
        DungeonEnemy? boss = game.Enemies.FirstOrDefault(enemy => enemy.Kind == EnemyKind.Boss);
        if (boss != null)
        {
            _fire = new CpuParticles2D { Name = "BossFire", Position = boss.GlobalPosition + new Vector2(0, -12), Texture = _pixel,
                Color = new Color("f3a65c"), Amount = 10, Lifetime = 0.7, Emitting = true, Direction = Vector2.Up,
                Spread = 24, InitialVelocityMin = 12, InitialVelocityMax = 25, Gravity = new Vector2(0, -8),
                ScaleAmountMin = 0.18f, ScaleAmountMax = 0.42f };
            AddChild(_fire);
        }
        // A few occluders at the boss room demonstrate 2D light shadows.
        Rect2I bossRoom = game.Map.Rooms[^1];
        for (int i = 0; i < 4; i++)
        {
            Vector2 at = i switch { 0 => game.Map.World(new Vector2I(bossRoom.Position.X - 1, bossRoom.Position.Y)), 1 => game.Map.World(new Vector2I(bossRoom.End.X, bossRoom.Position.Y)), 2 => game.Map.World(new Vector2I(bossRoom.Position.X, bossRoom.Position.Y - 1)), _ => game.Map.World(new Vector2I(bossRoom.Position.X, bossRoom.End.Y)) };
            var polygon = new OccluderPolygon2D { Polygon = new[] { new Vector2(-8, -8), new Vector2(8, -8), new Vector2(8, 8), new Vector2(-8, 8) } };
            var occluder = new LightOccluder2D { Position = at, Occluder = polygon };
            AddChild(occluder); _occluders.Add(occluder);
        }
    }

    private static Texture2D LightTexture()
    {
        var image = Image.CreateEmpty(64, 64, false, Image.Format.Rgba8);
        for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++)
        {
            float distance = new Vector2(x - 31.5f, y - 31.5f).Length() / 31.5f;
            image.SetPixel(x, y, new Color(1, 1, 1, Mathf.Pow(Mathf.Max(0, 1 - distance), 1.5f)));
        }
        return ImageTexture.CreateFromImage(image);
    }

    public void PlayerHurt(Vector2 at, int damage)
    {
        Burst(at, new Color("ef6c78"), 17, 0.36f);
        DamageNumber(at + new Vector2(0, -14), $"-{damage}", new Color("ffd1c6"));
        if (_flashMaterial != null)
        {
            _flashMaterial.SetShaderParameter("flash", 1f);
            CreateTween().TweenMethod(Callable.From<float>(value => _flashMaterial.SetShaderParameter("flash", value)), 1f, 0f, 0.22f);
        }
        if (!ReducedMotion && _camera != null)
        {
            _camera.Offset = new Vector2(3, -2);
            CreateTween().TweenProperty(_camera, "offset", Vector2.Zero, 0.2f);
            Engine.TimeScale = 0.22;
            GetTree().CreateTimer(0.055, true, false, true).Timeout += () => Engine.TimeScale = 1;
        }
    }

    public void EnemyHurt(Vector2 at)
    {
        Burst(at, new Color("ffb481"), 9, 0.22f);
        if (!ReducedMotion && _camera != null)
        {
            _camera.Offset = new Vector2(-2, 1);
            CreateTween().TweenProperty(_camera, "offset", Vector2.Zero, 0.13f);
        }
    }

    public void Death(Vector2 at, bool boss)
    {
        Burst(at, boss ? new Color("e96991") : new Color("a2afb5"), boss ? 55 : 22, boss ? 0.8f : 0.42f);
        Smoke(at);
        if (boss) { if (_fire != null) _fire.Emitting = false; GpuExplosion(at); }
    }

    public void Collect(Vector2 at)
    {
        Burst(at, new Color("efd079"), 12, 0.36f);
        DamageNumber(at + new Vector2(0, -8), "+5", new Color("efd079"));
    }

    public void Magic(Vector2 at) => Burst(at, new Color("75d5d4"), 16, 0.45f);

    private void Smoke(Vector2 at)
    {
        var smoke = new CpuParticles2D { Position = at, Texture = _pixel, Color = new Color("859199"), Amount = 12,
            Lifetime = 0.8, OneShot = true, Explosiveness = 0.8f, Emitting = true, Direction = Vector2.Up,
            Spread = 45, InitialVelocityMin = 10, InitialVelocityMax = 32, Gravity = new Vector2(0, -10),
            ScaleAmountMin = 0.35f, ScaleAmountMax = 0.75f };
        AddChild(smoke); _temporary.Add((smoke, 1.05));
    }

    private void Burst(Vector2 at, Color color, int amount, float lifetime)
    {
        var particles = new CpuParticles2D
        {
            Position = at, Texture = _pixel, Color = color, Amount = amount, Lifetime = lifetime,
            OneShot = true, Explosiveness = 1f, Emitting = true, Spread = 180,
            InitialVelocityMin = 35, InitialVelocityMax = 85, Gravity = new Vector2(0, 45),
            ScaleAmountMin = 0.22f, ScaleAmountMax = 0.45f, LocalCoords = false
        };
        AddChild(particles);
        _temporary.Add((particles, lifetime + 0.2));
    }

    private void GpuExplosion(Vector2 at)
    {
        var material = new ParticleProcessMaterial { EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Point, InitialVelocityMin = 45, InitialVelocityMax = 105, Gravity = new Vector3(0, 50, 0) };
        var particles = new GpuParticles2D { Position = at, Texture = _pixel, ProcessMaterial = material, Amount = 28, Lifetime = 0.65, OneShot = true, Explosiveness = 1, Emitting = true };
        AddChild(particles);
        _temporary.Add((particles, 0.95));
    }

    private void DamageNumber(Vector2 at, string value, Color color)
    {
        var label = new Label { Text = value, Position = at, Modulate = color, ZIndex = 50 };
        label.AddThemeFontSizeOverride("font_size", 10);
        AddChild(label);
        var tween = CreateTween().SetParallel(true);
        tween.TweenProperty(label, "position", at + new Vector2(0, -23), 0.55f);
        tween.TweenProperty(label, "modulate:a", 0f, 0.55f);
        _temporary.Add((label, 0.6));
    }

    public override void _Process(double delta)
    {
        for (int i = _temporary.Count - 1; i >= 0; i--)
        {
            var item = _temporary[i];
            item.Left -= delta;
            if (item.Left <= 0) { item.Node.QueueFree(); _temporary.RemoveAt(i); }
            else _temporary[i] = item;
        }
    }

    public override void _ExitTree() => Engine.TimeScale = 1;
}
