#nullable enable
using Godot;

public partial class ProgressionArena : Node2D
{
    [Export] public string SaveFolderOverride { get; set; } = "";
    public int SelectedSlot { get; private set; }
    public int Gold => _economy.Gold;
    public int Score => _economy.Score;
    public int Level => _experience.Level;
    public int Wave => _spawns.Wave;
    public int EnemyCount => _enemies.Count(IsInstanceValid);
    public bool Ended { get; private set; }
    public bool Won { get; private set; }

    private PlatformPlayer _player = null!;
    private HealthComponent _health = null!;
    private Hurtbox _hurtbox = null!;
    private SpawnManager _spawns = null!;
    private Timer _autosave = null!;
    private Label _status = null!;
    private ProgressBar _healthBar = null!;
    private ProgressBar _xpBar = null!;
    private InventoryPanel _inventoryPanel = null!;
    private PanelContainer _shopPanel = null!;
    private PanelContainer _skillPanel = null!;
    private Label _shopStatus = null!;
    private Label _skillStatus = null!;
    private readonly Dictionary<SkillKind, Button> _skillButtons = new();
    private readonly List<ArenaEnemy> _enemies = new();
    private readonly InventoryModel _inventory = new();
    private readonly WeaponLoadout _weapons = new();
    private readonly ExperienceModel _experience = new();
    private readonly SkillTreeModel _skills = new();
    private readonly EconomyModel _economy = new();
    private SaveService _saves = null!;
    private readonly RandomNumberGenerator _random = new();
    private float _attackCooldown;
    private float _comboWindow;
    private int _combo;
    private int _projectileSequence;
    private string _notice = "Arena başladı";
    private IReadOnlyList<SkillKind> _offers = [];

    public override void _EnterTree() => ConfigureInput();

    public override void _Ready()
    {
        _saves = new SaveService(string.IsNullOrWhiteSpace(SaveFolderOverride) ? null : ProjectSettings.GlobalizePath(SaveFolderOverride));
        _random.Randomize();
        _player = GetNode<PlatformPlayer>("Player");
        _health = GetNode<HealthComponent>("Player/Health");
        _hurtbox = GetNode<Hurtbox>("Player/Hurtbox");
        _hurtbox.Health = _health;
        _hurtbox.Damaged += OnPlayerDamaged;
        _health.Died += () => EndRun(false);
        _player.AttackRequested += () => { TryAttack(); };
        _spawns = GetNode<SpawnManager>("SpawnManager");
        _spawns.SpawnRequested += SpawnEnemy;
        _spawns.WaveCompleted += OnWaveCompleted;
        _autosave = GetNode<Timer>("AutosaveTimer");
        _autosave.Timeout += () => { if (!Ended) SaveNow(SelectedSlot); };
        _status = GetNode<Label>("Hud/Status");
        _healthBar = GetNode<ProgressBar>("Hud/HealthBar");
        _xpBar = GetNode<ProgressBar>("Hud/XpBar");
        _experience.LeveledUp += OnLevelUp;
        _inventory.Add("potion", 2);
        _economy.Restore(0, 15, _saves.ReadHighScore());
        BuildOverlays();
        _spawns.StartWave(1);
        UpdateHud();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        _attackCooldown = Mathf.Max(0, _attackCooldown - dt);
        _comboWindow = Mathf.Max(0, _comboWindow - dt);
        _skills.Tick(dt);
        _player.MaxSpeed = _skills.IsBuffed("slow") ? 75f : _skills.Has(SkillKind.Swift) ? 125f : 110f;
        _hurtbox.Defense = _skills.Has(SkillKind.Guard) ? 2 : 0;
        if (!Ended) UpdateHud();
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo) return;
        switch (key.Keycode)
        {
            case Key.Tab:
                SelectWeapon(((int)_weapons.Equipped + 1) % 3);
                break;
            case Key.I: _inventoryPanel.Visible = !_inventoryPanel.Visible; break;
            case Key.B: _shopPanel.Visible = !_shopPanel.Visible; RefreshShop(); break;
            case Key.T: _skillPanel.Visible = !_skillPanel.Visible; RefreshSkills(); break;
            case Key.Q:
                _notice = _skills.Activate(SkillKind.Burst) ? "Üçlü atış güçlendirmesi aktif" : "Yetenek kilitli veya beklemede";
                break;
            case Key.H: UseFirstPotion(); break;
            case Key.P: BuyPotion(); break;
            case Key.U: UpgradeEquipped(); break;
            case Key.Z: SelectedSlot = 0; _notice = "Kayıt slotu 1"; break;
            case Key.X: SelectedSlot = 1; _notice = "Kayıt slotu 2"; break;
            case Key.C: SelectedSlot = 2; _notice = "Kayıt slotu 3"; break;
            case Key.F5: SaveNow(SelectedSlot); break;
            case Key.F9: LoadNow(SelectedSlot); break;
            case Key.R when Ended: GetTree().ReloadCurrentScene(); break;
        }
        UpdateHud();
    }

    public bool TryAttack()
    {
        if (Ended || _attackCooldown > 0) return false;
        WeaponDefinition weapon = _weapons.Current;
        _attackCooldown = weapon.CooldownSeconds;
        int damage = _weapons.Damage + _experience.BonusAttack;
        float criticalChance = weapon.CriticalChance + (_skills.Has(SkillKind.Focus) ? 0.14f : 0f);
        if (weapon.Kind == WeaponKind.Sword)
        {
            _combo = _comboWindow > 0 ? (_combo % 3) + 1 : 1;
            _comboWindow = 0.9f;
            damage += (_combo - 1) * 2;
            int facing = _player.GetNode<AnimatedSprite2D>("AnimatedSprite2D").FlipH ? -1 : 1;
            var hitbox = new AttackHitbox
            {
                Name = "MeleeHitbox", Position = _player.Position + new Vector2(facing * 18, 0),
                CollisionLayer = 32, CollisionMask = 64,
                Hit = CombatMath.Roll(damage, criticalChance, new Vector2(facing, -0.15f), _random)
            };
            hitbox.AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(24, 22) } });
            AddChild(hitbox);
            _player.PlayAttack(_combo == 3 ? "combo_down" : "sword_down");
            _notice = $"{_combo}. kombo vuruşu";
        }
        else
        {
            _combo = 0;
            ArenaEnemy? target = NearestEnemy();
            Vector2 direction = target is null ? _player.AimDirection : (target.GlobalPosition - _player.GlobalPosition).Normalized();
            if (direction == Vector2.Zero) direction = Vector2.Right;
            int count = weapon.Projectiles + (_skills.IsBuffed("burst") ? 2 : 0);
            for (int i = 0; i < count; i++)
            {
                float angle = (i - (count - 1) / 2f) * 0.17f;
                SpawnProjectile(direction.Rotated(angle), target, weapon.Homing,
                    CombatMath.Roll(damage, criticalChance, direction, _random));
            }
            _player.PlayAttack(weapon.Kind == WeaponKind.Bow ? "ranged_down" : "magic_down");
            _notice = $"{weapon.Name}: {count} mermi";
        }
        UpdateHud();
        return true;
    }

    public void ForceSpawn() => _spawns.ForceSpawn();

    public bool SelectWeapon(int kind)
    {
        if (!Enum.IsDefined((WeaponKind)kind)) return false;
        _weapons.Equip((WeaponKind)kind);
        _notice = $"Silah: {_weapons.Current.Name}";
        UpdateHud();
        return true;
    }

    public bool UseFirstPotion()
    {
        for (int i = 0; i < InventoryModel.Capacity; i++)
            if (_inventory.Get(i)?.ItemId == "potion") return UseItemAt(i);
        _notice = "İksir yok";
        return false;
    }

    public bool UseItemAt(int index)
    {
        ItemStack? stack = _inventory.Get(index);
        if (stack is null || !ItemCatalog.TryGet(stack.ItemId, out var item)) return false;
        bool used = item.Kind switch
        {
            ItemKind.Potion => _health.Heal(item.Healing) > 0 && _inventory.Consume(index),
            ItemKind.Charm => EquipCharm(),
            _ => false
        };
        if (used) { _inventoryPanel.Refresh(); UpdateHud(); }
        return used;
    }

    public bool DropItemAt(int index)
    {
        ItemStack? stack = _inventory.Drop(index);
        if (stack is null) return false;
        SpawnLoot(_player.Position + new Vector2(20, -8), stack.ItemId, stack.Count);
        if (stack.ItemId == "charm") _weapons.SetEquipmentBonus(0);
        _inventoryPanel.Refresh();
        _notice = $"Bırakıldı: {stack.ItemId}";
        UpdateHud();
        return true;
    }

    public bool BuyPotion() => BuyItem(ItemCatalog.Potion);
    public bool BuyCharm() => BuyItem(ItemCatalog.Charm);

    public bool UpgradeEquipped()
    {
        int ironIndex = FindItem("iron");
        int price = Mathf.Max(1, _weapons.UpgradeCost - (ironIndex >= 0 ? 4 : 0));
        if (!_economy.Spend(price)) { _notice = "Geliştirme için altın yetersiz"; return false; }
        if (ironIndex >= 0) _inventory.Consume(ironIndex);
        _weapons.Upgrade();
        _inventoryPanel.Refresh();
        _notice = $"{_weapons.Current.Name} +{_weapons.UpgradeLevel(_weapons.Equipped)}";
        RefreshShop(); UpdateHud();
        return true;
    }

    public bool UnlockSkillById(int id)
    {
        if (!Enum.IsDefined((SkillKind)id) || !_offers.Contains((SkillKind)id) || !_skills.Unlock((SkillKind)id, _experience)) return false;
        if ((SkillKind)id == SkillKind.Vitality) _health.IncreaseMaximum(10);
        _notice = $"Yetenek açıldı: {SkillCatalog.All.First(s => (int)s.Kind == id).Name}";
        _offers = [];
        _skillPanel.Visible = false;
        RefreshSkills(); UpdateHud();
        return true;
    }

    public bool SaveNow(int slot)
    {
        if (slot is < 0 or > 2 || _health.IsDead) return false;
        var data = new ArenaSaveData
        {
            Slot = slot, Wave = Mathf.Max(1, _spawns.Wave), Completed = Won, MaxHealth = _health.MaxHealth, Health = _health.Current,
            Level = _experience.Level, Xp = _experience.Xp, SkillPoints = _experience.SkillPoints,
            Score = _economy.Score, Gold = _economy.Gold, HighScore = _economy.HighScore,
            Equipped = _weapons.Equipped, EquipmentBonus = _weapons.EquipmentBonus,
            Upgrades = _weapons.ExportUpgrades(), Skills = _skills.Unlocked.ToList(), Inventory = _inventory.Slots.ToList()
        };
        try { _saves.Save(data); _notice = $"Slot {slot + 1} kaydedildi"; UpdateHud(); return true; }
        catch (Exception error) when (error is System.IO.IOException or UnauthorizedAccessException)
        { _notice = "Kayıt yazılamadı"; UpdateHud(); return false; }
    }

    public bool LoadNow(int slot)
    {
        if (!_saves.TryLoad(slot, out ArenaSaveData? data) || data is null) { _notice = "Geçerli kayıt yok"; return false; }
        SelectedSlot = slot;
        _spawns.Stop();
        foreach (ArenaEnemy enemy in _enemies)
            if (IsInstanceValid(enemy)) enemy.QueueFree();
        _enemies.Clear();
        _health.MaxHealth = data.MaxHealth;
        _health.Reset(data.Health);
        _experience.Restore(data.Level, data.Xp, data.SkillPoints);
        _skills.Restore(data.Skills);
        _inventory.Restore(data.Inventory);
        _weapons.Restore(data.Equipped, data.Upgrades, data.EquipmentBonus);
        _economy.Restore(data.Score, data.Gold, Mathf.Max(data.HighScore, _saves.ReadHighScore()));
        _player.Position = new Vector2(48, 120);
        _player.Velocity = Vector2.Zero;
        Won = data.Completed;
        Ended = data.Completed;
        _spawns.StartWave(data.Wave);
        if (data.Completed) { _spawns.Stop(); _autosave.Stop(); }
        else _autosave.Start();
        _inventoryPanel.Refresh();
        RefreshSkills(); RefreshShop();
        _notice = data.Completed ? "KAZANDIN! Kayıt yüklendi, R: yeniden başla" : $"Slot {slot + 1} yüklendi";
        UpdateHud();
        return true;
    }

    private bool EquipCharm()
    {
        _weapons.SetEquipmentBonus(ItemCatalog.Charm.AttackBonus);
        _notice = "+2 saldırı tılsımı kuşanıldı";
        return true;
    }

    private int FindItem(string id)
    {
        for (int i = 0; i < InventoryModel.Capacity; i++) if (_inventory.Get(i)?.ItemId == id) return i;
        return -1;
    }

    private bool BuyItem(ItemDefinition item)
    {
        if (_economy.Gold < item.Price || _inventory.Add(item.Id, 1) != 0)
        { _notice = "Altın yetersiz veya çanta dolu"; return false; }
        _economy.Spend(item.Price);
        _inventoryPanel.Refresh();
        _notice = $"Satın alındı: {item.Name}";
        RefreshShop(); UpdateHud();
        return true;
    }

    private void SpawnEnemy(int tier, Vector2 position)
    {
        var scene = GD.Load<PackedScene>("res://scenes/arena_enemy.tscn");
        var enemy = scene.Instantiate<ArenaEnemy>();
        enemy.Position = position;
        enemy.Configure(tier, _player);
        enemy.Defeated += OnEnemyDefeated;
        AddChild(enemy);
        _enemies.Add(enemy);
    }

    private void OnEnemyDefeated(ArenaEnemy enemy, bool critical)
    {
        _enemies.Remove(enemy);
        _economy.RewardEnemy(_spawns.Wave, critical);
        _experience.Gain(12 * _spawns.Wave);
        _saves.RecordHighScore(_economy.Score);
        string drop = _random.Randf() < 0.3f ? "potion" : "iron";
        SpawnLoot(enemy.Position, drop, 1);
        _notice = $"Düşman yenildi: +XP, +altın ({_economy.Gold})";
        _spawns.NotifyDefeat();
        UpdateHud();
    }

    private void SpawnLoot(Vector2 position, string id, int count)
    {
        var loot = new LootPickup { Name = "Loot", Position = position, ItemId = id, Count = count, CollisionLayer = 16, CollisionMask = 2 };
        loot.AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = 8 } });
        string texture = id switch
        {
            "potion" => "res://assets/module2/inventory/potion.png",
            "charm" => "res://assets/module2/inventory/gold.png",
            _ => "res://assets/module2/inventory/key.png"
        };
        loot.AddChild(new Sprite2D { Texture = GD.Load<Texture2D>(texture) });
        loot.PickedUp += pickup =>
        {
            int left = _inventory.Add(pickup.ItemId, pickup.Count);
            if (left == pickup.Count) { _notice = "Çanta dolu"; return; }
            if (left == 0) pickup.QueueFree();
            else pickup.Count = left;
            _inventoryPanel.Refresh();
            _notice = $"Toplandı: {pickup.ItemId}";
            UpdateHud();
        };
        AddChild(loot);
    }

    private void SpawnProjectile(Vector2 direction, ArenaEnemy? target, bool homing, DamageInfo hit)
    {
        var projectile = GD.Load<PackedScene>("res://scenes/arena_projectile.tscn").Instantiate<ArenaProjectile>();
        projectile.Name = $"ArenaProjectile_{++_projectileSequence}";
        projectile.Position = _player.Position + direction * 16;
        projectile.Direction = direction;
        projectile.Target = target;
        projectile.Homing = homing;
        projectile.Hit = hit;
        AddChild(projectile);
    }

    private ArenaEnemy? NearestEnemy()
        => _enemies.Where(IsInstanceValid).MinBy(e => e.GlobalPosition.DistanceSquaredTo(_player.GlobalPosition));

    private void OnPlayerDamaged(DamageInfo hit, int amount)
    {
        _player.Velocity += hit.Knockback;
        _skills.AddEffect("slow", 1.5f);
        _notice = $"{amount} hasar, kısa yavaşlama";
        UpdateHud();
    }

    private void OnLevelUp(int level)
    {
        _health.IncreaseMaximum(5);
        _offers = _skills.RandomOptions(unchecked((int)_random.Randi()));
        RefreshSkills();
        _skillPanel.Visible = true;
        _notice = $"Seviye {level}! Yetenek seç";
    }

    private void OnWaveCompleted(int wave)
    {
        if (wave >= _spawns.MaximumWaves) { Won = true; SaveNow(SelectedSlot); EndRun(true); return; }
        _spawns.StartWave(wave + 1);
        SaveNow(SelectedSlot);
        _notice = $"Dalga {wave + 1} başladı";
        UpdateHud();
    }

    private void EndRun(bool won)
    {
        if (Ended) return;
        Ended = true;
        Won = won;
        _spawns.Stop();
        _autosave.Stop();
        _saves.RecordHighScore(_economy.Score);
        _notice = won ? "KAZANDIN! R: yeniden başla" : "KAYBETTİN! R: yeniden başla";
        UpdateHud();
    }

    private void UpdateHud()
    {
        if (_status is null) return;
        _status.Text = $"DALGA {_spawns.Wave}/3  CAN {_health.Current}/{_health.MaxHealth}  ALTIN {_economy.Gold}  PUAN {_economy.Score}\n" +
            $"LV {_experience.Level}  {_weapons.Current.Name}+{_weapons.UpgradeLevel(_weapons.Equipped)}  SÜRE {_spawns.SecondsRemaining:0}  {_notice}";
        _healthBar.MaxValue = _health.MaxHealth;
        _healthBar.Value = _health.Current;
        _xpBar.MaxValue = _experience.NextThreshold;
        _xpBar.Value = _experience.Xp;
    }

    private void BuildOverlays()
    {
        CanvasLayer canvas = GetNode<CanvasLayer>("Hud");
        _inventoryPanel = new InventoryPanel { Name = "InventoryPanel", Model = _inventory, Position = new Vector2(7, 58), Visible = false };
        _inventoryPanel.UseRequested += index => UseItemAt(index);
        _inventoryPanel.DropRequested += index => DropItemAt(index);
        canvas.AddChild(_inventoryPanel);

        _shopPanel = new PanelContainer { Name = "ShopPanel", Position = new Vector2(8, 55), Visible = false };
        var shop = new VBoxContainer();
        _shopPanel.AddChild(shop);
        _shopStatus = new Label(); shop.AddChild(_shopStatus);
        AddShopButton(shop, "İksir (12 altın)", () => BuyPotion());
        AddShopButton(shop, "Tılsım (35 altın)", () => BuyCharm());
        AddShopButton(shop, "Silah geliştir (U)", () => UpgradeEquipped());
        canvas.AddChild(_shopPanel);

        _skillPanel = new PanelContainer { Name = "SkillPanel", Position = new Vector2(8, 26), Visible = false };
        var skills = new VBoxContainer();
        _skillPanel.AddChild(skills);
        _skillStatus = new Label(); skills.AddChild(_skillStatus);
        foreach (SkillDefinition definition in SkillCatalog.All)
        {
            SkillKind kind = definition.Kind;
            var button = new Button { CustomMinimumSize = new Vector2(190, 19) };
            button.AddThemeFontSizeOverride("font_size", 8);
            button.Pressed += () => UnlockSkillById((int)kind);
            skills.AddChild(button);
            _skillButtons[kind] = button;
        }
        canvas.AddChild(_skillPanel);
        RefreshShop(); RefreshSkills();
    }

    private static void AddShopButton(VBoxContainer parent, string text, System.Action action)
    {
        var button = new Button { Text = text };
        button.Pressed += action;
        parent.AddChild(button);
    }

    private void RefreshShop()
    {
        if (_shopStatus is null) return;
        _shopStatus.Text = $"MAĞAZA | Altın: {_economy.Gold}\n{_weapons.Current.Name} geliştirme: {_weapons.UpgradeCost} (-4 demir)";
    }

    private void RefreshSkills()
    {
        if (_skillStatus is null) return;
        _skillStatus.Text = $"YETENEK AĞACI | Puan: {_experience.SkillPoints}";
        foreach (SkillDefinition definition in SkillCatalog.All)
        {
            Button button = _skillButtons[definition.Kind];
            bool unlocked = _skills.Has(definition.Kind);
            button.Text = unlocked ? $"✓ {definition.Name}" : $"{definition.Name}{(definition.Prerequisite is null ? "" : " ← " + definition.Prerequisite)}";
            button.Disabled = unlocked || _experience.SkillPoints == 0 || !_offers.Contains(definition.Kind);
        }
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
}
