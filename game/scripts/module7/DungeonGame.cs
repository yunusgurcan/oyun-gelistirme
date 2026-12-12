#nullable enable
using Godot;

public partial class DungeonGame : Node2D
{
    [Export] public int Seed { get; set; } = 7319;
    [Export] public bool ShowLegacyHud { get; set; } = true;
    [Export] public bool UseRemappableControls { get; set; }
    public event Action<int, int>? PlayerDamaged;
    public event Action<Vector2, EnemyKind>? EnemyHit;
    public event Action<Vector2, EnemyKind>? EnemyKilled;
    public event Action<Vector2>? LootCollected;
    public event Action? QuestCompleted;
    public event Action? Victory;
    public event Action<string>? Notice;
    public event Action? DungeonStarted;
    public DungeonMap Map { get; private set; } = null!;
    public AStarGrid2D PathGrid { get; private set; } = null!;
    public CharacterBody2D Player { get; private set; } = null!;
    public readonly List<DungeonEnemy> Enemies = new();
    public QuestJournal Quest { get; private set; } = new();
    public PlayMetrics Metrics { get; private set; } = new();
    public float Difficulty => DungeonBalance.Difficulty(Metrics.Deaths, Metrics.RoomsVisited);
    public int Coins { get; private set; }
    public int PlayerHealth { get; private set; }
    public int PlayerLevel { get; private set; } = 1;
    public bool Won { get; private set; }
    private Node2D _world = null!;
    private Label _hud = null!;
    private Label _dialog = null!;
    private ColorRect _dialogPanel = null!;
    private ProgressBar _bossBar = null!;
    private Vector2 _npcPosition;
    private Vector2 _exitPosition;
    private float _attackCooldown;
    private float _hurtCooldown;
    private float _dialogTime;
    private readonly HashSet<int> _visitedRooms = new();
    private readonly List<Projectile> _projectiles = new();
    private readonly Dictionary<Vector2I, Node2D> _lootMarkers = new();
    private DungeonEnemy? _boss;
    private bool _bossDefeated;
    private string? _dialogNode;

    public override void _Ready()
    {
        TextureFilter = TextureFilterEnum.Nearest;
        BuildHud();
        StartDungeon(Seed);
    }

    public void StartDungeon(int seed)
    {
        Seed = seed;
        if (_world != null) { RemoveChild(_world); _world.QueueFree(); }
        _world = new Node2D { Name = "GeneratedWorld" };
        AddChild(_world);
        Map = DungeonGenerator.Generate(seed);
        PathGrid = Map.CreatePathGrid();
        Enemies.Clear(); _projectiles.Clear(); _visitedRooms.Clear(); _lootMarkers.Clear();
        Quest = new QuestJournal(); Metrics = new PlayMetrics(); Coins = 0; Won = false; _dialogNode = null; _bossDefeated = false;
        PlayerLevel = 1;
        PlayerHealth = DungeonBalance.PlayerMaxHealth(PlayerLevel);
        var floor = new TileMapLayer { Name = "Floor" };
        var walls = new TileMapLayer { Name = "Walls" };
        var decor = new TileMapLayer { Name = "Decor" };
        _world.AddChild(floor); _world.AddChild(walls); _world.AddChild(decor);
        DungeonTiles.Paint(Map, floor, walls, decor);
        BuildWallCollision();
        BuildNavigation();
        BuildPlayer();
        _npcPosition = Map.World(Map.Npc);
        _exitPosition = Map.World(Map.Boss + Vector2I.Right);
        AddMarker(_npcPosition, new Color("62cebb"), 7, "Bilge");
        AddMarker(_exitPosition, new Color("efd078"), 6, "Çıkış");
        for (int i = 0; i < Map.Loot.Count; i++)
        {
            Vector2 position = Map.World(Map.Loot[i]);
            _lootMarkers[Map.Loot[i]] = AddMarker(position, new Color("ebc95a"), 3, "Altın");
            EnemyKind kind = (EnemyKind)((i - 1 + 5) % 5);
            AddEnemy(kind, position + new Vector2(13, 0), i / 2 + 1);
            if (i % 2 == 0) AddEnemy(EnemyKind.Melee, position + new Vector2(-12, 8), i / 2 + 1);
        }
        _boss = AddEnemy(EnemyKind.Boss, Map.World(Map.Boss), 4);
        ShowDialog("Bilge [E]: görev al • WASD: hareket • Boşluk: saldırı • J: günlük • R: aynı zindan");
        DungeonStarted?.Invoke();
    }

    private void BuildHud()
    {
        var layer = new CanvasLayer { Name = "LegacyHud", Visible = ShowLegacyHud }; AddChild(layer);
        var panel = new ColorRect { Color = new Color(0.035f, 0.05f, 0.09f, 0.88f), OffsetRight = 320, OffsetBottom = 39 };
        layer.AddChild(panel);
        _hud = new Label { Position = new Vector2(4, 2) };
        _hud.AddThemeFontSizeOverride("font_size", 10);
        layer.AddChild(_hud);
        _bossBar = new ProgressBar { Position = new Vector2(4, 40), Size = new Vector2(140, 9), MaxValue = 180, Visible = false, ShowPercentage = false };
        layer.AddChild(_bossBar);
        _dialogPanel = new ColorRect { Color = new Color(0.035f, 0.05f, 0.09f, 0.9f), Position = new Vector2(2, 119), Size = new Vector2(316, 59) };
        layer.AddChild(_dialogPanel);
        _dialog = new Label { Position = new Vector2(5, 121), Size = new Vector2(310, 55), AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _dialog.AddThemeFontSizeOverride("font_size", 10);
        layer.AddChild(_dialog);
    }

    private void BuildPlayer()
    {
        Player = new CharacterBody2D { Name = "Explorer", Position = Map.World(Map.Start), CollisionLayer = 2, CollisionMask = 1 };
        _world.AddChild(Player);
        Player.AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 5 } });
        Player.AddChild(new Sprite2D { Texture = GD.Load<Texture2D>("res://assets/module2/characters/explorer_16_alt.png") });
        Player.AddChild(new Camera2D { Zoom = new Vector2(2, 2), PositionSmoothingEnabled = true, PositionSmoothingSpeed = 8, LimitLeft = 0, LimitTop = 0, LimitRight = DungeonMap.Width * 16, LimitBottom = DungeonMap.Height * 16 });
    }

    private void BuildWallCollision()
    {
        // One rectangle per horizontal run is much cheaper than one physics body per wall tile.
        for (int y = 0; y < DungeonMap.Height; y++)
        {
            int start = -1;
            for (int x = 0; x <= DungeonMap.Width; x++)
            {
                bool blocked = x < DungeonMap.Width && !Map.Floor[x, y];
                if (blocked && start < 0) start = x;
                if ((!blocked || x == DungeonMap.Width) && start >= 0)
                {
                    int width = x - start;
                    var body = new StaticBody2D { Position = new Vector2((start + width / 2f) * 16, (y + 0.5f) * 16), CollisionLayer = 1, CollisionMask = 6 };
                    body.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(width * 16, 16) } });
                    _world.AddChild(body);
                    start = -1;
                }
            }
        }
    }

    private void BuildNavigation()
    {
        // Each walkable cell contributes a convex polygon. A* also supplies exact grid routes.
        var polygon = new NavigationPolygon();
        var vertices = new List<Vector2>();
        for (int y = 0; y < DungeonMap.Height; y++)
            for (int x = 0; x < DungeonMap.Width; x++)
            {
                if (!Map.Floor[x, y]) continue;
                float left = x * 16, top = y * 16;
                vertices.AddRange(new[] { new Vector2(left, top), new Vector2(left + 16, top), new Vector2(left + 16, top + 16), new Vector2(left, top + 16) });
            }
        polygon.Vertices = vertices.ToArray();
        for (int i = 0; i < vertices.Count; i += 4) polygon.AddPolygon(new[] { i, i + 1, i + 2, i + 3 });
        _world.AddChild(new NavigationRegion2D { Name = "NavigationRegion2D", NavigationPolygon = polygon });
    }

    private DungeonEnemy AddEnemy(EnemyKind kind, Vector2 position, int depth)
    {
        var enemy = new DungeonEnemy();
        enemy.Initialize(this, kind, depth, position);
        _world.AddChild(enemy);
        Enemies.Add(enemy);
        return enemy;
    }

    private Node2D AddMarker(Vector2 position, Color color, float radius, string label)
    {
        var marker = new Node2D { Name = label, Position = position };
        marker.AddChild(new Polygon2D { Polygon = new[] { new Vector2(0, -radius), new Vector2(radius, 0), new Vector2(0, radius), new Vector2(-radius, 0) }, Color = color });
        _world.AddChild(marker);
        return marker;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Map == null) return;
        float dt = (float)delta;
        _attackCooldown = Mathf.Max(0, _attackCooldown - dt);
        _hurtCooldown = Mathf.Max(0, _hurtCooldown - dt);
        _dialogTime = Mathf.Max(0, _dialogTime - dt);
        if (_dialogTime == 0 && _dialogNode == null) { _dialog.Text = ""; _dialogPanel.Visible = false; }
        if (PlayerHealth > 0 && !Won)
        {
            Vector2 input = UseRemappableControls
                ? new Vector2((Input.IsActionPressed("move_right") ? 1 : 0) - (Input.IsActionPressed("move_left") ? 1 : 0), (Input.IsActionPressed("move_down") ? 1 : 0) - (Input.IsActionPressed("move_up") ? 1 : 0))
                : new Vector2((Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right) ? 1 : 0) - (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left) ? 1 : 0),
                    (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down) ? 1 : 0) - (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up) ? 1 : 0));
            Player.Velocity = input.Normalized() * 83;
            Player.MoveAndSlide();
            if ((UseRemappableControls ? Input.IsActionPressed("attack") : Input.IsKeyPressed(Key.Space)) && _attackCooldown <= 0) Attack();
            if (Player.GlobalPosition.DistanceTo(_exitPosition) < 12 && Quest.RewardClaimed) { Won = true; ShowDialog("Zindan tamamlandı! N: yeni tohum • R: tekrar"); Victory?.Invoke(); }
            CollectLoot();
            for (int i = 0; i < Map.Rooms.Count; i++)
            {
                Rect2I room = Map.Rooms[i];
                if (room.HasPoint(Map.Cell(Player.GlobalPosition)) && _visitedRooms.Add(i)) Metrics.RoomsVisited++;
            }
        }
        UpdateProjectiles(dt);
        _bossBar.Visible = _boss != null && _boss.State != EnemyState.Death;
        if (_bossBar.Visible) { _bossBar.MaxValue = _boss!.Stats.Health; _bossBar.Value = _boss.Health; }
        _hud.Text = $"CAN {PlayerHealth}/{DungeonBalance.PlayerMaxHealth(PlayerLevel)}   LV {PlayerLevel}   ALTIN {Coins}   TOHUM {Seed}\n{Quest.Status}";
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo || Map == null) return;
        if (UseRemappableControls ? @event.IsActionPressed("restart") : key.Keycode == Key.R) StartDungeon(Seed);
        if (UseRemappableControls ? @event.IsActionPressed("new_seed") : key.Keycode == Key.N) StartDungeon(Seed + 1);
        if ((UseRemappableControls ? @event.IsActionPressed("interact") : key.Keycode == Key.E) && Player.GlobalPosition.DistanceTo(_npcPosition) < 25) InteractNpc();
        if (UseRemappableControls ? @event.IsActionPressed("journal") : key.Keycode == Key.J) ShowDialog($"GÜNLÜK • {DungeonDialogue.Sage.QuestTitle}: {Quest.Status} • Altın {Coins}");
        if (key.Keycode == Key.Key1) ChooseDialogue(1);
        if (key.Keycode == Key.Key2) ChooseDialogue(2);
    }

    private void Attack()
    {
        _attackCooldown = 0.42f;
        foreach (DungeonEnemy enemy in Enemies.ToArray())
            if (enemy.State != EnemyState.Death && Player.GlobalPosition.DistanceTo(enemy.GlobalPosition) < 24)
                enemy.Hurt(DungeonBalance.PlayerDamage(PlayerLevel), Player.GlobalPosition);
    }

    public void HurtPlayer(int damage)
    {
        if (_hurtCooldown > 0 || PlayerHealth <= 0) return;
        int actual = DungeonBalance.ApplyArmor(damage, 1);
        PlayerHealth = Math.Max(0, PlayerHealth - actual); Metrics.DamageTaken += actual;
        PlayerDamaged?.Invoke(actual, PlayerHealth);
        _hurtCooldown = 0.65f;
        if (PlayerHealth == 0) { Metrics.Deaths++; ShowDialog("Yenildin. R ile aynı tohumdan yeniden başla."); }
    }

    public void EnemyDied(DungeonEnemy enemy)
    {
        EnemyKilled?.Invoke(enemy.GlobalPosition, enemy.Kind);
        Enemies.Remove(enemy); Metrics.Kills++;
        int nextLevel = 1 + Metrics.Kills / 3;
        if (nextLevel > PlayerLevel)
        {
            PlayerHealth += DungeonBalance.PlayerMaxHealth(nextLevel) - DungeonBalance.PlayerMaxHealth(PlayerLevel);
            PlayerLevel = nextLevel;
            ShowDialog($"Seviye {PlayerLevel}! Can ve saldırı arttı.");
        }
        if (enemy.Kind == EnemyKind.Boss) _bossDefeated = true;
        Quest.RecordKill(enemy.Kind == EnemyKind.Boss);
        Coins += enemy.Stats.Reward; Metrics.Coins += enemy.Stats.Reward;
        if (enemy.Kind == EnemyKind.Boss) ShowDialog("Muhafız yenildi! Bilgeye dönüp ödülünü al.");
    }

    private void CollectLoot()
    {
        for (int i = Map.Loot.Count - 1; i >= 0; i--)
        {
            if (Player.GlobalPosition.DistanceTo(Map.World(Map.Loot[i])) >= 10) continue;
            Vector2I cell = Map.Loot[i];
            Map.Loot.RemoveAt(i); Coins += 5; Metrics.Coins += 5;
            if (_lootMarkers.Remove(cell, out Node2D? marker)) marker.QueueFree();
            LootCollected?.Invoke(Map.World(cell));
            ShowDialog("Hazine +5 altın");
        }
    }

    private void InteractNpc()
    {
        if (!Quest.Accepted)
        {
            _dialogNode = "greeting";
            DialogueNode node = DungeonDialogue.Nodes[_dialogNode];
            ShowDialog($"{DungeonDialogue.Sage.Name}: {node.Line}\n[1] {node.Choices[0].Text}  [2] {node.Choices[1].Text}");
        }
        else if (Quest.Claim()) { Coins += 50; Metrics.Coins += 50; PlayerHealth = Math.Min(DungeonBalance.PlayerMaxHealth(PlayerLevel), PlayerHealth + 30); ShowDialog("Bilge: Başardın! +50 altın, +30 can. Çıkış açıldı."); QuestCompleted?.Invoke(); }
        else if (Quest.RewardClaimed) ShowDialog("Bilge: Çıkış, muhafızın odasında.");
        else ShowDialog($"Bilge: {Quest.Status}");
    }

    public void ChooseDialogue(int number)
    {
        if (_dialogNode == null) return;
        DialogueNode node = DungeonDialogue.Nodes[_dialogNode];
        DialogueChoice? choice = node.Choices.FirstOrDefault(option => option.Number == number);
        if (choice == null) return;
        _dialogNode = null;
        if (choice.Next == "accepted")
        {
            Quest.Accept();
            for (int i = 0; i < Metrics.Kills - (_bossDefeated ? 1 : 0); i++) Quest.RecordKill(false);
            if (_bossDefeated) Quest.RecordKill(true);
        }
        ShowDialog($"{DungeonDialogue.Sage.Name}: {DungeonDialogue.Nodes[choice.Next].Line}");
    }

    private void ShowDialog(string text) { _dialog.Text = text; _dialogPanel.Visible = true; _dialogTime = 3.8f; Notice?.Invoke(text); }

    public void ReportEnemyHit(Vector2 position, EnemyKind kind) => EnemyHit?.Invoke(position, kind);

    public void SpawnProjectile(Vector2 position, Vector2 direction, int damage, bool boss)
    {
        var visual = new Polygon2D { Position = position, Polygon = new[] { new Vector2(0, -3), new Vector2(3, 0), new Vector2(0, 3), new Vector2(-3, 0) }, Color = boss ? new Color("ff6678") : new Color("d6a0e7") };
        _world.AddChild(visual);
        _projectiles.Add(new Projectile(visual, direction.Normalized() * (boss ? 105 : 85), damage, 2.4f));
    }

    private void UpdateProjectiles(float dt)
    {
        for (int i = _projectiles.Count - 1; i >= 0; i--)
        {
            Projectile shot = _projectiles[i];
            shot.Visual.Position += shot.Velocity * dt;
            shot.Time -= dt;
            if (shot.Visual.Position.DistanceTo(Player.GlobalPosition) < 7) { HurtPlayer(shot.Damage); shot.Time = 0; }
            if (!Map.IsFloor(Map.Cell(shot.Visual.Position))) shot.Time = 0;
            if (shot.Time <= 0) { shot.Visual.QueueFree(); _projectiles.RemoveAt(i); }
        }
    }

    private sealed class Projectile(Polygon2D visual, Vector2 velocity, int damage, float time)
    {
        public Polygon2D Visual = visual;
        public Vector2 Velocity = velocity;
        public int Damage = damage;
        public float Time = time;
    }
}
