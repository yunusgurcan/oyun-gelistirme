using Godot;

public partial class PlatformLevel : Node2D
{
    [Export] public NodePath PlayerPath { get; set; } = "Player";
    [Export] public NodePath TerrainPath { get; set; } = "Terrain";
    [Export] public int RequiredStars { get; set; } = 3;

    public int Score { get; private set; }
    public int Health { get; private set; } = 3;
    public bool Finished { get; private set; }
    public bool Won { get; private set; }
    public int TileCount => _terrain.GetUsedCells().Count;

    private PlatformPlayer _player = null!;
    private TileMapLayer _terrain = null!;
    private Label _hud = null!;
    private PatrolEnemy _enemy = null!;
    private float _invulnerability;
    private string _notice = "3 yıldız topla ve kapıya ulaş";

    public override void _EnterTree()
    {
        ConfigureInput();
    }

    public override void _Ready()
    {
        _player = GetNode<PlatformPlayer>(PlayerPath);
        _terrain = GetNode<TileMapLayer>(TerrainPath);
        _hud = GetNode<Label>("Hud/Status");
        _player.AttackRequested += OnAttack;
        BuildTiles();
        BuildParallax();
        BuildObjects();
        UpdateHud();
    }

    public override void _Process(double delta)
    {
        _invulnerability = Mathf.Max(0, _invulnerability - (float)delta);
        if (!Finished && _player.GlobalPosition.Y > 215)
        {
            TakeHit();
            _player.GlobalPosition = new Vector2(32, 120);
            _player.Velocity = Vector2.Zero;
        }
    }

    public override void _ExitTree()
    {
        if (_player is not null) _player.AttackRequested -= OnAttack;
    }

    public void AddStar()
    {
        if (Finished) return;
        Score++;
        _notice = $"Yıldız toplandı! {Score}/{RequiredStars}";
        UpdateHud();
    }

    public void TakeHit()
    {
        if (Finished || _invulnerability > 0) return;
        Health--;
        _invulnerability = 1.0f;
        _notice = "Hasar aldın!";
        UpdateHud();
        if (Health <= 0) Finish(false, "Can bitti");
    }

    public void ReachExit()
    {
        if (Finished) return;
        if (Score < RequiredStars)
        {
            _notice = $"Kapı için {RequiredStars - Score} yıldız daha gerekli";
            UpdateHud();
            return;
        }
        Finish(true, "Bölüm tamamlandı");
    }

    private void Finish(bool won, string message)
    {
        Finished = true;
        Won = won;
        PlatformRunState.Won = won;
        PlatformRunState.Score = Score;
        PlatformRunState.Message = message;
        CallDeferred(nameof(OpenResult));
    }

    private void OpenResult() => GetTree().ChangeSceneToFile("res://scenes/platform_result.tscn");

    private void OnAttack()
    {
        if (!IsInstanceValid(_enemy) || Finished) return;
        if (_player.GlobalPosition.DistanceTo(_enemy.GlobalPosition) <= 30f)
        {
            _enemy.Defeat();
            _notice = "Drone yenildi";
            UpdateHud();
        }
    }

    private void UpdateHud()
    {
        _hud.Text = $"CAN {Health}  YILDIZ {Score}/{RequiredStars}  |  {_notice}\nA/D veya ok: hareket  SPACE: zıpla  K / fare: saldır";
    }

    private static void ConfigureInput()
    {
        AddAction("platform_left", Key.A, Key.Left, JoyAxis.LeftX, -1);
        AddAction("platform_right", Key.D, Key.Right, JoyAxis.LeftX, 1);
        AddAction("platform_jump", Key.Space, Key.Up, null, 0, JoyButton.A);
        AddAction("platform_attack", Key.K, Key.None, null, 0, JoyButton.X, true);
    }

    private static void AddAction(string action, Key first, Key second, JoyAxis? axis, float axisValue, JoyButton? button = null, bool mouse = false)
    {
        if (InputMap.HasAction(action)) return;
        InputMap.AddAction(action);
        InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = first });
        if (second != Key.None) InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = second });
        if (axis is not null) InputMap.ActionAddEvent(action, new InputEventJoypadMotion { Axis = axis.Value, AxisValue = axisValue });
        if (button is not null) InputMap.ActionAddEvent(action, new InputEventJoypadButton { ButtonIndex = button.Value });
        if (mouse) InputMap.ActionAddEvent(action, new InputEventMouseButton { ButtonIndex = MouseButton.Left });
    }

    private void BuildTiles()
    {
        var tileSet = new TileSet { TileSize = new Vector2I(16, 16) };
        tileSet.AddPhysicsLayer();
        tileSet.SetPhysicsLayerCollisionLayer(0, 1);
        tileSet.SetPhysicsLayerCollisionMask(0, 2);
        var source = new TileSetAtlasSource
        {
            Texture = GD.Load<Texture2D>("res://assets/module3/tiles/world_tileset.png"),
            TextureRegionSize = new Vector2I(16, 16)
        };
        for (int y = 0; y < 4; y++)
        for (int x = 0; x < 4; x++) source.CreateTile(new Vector2I(x, y));
        tileSet.AddSource(source, 0);
        foreach (Vector2I cell in new[] { new Vector2I(0, 0), new Vector2I(1, 0), new Vector2I(2, 0), new Vector2I(3, 0) })
        {
            TileData tile = source.GetTileData(cell, 0);
            tile.AddCollisionPolygon(0);
            tile.SetCollisionPolygonPoints(0, 0, new[] { new Vector2(-8, -8), new Vector2(8, -8), new Vector2(8, 8), new Vector2(-8, 8) });
        }
        _terrain.TileSet = tileSet;
        for (int x = 0; x < 48; x++)
        {
            if ((x >= 14 && x <= 16) || (x >= 30 && x <= 32)) continue;
            _terrain.SetCell(new Vector2I(x, 10), 0, new Vector2I(0, 0));
            _terrain.SetCell(new Vector2I(x, 11), 0, new Vector2I(1, 0));
        }
        for (int x = 7; x <= 11; x++) _terrain.SetCell(new Vector2I(x, 7), 0, new Vector2I(2, 0));
        for (int x = 20; x <= 24; x++) _terrain.SetCell(new Vector2I(x, 7), 0, new Vector2I(2, 0));
        for (int x = 35; x <= 39; x++) _terrain.SetCell(new Vector2I(x, 7), 0, new Vector2I(2, 0));
    }

    private void BuildParallax()
    {
        var sky = GetNode<Parallax2D>("Sky");
        var starTexture = GD.Load<Texture2D>("res://assets/module2/studies/star_8.png");
        for (int i = 0; i < 24; i++)
        {
            sky.AddChild(new Sprite2D
            {
                Texture = starTexture,
                Position = new Vector2(18 + i * 32, 22 + (i * 37) % 100),
                Modulate = new Color(1, 1, 1, 0.5f)
            });
        }
    }

    private void BuildObjects()
    {
        foreach (int x in new[] { 96, 184, 352, 560, 674 }) CreateStar(x, x == 352 ? 88 : 137);
        CreateHazard(new Vector2(248, 153), new Vector2(28, 8));
        CreateHazard(new Vector2(504, 153), new Vector2(28, 8));
        CreateStaticBlock(new Vector2(608, 144), new Vector2(16, 32));
        CreateCrate(new Vector2(405, 123));
        CreateMovingPlatform(new Vector2(472, 119));
        CreateEnemy(new Vector2(440, 148));
        CreatePortal(new Vector2(730, 137));
    }

    private void CreateStar(float x, float y)
    {
        var star = new StarPickup { Name = $"Star{(int)x}", Position = new Vector2(x, y), CollisionLayer = 16, CollisionMask = 2 };
        star.AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 7 } });
        star.AddChild(new Sprite2D { Texture = GD.Load<Texture2D>("res://assets/module2/studies/star_8.png"), Scale = new Vector2(1.4f, 1.4f) });
        star.Collected += _ => AddStar();
        AddChild(star);
    }

    private void CreateHazard(Vector2 position, Vector2 size)
    {
        var area = new Area2D { Name = "Spikes", Position = position, CollisionLayer = 32, CollisionMask = 2 };
        area.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = size } });
        area.AddChild(Rectangle(size, new Color(0.9f, 0.3f, 0.23f)));
        area.BodyEntered += body => { if (body is PlatformPlayer) TakeHit(); };
        AddChild(area);
    }

    private void CreateStaticBlock(Vector2 position, Vector2 size)
    {
        var block = new StaticBody2D { Name = "Wall", Position = position, CollisionLayer = 1, CollisionMask = 2 };
        block.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = size } });
        block.AddChild(Rectangle(size, new Color(0.35f, 0.44f, 0.55f)));
        AddChild(block);
    }

    private void CreateCrate(Vector2 position)
    {
        var crate = new RigidBody2D { Name = "Crate", Position = position, CollisionLayer = 4, CollisionMask = 3 };
        crate.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(14, 14) } });
        crate.AddChild(Rectangle(new Vector2(14, 14), new Color(0.66f, 0.42f, 0.25f)));
        AddChild(crate);
    }

    private void CreateMovingPlatform(Vector2 position)
    {
        var platform = new MovingPlatform { Name = "MovingPlatform", Position = position, CollisionLayer = 1, CollisionMask = 2 };
        platform.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(38, 7) } });
        platform.AddChild(Rectangle(new Vector2(38, 7), new Color(0.31f, 0.74f, 0.67f)));
        AddChild(platform);
    }

    private void CreateEnemy(Vector2 position)
    {
        _enemy = new PatrolEnemy { Name = "Drone", Position = position, CollisionLayer = 8, CollisionMask = 2 };
        _enemy.AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 10 } });
        _enemy.AddChild(Rectangle(new Vector2(16, 16), new Color(0.95f, 0.46f, 0.35f)));
        _enemy.TouchedPlayer += TakeHit;
        AddChild(_enemy);
    }

    private void CreatePortal(Vector2 position)
    {
        var portal = new Area2D { Name = "Portal", Position = position, CollisionLayer = 16, CollisionMask = 2 };
        portal.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(18, 29) } });
        portal.AddChild(new Sprite2D { Name = "Sprite2D", Texture = GD.Load<Texture2D>("res://assets/module2/inventory/key.png"), Scale = new Vector2(1.4f, 1.4f) });
        portal.BodyEntered += body => { if (body is PlatformPlayer) ReachExit(); };
        AddChild(portal);

        var pulse = new Animation { Length = 1f, LoopMode = Animation.LoopModeEnum.Linear };
        int track = pulse.AddTrack(Animation.TrackType.Value);
        pulse.TrackSetPath(track, "Sprite2D:modulate");
        pulse.TrackInsertKey(track, 0f, Colors.White);
        pulse.TrackInsertKey(track, 0.5f, new Color(0.4f, 1f, 1f));
        pulse.TrackInsertKey(track, 1f, Colors.White);
        var library = new Godot.AnimationLibrary();
        library.AddAnimation("pulse", pulse);
        var animationPlayer = new AnimationPlayer { Name = "AnimationPlayer", RootNode = ".." };
        portal.AddChild(animationPlayer);
        animationPlayer.AddAnimationLibrary("", library);
        var tree = new AnimationTree
        {
            Name = "AnimationTree",
            AnimPlayer = "../AnimationPlayer",
            TreeRoot = new AnimationNodeAnimation { Animation = "pulse" }
        };
        portal.AddChild(tree);
        tree.Active = true;
    }

    private static Polygon2D Rectangle(Vector2 size, Color color)
    {
        Vector2 half = size / 2;
        return new Polygon2D
        {
            Color = color,
            Polygon = new[] { new Vector2(-half.X, -half.Y), new Vector2(half.X, -half.Y), new Vector2(half.X, half.Y), new Vector2(-half.X, half.Y) }
        };
    }
}
