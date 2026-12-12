#nullable enable
using Godot;

namespace Module9;

public partial class ModularArena : Node2D
{
    [Export] public bool MobileMode { get; set; }
    public ModularActor Player { get; private set; } = null!;
    public DungeonWaveFactory Waves { get; private set; } = null!;
    public ObjectPool<PooledProjectile> Projectiles { get; private set; } = null!;
    public ObjectPool<PooledEffect> Effects { get; private set; } = null!;
    public JsonBalance Balance { get; private set; } = null!;
    public int ActiveEnemies => _brains.Count;
    public int ProjectilesCreated => Projectiles.Created;
    public int EffectsCreated => Effects.Created;
    public string LastBenchmark { get; private set; } = "B: havuz karşılaştırması";
    private readonly Dictionary<ModularActor, EnemyBrain> _brains = new();
    private readonly HashSet<ModularActor> _knownEnemies = new();
    private readonly List<IDisposable> _subscriptions = new();
    private GameServices _services = null!;
    private IEventBus _events = null!;
    private IActorFactory _actors = null!;
    private ActorDefinition _melee = null!;
    private ActorDefinition _ranged = null!;
    private WeaponData _sword = null!;
    private WeaponData _bow = null!;
    private AbilityData _pulse = null!;
    private Label _hud = null!;
    private Label _stats = null!;
    private Label _toast = null!;
    private ProgressBar _healthBar = null!;
    private ProgressBar _manaBar = null!;
    private bool _bowEquipped;
    private float _mana = 100;
    private float _abilityCooldown;
    private float _spawnTimer;
    private float _nextWaveTimer;
    private float _statsTimer;
    private float _hudTimer;
    private float _toastTimer;
    private int _remainingSpawns;
    private int _kills;
    private readonly Rect2 _bounds = new(8, 24, 304, 148);

    public override void _Ready()
    {
        TextureFilter = TextureFilterEnum.Nearest;
        _services = GameServices.Instance ?? throw new InvalidOperationException("GameServices autoload is missing");
        _events = _services.Events;
        Balance = JsonBalance.Load("res://data/module9/balance.json");
        ActorDefinition playerDefinition = DefinitionLoader.Require<ActorDefinition>("res://data/module9/player.tres", value => value.Valid);
        _melee = DefinitionLoader.Require<ActorDefinition>("res://data/module9/melee.tres", value => value.Valid);
        _ranged = DefinitionLoader.Require<ActorDefinition>("res://data/module9/ranged.tres", value => value.Valid);
        _sword = DefinitionLoader.Require<WeaponData>("res://data/module9/sword.tres", value => value.Valid);
        _bow = DefinitionLoader.Require<WeaponData>("res://data/module9/bow.tres", value => value.Valid);
        _pulse = DefinitionLoader.Require<AbilityData>("res://data/module9/pulse.tres", value => value.Valid);
        BuildWorld();
        Projectiles = new ObjectPool<PooledProjectile>(() => { var shot = new PooledProjectile(); AddChild(shot); return shot; }, onReturn: shot => shot.Deactivate(), preload: MobileMode ? 12 : 24);
        Effects = new ObjectPool<PooledEffect>(() => { var effect = new PooledEffect(); AddChild(effect); return effect; }, onReturn: effect => effect.Deactivate(), preload: MobileMode ? 8 : 16);
        _actors = new ActorFactory(_events, FireProjectile, this);
        Player = _actors.Create(playerDefinition, new Vector2(160, 100), true);
        Player.Equip(_sword, new MeleeStrategy());
        Player.Inventory.Add("potion", 1);
        Waves = new DungeonWaveFactory(_actors, _melee, _ranged);
        _subscriptions.Add(_events.Subscribe<DamageEvent>(OnDamage));
        _subscriptions.Add(_events.Subscribe<DeathEvent>(death => _services.Log.Info($"Death: {death.ActorId}")));
        _subscriptions.Add(_events.Subscribe<PickupEvent>(pickup => _services.Log.Info($"Pickup: {pickup.ItemId} x{pickup.Count}")));
        BuildHud();
        ResetArena();
        _services.Audio.BattleMusic();
    }

    private void BuildWorld()
    {
        AddChild(new Polygon2D { Color = new Color("10212b"), Polygon = new[] { Vector2.Zero, new Vector2(320, 0), new Vector2(320, 180), new Vector2(0, 180) } });
        AddChild(new Polygon2D { Color = new Color("25434c"), Polygon = new[] { new Vector2(8, 24), new Vector2(312, 24), new Vector2(312, 172), new Vector2(8, 172) } });
        AddWall(new Vector2(160, 20), new Vector2(320, 8));
        AddWall(new Vector2(160, 176), new Vector2(320, 8));
        AddWall(new Vector2(4, 90), new Vector2(8, 180));
        AddWall(new Vector2(316, 90), new Vector2(8, 180));
    }
    private void AddWall(Vector2 position, Vector2 size)
    {
        var wall = new StaticBody2D { Position = position, CollisionLayer = 1, CollisionMask = 6 };
        wall.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = size } });
        AddChild(wall);
    }

    private void BuildHud()
    {
        var layer = new CanvasLayer(); AddChild(layer);
        var background = new NinePatchRect { Texture = GD.Load<Texture2D>("res://assets/module8/ui/panel.png"),
            PatchMarginLeft = 4, PatchMarginRight = 4, PatchMarginTop = 4, PatchMarginBottom = 4,
            AnchorRight = 1, OffsetBottom = 26 };
        layer.AddChild(background);
        _hud = Label("", new Vector2(4, 2)); layer.AddChild(_hud);
        _healthBar = new ProgressBar { Position = new Vector2(150, 4), Size = new Vector2(70, 7), MaxValue = 80, ShowPercentage = false }; layer.AddChild(_healthBar);
        _manaBar = new ProgressBar { Position = new Vector2(150, 14), Size = new Vector2(70, 7), MaxValue = 100, ShowPercentage = false }; layer.AddChild(_manaBar);
        _stats = Label("", new Vector2(224, 2)); layer.AddChild(_stats);
        _toast = Label("WASD hareket • Space saldırı • Tab silah • Q büyü • H iksir", new Vector2(4, 161)); layer.AddChild(_toast);
        _toastTimer = 5;
    }
    private static Label Label(string text, Vector2 position)
    {
        var label = new Label { Text = text, Position = position };
        label.AddThemeFontOverride("font", GD.Load<Font>("res://assets/module8/ui/pixel_font.fnt"));
        label.AddThemeFontSizeOverride("font_size", 9);
        return label;
    }

    public void ResetArena()
    {
        foreach (ModularActor actor in _brains.Keys.ToArray()) Waves.Recycle(actor);
        _brains.Clear();
        while (Projectiles.Active > 0) Projectiles.Return(Projectiles.ActiveAt(Projectiles.Active - 1));
        while (Effects.Active > 0) Effects.Return(Effects.ActiveAt(Effects.Active - 1));
        _services.Session.Reset(Balance.StartingWave);
        Player.Health.Reset(); Player.Position = new Vector2(160, 100); Player.Velocity = Vector2.Zero;
        Player.Inventory.Restore(new Dictionary<string, int> { ["potion"] = 1 });
        _mana = 100; _abilityCooldown = 0; _bowEquipped = false; Player.Equip(_sword, new MeleeStrategy()); _kills = 0;
        PrepareWave(); ShowToast("Yeni oturum • F5 kaydet • F9 yükle • B ölçüm");
    }

    private void PrepareWave()
    {
        _remainingSpawns = Math.Min(Balance.EnemiesPerWave + _services.Session.Wave - 1, MobileMode ? 12 : Balance.MaximumEnemies);
        _spawnTimer = 0.3f; _nextWaveTimer = 0;
        _services.Log.Info($"Wave {_services.Session.Wave}: {_remainingSpawns} enemies queued");
    }

    public ModularActor SpawnEnemy(bool ranged, Vector2 position)
    {
        ModularActor enemy = ranged ? Waves.CreateRanged(position) : Waves.CreateMelee(position);
        if (_knownEnemies.Add(enemy)) enemy.Health.Died += () => OnEnemyDeath(enemy);
        EnemyBrain brain = ranged ? new RangedBrain(enemy, Player) : new MeleeBrain(enemy, Player);
        brain.SenseInterval = MobileMode ? 0.36f : 0.2f;
        _brains[enemy] = brain;
        _events.Publish(new SpawnEvent(enemy.ActorId, position));
        return enemy;
    }

    private void OnEnemyDeath(ModularActor enemy)
    {
        if (!_brains.Remove(enemy)) return;
        Vector2 at = enemy.GlobalPosition;
        SpawnEffect(at, new Color("efb17c"));
        _services.Audio.Effect("hit", at);
        _services.Session.AddScore(enemy.ActorId == "ranged" ? 15 : 10);
        _kills++;
        Player.Inventory.Add("coin", enemy.ActorId == "ranged" ? 2 : 1);
        if (_kills % 3 == 0) Player.Inventory.Add("potion", 1);
        Waves.Recycle(enemy);
        if (_remainingSpawns == 0 && _brains.Count == 0) _nextWaveTimer = 1.5f;
    }

    private void FireProjectile(Vector2 position, Vector2 direction, int damage, bool enemyOwned)
    {
        PooledProjectile shot = Projectiles.Rent();
        shot.Activate(position, direction, damage, enemyOwned);
    }
    private void SpawnEffect(Vector2 position, Color color)
    {
        PooledEffect effect = Effects.Rent(); effect.Activate(position, color);
    }

    private void OnDamage(DamageEvent damage)
    {
        if (damage.ActorId == "player")
        {
            SpawnEffect(Player.GlobalPosition, new Color("e65c6a"));
            _services.Audio.Effect(damage.Remaining == 0 ? "death" : "hit", Player.GlobalPosition);
            if (damage.Remaining == 0) ShowToast("Yenildin • R ile yeniden başla");
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Player == null) return;
        float dt = (float)delta;
        Player.Combat.Tick(dt);
        _abilityCooldown = Math.Max(0, _abilityCooldown - dt);
        _mana = Math.Min(100, _mana + dt * 8);
        if (Player.Health.Alive)
        {
            Vector2 direction = new((Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right) ? 1 : 0) - (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left) ? 1 : 0),
                (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down) ? 1 : 0) - (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up) ? 1 : 0));
            new MoveCommand(direction).Execute(Player, dt);
            if (Input.IsKeyPressed(Key.Space)) new AttackCommand(NearestEnemy(Player.AttackRange)).Execute(Player, dt);
        }
        foreach (EnemyBrain brain in _brains.Values) brain.Tick(dt);
        StepPools(dt);
        if (_remainingSpawns > 0 && Player.Health.Alive)
        {
            _spawnTimer -= dt;
            if (_spawnTimer <= 0 && _brains.Count < (MobileMode ? 12 : Balance.MaximumEnemies))
            {
                Vector2 at = SpawnPoint(_remainingSpawns);
                SpawnEnemy(_remainingSpawns % 3 == 0, at);
                _remainingSpawns--;
                _spawnTimer = Balance.SpawnInterval;
            }
        }
        if (_nextWaveTimer > 0)
        {
            _nextWaveTimer -= dt;
            if (_nextWaveTimer <= 0) { _services.Session.NextWave(); PrepareWave(); ShowToast($"Dalga {_services.Session.Wave}"); }
        }
        _toastTimer = Math.Max(0, _toastTimer - dt);
        if (_toastTimer == 0) _toast.Text = "";
        UpdateHud(dt);
    }

    private Vector2 SpawnPoint(int index)
    {
        float angle = index * 2.399963f + _services.Session.Wave;
        return new Vector2(160 + Mathf.Cos(angle) * 135, 100 + Mathf.Sin(angle) * 64);
    }
    private ModularActor? NearestEnemy(float range)
    {
        ModularActor? target = null; float best = range;
        foreach (ModularActor enemy in _brains.Keys)
        {
            float distance = enemy.GlobalPosition.DistanceTo(Player.GlobalPosition);
            if (distance < best) { target = enemy; best = distance; }
        }
        return target;
    }

    public void StepPools(float delta)
    {
        for (int i = Projectiles.Active - 1; i >= 0; i--)
        {
            PooledProjectile shot = Projectiles.ActiveAt(i);
            if (!shot.Step(delta, _bounds)) { Projectiles.Return(shot); continue; }
            ModularActor? target = null;
            if (shot.EnemyOwned) target = Player;
            else
                foreach (ModularActor actor in _brains.Keys)
                    if (actor.GlobalPosition.DistanceTo(shot.GlobalPosition) < 9) { target = actor; break; }
            if (target != null && target.Health.Alive && target.GlobalPosition.DistanceTo(shot.GlobalPosition) < 9)
            {
                Vector2 at = shot.GlobalPosition;
                target.Health.Damage(shot.Damage);
                SpawnEffect(at, shot.EnemyOwned ? new Color("ec687c") : new Color("75d9d7"));
                Projectiles.Return(shot);
            }
        }
        for (int i = Effects.Active - 1; i >= 0; i--)
        {
            PooledEffect effect = Effects.ActiveAt(i);
            if (!effect.Step(delta)) Effects.Return(effect);
        }
    }

    private void UpdateHud(float delta)
    {
        _hudTimer -= delta;
        if (_hudTimer > 0) return;
        _hudTimer = 0.1f;
        _hud.Text = $"DALGA {_services.Session.Wave}  PUAN {_services.Session.Score}\nCAN {Player.Health.Current}  İKSİR {Player.Inventory.Count("potion")}  ALTIN {Player.Inventory.Count("coin")}";
        _healthBar.Value = Player.Health.Current; _healthBar.MaxValue = Player.Health.Maximum;
        _manaBar.Value = _mana;
        _statsTimer -= delta;
        if (_statsTimer <= 0)
        {
            _statsTimer = 1;
            int fps = (int)Engine.GetFramesPerSecond();
            int draw = (int)Performance.GetMonitor((Performance.Monitor)13);
            int memoryMb = (int)(Performance.GetMonitor((Performance.Monitor)4) / (1024 * 1024));
            _stats.Text = $"FPS {fps} DRAW {draw}\nMEM {memoryMb}M E {ActiveEnemies}\nP {Projectiles.Created}/{Projectiles.Active}";
        }
    }

    private void ShowToast(string text) { _toast.Text = text; _toastTimer = 3.5f; }
    public PoolBenchmark RunBenchmark(int iterations = 20_000)
    {
        PoolBenchmark result = PoolProfiler.Run(iterations);
        LastBenchmark = result.Summary;
        _services.Log.Info($"Pool benchmark: {LastBenchmark}");
        ShowToast($"Havuz: {result.PooledBytes} B • yeni: {result.DirectBytes} B");
        return result;
    }

    public void Save()
    {
        _services.Saves.Save(new SessionSnapshot { Wave = _services.Session.Wave, Score = _services.Session.Score,
            HighScore = _services.Session.HighScore, Health = Player.Health.Current, Inventory = Player.Inventory.Snapshot() });
        ShowToast("Oturum kaydedildi");
    }
    public bool Load()
    {
        if (!_services.Saves.TryLoad(out SessionSnapshot? snapshot) || snapshot == null) { ShowToast("Geçerli kayıt bulunamadı"); return false; }
        ResetArena();
        _services.Session.Restore(snapshot.Wave, snapshot.Score, snapshot.HighScore);
        Player.Health.Damage(Player.Health.Maximum - snapshot.Health);
        Player.Inventory.Restore(snapshot.Inventory);
        PrepareWave(); ShowToast("Oturum yüklendi"); return true;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo || Player == null) return;
        if (key.Keycode == Key.R) ResetArena();
        if (key.Keycode == Key.F5 && Player.Health.Alive) Save();
        if (key.Keycode == Key.F9) Load();
        if (key.Keycode == Key.B) RunBenchmark();
        if (key.Keycode == Key.Tab)
        {
            _bowEquipped = !_bowEquipped;
            Player.Equip(_bowEquipped ? _bow : _sword, _bowEquipped ? new RangedStrategy(FireProjectile) : new MeleeStrategy());
            ShowToast(_bowEquipped ? "Yay" : "Kılıç");
        }
        if (key.Keycode == Key.Q && _mana >= _pulse.ManaCost && _abilityCooldown <= 0)
        {
            _mana -= _pulse.ManaCost; _abilityCooldown = _pulse.Cooldown;
            SpawnEffect(Player.GlobalPosition, new Color("80d9d6"));
            foreach (ModularActor enemy in _brains.Keys.ToArray())
                if (enemy.GlobalPosition.DistanceTo(Player.GlobalPosition) <= _pulse.Radius) enemy.Health.Damage(_sword.Damage + 3);
        }
        if (key.Keycode == Key.H && Player.Inventory.Consume("potion", 1)) { Player.Health.Heal(25); ShowToast("İksir +25 can"); }
        if (key.Keycode == Key.Escape) _services.Scenes.Open("res://scenes/module8_polished_dungeon.tscn");
    }

    public override void _ExitTree()
    {
        foreach (IDisposable subscription in _subscriptions) subscription.Dispose();
        _subscriptions.Clear();
    }
}
