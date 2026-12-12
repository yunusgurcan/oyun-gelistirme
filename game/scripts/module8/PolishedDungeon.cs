#nullable enable
using Godot;

public partial class PolishedDungeon : Node2D
{
    public DungeonGame Game { get; private set; } = null!;
    public Module8Audio Audio { get; private set; } = null!;
    public Module8Effects Effects { get; private set; } = null!;
    public Module8Settings Settings { get; private set; } = null!;
    public bool InMenu => _menuBackdrop.Visible;
    private CanvasLayer _canvas = null!;
    private Control _root = null!;
    private ColorRect _menuBackdrop = null!;
    private NinePatchRect _menuPanel = null!;
    private VBoxContainer _menuContent = null!;
    private NinePatchRect _settingsPanel = null!;
    private VBoxContainer _settingsContent = null!;
    private Label _healthText = null!;
    private Label _manaText = null!;
    private Label _coinText = null!;
    private Label _questText = null!;
    private Label _toast = null!;
    private ProgressBar _healthBar = null!;
    private ProgressBar _manaBar = null!;
    private ProgressBar _bossBar = null!;
    private ColorRect _fade = null!;
    private ColorRect _scanlines = null!;
    private string? _waitingKey;
    private bool _started;
    private bool _pausedByMenu;
    private bool _settingsFromPause;
    private float _toastTime;
    private readonly Dictionary<string, Button> _bindingButtons = new();
    private float _mana = 100;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        Settings = Module8Settings.Load();
        Settings.ApplyInputMap();
        Audio = new Module8Audio { Name = "AudioManager", ProcessMode = ProcessModeEnum.Always };
        AddChild(Audio);
        Audio.Apply(Settings);
        Game = GD.Load<PackedScene>("res://scenes/module7_dungeon.tscn").Instantiate<DungeonGame>();
        Game.ShowLegacyHud = false;
        Game.UseRemappableControls = true;
        Game.ProcessMode = ProcessModeEnum.Pausable;
        AddChild(Game);
        Effects = new Module8Effects { Name = "Effects", ProcessMode = ProcessModeEnum.Pausable };
        AddChild(Effects);
        Effects.ReducedMotion = Settings.ReducedMotion;
        Effects.Attach(Game);
        Game.DungeonStarted += () => { Effects.Attach(Game); _mana = 100; };
        Game.PlayerDamaged += OnPlayerDamaged;
        Game.EnemyHit += (position, kind) => { Effects.EnemyHurt(position); Audio.PlayWorld("hit", position); };
        Game.EnemyKilled += (position, kind) => { Effects.Death(position, kind == EnemyKind.Boss); Audio.PlayWorld(kind == EnemyKind.Boss ? "boss" : "hit", position); };
        Game.LootCollected += position => { Effects.Collect(position); Audio.PlayWorld("collect", position); };
        Game.QuestCompleted += () => { Effects.Magic(Game.Player.GlobalPosition); Audio.PlayUi("quest"); };
        Game.Victory += () => { Audio.PlayUi("quest"); ShowToast(T("Zindan tamamlandı!", "Dungeon complete!")); OpenPause(); };
        Game.Notice += text => ShowToast(LocalizeNotice(text));
        BuildUi();
        ApplyDisplay();
        ShowMainMenu();
    }

    private void BuildUi()
    {
        _canvas = new CanvasLayer { Name = "PolishedUi", ProcessMode = ProcessModeEnum.Always };
        AddChild(_canvas);
        var pixelTheme = new Theme { DefaultFont = GD.Load<Font>("res://assets/module8/ui/pixel_font.fnt"), DefaultFontSize = 9 };
        _root = new Control { Name = "ResponsiveRoot", AnchorRight = 1, AnchorBottom = 1, MouseFilter = Control.MouseFilterEnum.Ignore, Theme = pixelTheme };
        _canvas.AddChild(_root);

        var hud = NinePanel("panel", 0, 0, 1, 0, 0, 0, 0, 34);
        hud.Name = "Hud"; _root.AddChild(hud);
        var row = new HBoxContainer { AnchorRight = 1, AnchorBottom = 1, OffsetLeft = 5, OffsetTop = 4, OffsetRight = -5, OffsetBottom = -3 };
        row.AddThemeConstantOverride("separation", 3); hud.AddChild(row);
        row.AddChild(Icon("heart"));
        var healthColumn = new VBoxContainer { CustomMinimumSize = new Vector2(65, 0) }; row.AddChild(healthColumn);
        _healthText = SmallLabel("CAN 65/65"); healthColumn.AddChild(_healthText);
        _healthBar = Bar(new Color("df6376"), 63); healthColumn.AddChild(_healthBar);
        row.AddChild(Icon("mana"));
        var manaColumn = new VBoxContainer { CustomMinimumSize = new Vector2(54, 0) }; row.AddChild(manaColumn);
        _manaText = SmallLabel("ENERJİ 100"); manaColumn.AddChild(_manaText);
        _manaBar = Bar(new Color("5dc7d4"), 50); manaColumn.AddChild(_manaBar);
        row.AddChild(Icon("coin"));
        _coinText = SmallLabel("0"); row.AddChild(_coinText);

        _bossBar = Bar(new Color("c95784"), 120);
        _bossBar.Name = "BossBar"; _bossBar.AnchorLeft = 0.5f; _bossBar.AnchorRight = 0.5f;
        _bossBar.OffsetLeft = -60; _bossBar.OffsetRight = 60; _bossBar.OffsetTop = 36; _bossBar.OffsetBottom = 43;
        _bossBar.Visible = false; _root.AddChild(_bossBar);

        var questPanel = NinePanel("panel", 0, 1, 1, 1, 0, -20, 0, 0);
        questPanel.Name = "QuestPanel"; _root.AddChild(questPanel);
        _questText = SmallLabel(""); _questText.AnchorRight = 1; _questText.OffsetLeft = 5; _questText.OffsetRight = -5; _questText.OffsetTop = 3;
        questPanel.AddChild(_questText);
        var slots = new HBoxContainer { Name = "ActionSlots", AnchorLeft = 1, AnchorRight = 1, AnchorTop = 1, AnchorBottom = 1,
            OffsetLeft = -52, OffsetRight = -3, OffsetTop = -46, OffsetBottom = -23 };
        _root.AddChild(slots);
        AddSlot(slots, "sword", "1"); AddSlot(slots, "mana", "2");
        _toast = SmallLabel(""); _toast.AnchorLeft = 0.02f; _toast.AnchorRight = 0.98f; _toast.AnchorTop = 0.66f; _toast.AnchorBottom = 0.66f;
        _toast.AutowrapMode = TextServer.AutowrapMode.WordSmart; _toast.HorizontalAlignment = HorizontalAlignment.Center;
        _toast.AddThemeColorOverride("font_color", new Color("f3e1b0")); _root.AddChild(_toast);

        _scanlines = new ColorRect { Name = "RetroOverlay", AnchorRight = 1, AnchorBottom = 1, MouseFilter = Control.MouseFilterEnum.Ignore };
        _scanlines.Material = new ShaderMaterial { Shader = GD.Load<Shader>("res://assets/module8/shaders/retro_scanlines.gdshader") };
        _root.AddChild(_scanlines);
        _fade = new ColorRect { Name = "ScreenFade", AnchorRight = 1, AnchorBottom = 1, Color = Colors.Black, Modulate = new Color(1, 1, 1, 0), MouseFilter = Control.MouseFilterEnum.Ignore };
        _root.AddChild(_fade);

        _menuBackdrop = new ColorRect { Name = "MenuBackdrop", Color = new Color(0.015f, 0.025f, 0.05f, 0.88f), AnchorRight = 1, AnchorBottom = 1, MouseFilter = Control.MouseFilterEnum.Stop };
        _root.AddChild(_menuBackdrop);
        _menuPanel = NinePanel("panel", 0.5f, 0.5f, 0.5f, 0.5f, -105, -72, 105, 72);
        _menuBackdrop.AddChild(_menuPanel);
        _menuContent = new VBoxContainer { AnchorRight = 1, AnchorBottom = 1, OffsetLeft = 10, OffsetTop = 8, OffsetRight = -10, OffsetBottom = -8 };
        _menuContent.AddThemeConstantOverride("separation", 2); _menuPanel.AddChild(_menuContent);

        _settingsPanel = NinePanel("panel", 0.5f, 0.5f, 0.5f, 0.5f, -138, -78, 138, 78);
        _settingsPanel.Name = "SettingsPanel"; _settingsPanel.Visible = false; _menuBackdrop.AddChild(_settingsPanel);
        var scroll = new ScrollContainer { AnchorRight = 1, AnchorBottom = 1, OffsetLeft = 8, OffsetTop = 6, OffsetRight = -8, OffsetBottom = -6 };
        _settingsPanel.AddChild(scroll);
        _settingsContent = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _settingsContent.AddThemeConstantOverride("separation", 3); scroll.AddChild(_settingsContent);
        RefreshMenu(false);
        ApplyAccessibility();
    }

    private static NinePatchRect NinePanel(string texture, float left, float top, float right, float bottom, float offsetLeft, float offsetTop, float offsetRight, float offsetBottom)
    {
        return new NinePatchRect
        {
            Texture = GD.Load<Texture2D>($"res://assets/module8/ui/{texture}.png"),
            PatchMarginLeft = 4, PatchMarginTop = 4, PatchMarginRight = 4, PatchMarginBottom = 4,
            AxisStretchHorizontal = NinePatchRect.AxisStretchMode.Tile, AxisStretchVertical = NinePatchRect.AxisStretchMode.Tile,
            AnchorLeft = left, AnchorTop = top, AnchorRight = right, AnchorBottom = bottom,
            OffsetLeft = offsetLeft, OffsetTop = offsetTop, OffsetRight = offsetRight, OffsetBottom = offsetBottom,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
    }

    private static TextureRect Icon(string name) => new() { Texture = GD.Load<Texture2D>($"res://assets/module8/ui/{name}.png"), CustomMinimumSize = new Vector2(9, 9), StretchMode = TextureRect.StretchModeEnum.KeepCentered, MouseFilter = Control.MouseFilterEnum.Ignore };
    private static void AddSlot(HBoxContainer slots, string icon, string number)
    {
        var slot = NinePanel("slot", 0, 0, 0, 0, 0, 0, 23, 23);
        slot.CustomMinimumSize = new Vector2(23, 23); slots.AddChild(slot);
        var art = Icon(icon); art.Position = new Vector2(6, 3); slot.AddChild(art);
        var label = SmallLabel(number); label.Position = new Vector2(2, 12); slot.AddChild(label);
    }
    private static Label SmallLabel(string text)
    {
        var label = new Label { Text = text, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontOverride("font", GD.Load<Font>("res://assets/module8/ui/pixel_font.fnt"));
        label.AddThemeFontSizeOverride("font_size", 9);
        label.AddThemeColorOverride("font_color", new Color("e5e8d7"));
        return label;
    }
    private static ProgressBar Bar(Color fill, float width)
    {
        var bar = new ProgressBar { CustomMinimumSize = new Vector2(width, 6), MaxValue = 100, Value = 100, ShowPercentage = false, MouseFilter = Control.MouseFilterEnum.Ignore };
        bar.AddThemeStyleboxOverride("background", new StyleBoxFlat { BgColor = new Color("15212b") });
        bar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = fill });
        return bar;
    }

    private Button MenuButton(string caption, Action action)
    {
        var button = new Button { Text = caption, CustomMinimumSize = new Vector2(0, 17), FocusMode = Control.FocusModeEnum.All };
        button.AddThemeFontOverride("font", GD.Load<Font>("res://assets/module8/ui/pixel_font.fnt"));
        button.AddThemeFontSizeOverride("font_size", 10);
        button.AddThemeStyleboxOverride("normal", ButtonStyle(Colors.White));
        button.AddThemeStyleboxOverride("hover", ButtonStyle(new Color("b9e7e0")));
        button.AddThemeStyleboxOverride("pressed", ButtonStyle(new Color("77b4b7")));
        button.AddThemeColorOverride("font_color", Settings.HighContrast ? Colors.White : new Color("e5e8d7"));
        button.Pressed += () => { Audio.PlayUi(); action(); };
        return button;
    }
    private static StyleBoxTexture ButtonStyle(Color color) => new()
    {
        Texture = GD.Load<Texture2D>("res://assets/module8/ui/button.png"), ModulateColor = color,
        TextureMarginLeft = 4, TextureMarginTop = 4, TextureMarginRight = 4, TextureMarginBottom = 4,
        AxisStretchHorizontal = StyleBoxTexture.AxisStretchMode.Tile, AxisStretchVertical = StyleBoxTexture.AxisStretchMode.Tile,
        ContentMarginLeft = 4, ContentMarginRight = 4
    };

    private void RefreshMenu(bool pause)
    {
        foreach (Node child in _menuContent.GetChildren()) { _menuContent.RemoveChild(child); child.QueueFree(); }
        var title = SmallLabel(pause ? T("DURAKLATILDI", "PAUSED") : T("YILDIZ ZİNDANI", "STAR DUNGEON"));
        title.HorizontalAlignment = HorizontalAlignment.Center; title.AddThemeFontSizeOverride("font_size", 15);
        title.AddThemeColorOverride("font_color", new Color("efd079")); _menuContent.AddChild(title);
        _menuContent.AddChild(SmallLabel(T("Piksel macerası • Modül 8", "Pixel adventure • Module 8")));
        _menuContent.AddChild(MenuButton(pause ? T("Devam Et", "Resume") : T("Oyuna Başla", "Start Game"), () => { if (pause) Resume(); else StartGame(); }));
        _menuContent.AddChild(MenuButton(T("Ayarlar", "Settings"), () => OpenSettings(pause)));
        if (pause)
        {
            _menuContent.AddChild(MenuButton(T("Yeniden Başlat", "Restart"), () => { Game.StartDungeon(Game.Seed); Resume(); }));
            _menuContent.AddChild(MenuButton(T("Ana Menü", "Main Menu"), ShowMainMenu));
        }
        _menuContent.AddChild(MenuButton(T("Çıkış", "Quit"), () => GetTree().Quit()));
    }

    private void ShowMainMenu()
    {
        _started = false; _pausedByMenu = false; _menuBackdrop.Visible = true; _menuPanel.Visible = true; _settingsPanel.Visible = false;
        RefreshMenu(false); GetTree().Paused = true; Audio.PlayMenu();
    }

    private void StartGame()
    {
        Game.StartDungeon(Game.Seed);
        _started = true; _pausedByMenu = false; _menuBackdrop.Visible = false;
        GetTree().Paused = false; Audio.PlayBattle(); FadeIn();
    }

    public void OpenPause()
    {
        if (!_started) return;
        _pausedByMenu = true; _menuBackdrop.Visible = true; _menuPanel.Visible = true; _settingsPanel.Visible = false;
        RefreshMenu(true); GetTree().Paused = true; Audio.PlayMenu();
    }

    public void Resume()
    {
        _pausedByMenu = false; _menuBackdrop.Visible = false; _settingsPanel.Visible = false;
        GetTree().Paused = false; Audio.PlayBattle(); FadeIn();
    }

    private void FadeIn()
    {
        if (Settings.ReducedMotion) return;
        _fade.Modulate = Colors.White;
        CreateTween().TweenProperty(_fade, "modulate:a", 0f, 0.3f);
    }

    private void OpenSettings(bool fromPause)
    {
        _settingsFromPause = fromPause; _menuPanel.Visible = false; _settingsPanel.Visible = true;
        RefreshSettings();
    }

    private void RefreshSettings()
    {
        foreach (Node child in _settingsContent.GetChildren()) { _settingsContent.RemoveChild(child); child.QueueFree(); }
        _bindingButtons.Clear();
        _settingsContent.AddChild(SmallLabel(T("AYARLAR", "SETTINGS")));
        AddSlider(T("Ana Ses", "Master"), Settings.Master, value => Settings.Master = value);
        AddSlider(T("Müzik", "Music"), Settings.Music, value => Settings.Music = value);
        AddSlider(T("Efekt", "SFX"), Settings.Sfx, value => Settings.Sfx = value);
        AddToggle(T("Tam ekran", "Fullscreen"), Settings.Fullscreen, value => Settings.Fullscreen = value);
        AddToggle(T("Yüksek kontrast", "High contrast"), Settings.HighContrast, value => Settings.HighContrast = value);
        AddToggle(T("Azaltılmış hareket", "Reduced motion"), Settings.ReducedMotion, value => Settings.ReducedMotion = value);
        AddToggle(T("Retro ekran filtresi", "Retro screen filter"), Settings.RetroFilter, value => Settings.RetroFilter = value);
        AddOption(T("Çözünürlük", "Resolution"), new[] { "640×360", "960×540", "1280×720" }, Settings.Resolution, index => Settings.Resolution = index);
        AddOption(T("Dil", "Language"), new[] { "Türkçe", "English" }, Settings.Language == "en" ? 1 : 0, index => Settings.Language = index == 1 ? "en" : "tr");
        _settingsContent.AddChild(SmallLabel(T("Tuşlar (seç, sonra yeni tuşa bas)", "Keys (select, then press a key)")));
        foreach (string action in Module8Settings.Defaults.Keys)
        {
            string captured = action;
            Button button = MenuButton($"{ActionName(action)}: {(Key)Settings.Keys[action]}", () => { _waitingKey = captured; _bindingButtons[captured].Text = T("Yeni tuşa bas…", "Press a new key…"); });
            _bindingButtons[action] = button;
            _settingsContent.AddChild(button);
        }
        _settingsContent.AddChild(MenuButton(T("Geri", "Back"), () => { _waitingKey = null; _settingsPanel.Visible = false; _menuPanel.Visible = true; RefreshMenu(_settingsFromPause); }));
    }

    private void AddSlider(string title, float value, Action<float> apply)
    {
        var row = new HBoxContainer(); _settingsContent.AddChild(row);
        var label = SmallLabel(title); label.CustomMinimumSize = new Vector2(76, 0); row.AddChild(label);
        var slider = new HSlider { MinValue = 0, MaxValue = 1, Step = .05, Value = value, CustomMinimumSize = new Vector2(150, 12), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        slider.ValueChanged += changed => { apply((float)changed); SaveSettings(); }; row.AddChild(slider);
    }
    private void AddToggle(string title, bool value, Action<bool> apply)
    {
        var toggle = new CheckButton { Text = title, ButtonPressed = value };
        toggle.AddThemeFontOverride("font", GD.Load<Font>("res://assets/module8/ui/pixel_font.fnt"));
        toggle.AddThemeFontSizeOverride("font_size", 9);
        toggle.Toggled += changed => { apply(changed); SaveSettings(); }; _settingsContent.AddChild(toggle);
    }
    private void AddOption(string title, string[] values, int selected, Action<int> apply)
    {
        var row = new HBoxContainer(); _settingsContent.AddChild(row);
        var label = SmallLabel(title); label.CustomMinimumSize = new Vector2(76, 0); row.AddChild(label);
        var option = new OptionButton { CustomMinimumSize = new Vector2(150, 16) };
        option.AddThemeFontOverride("font", GD.Load<Font>("res://assets/module8/ui/pixel_font.fnt"));
        foreach (string text in values) option.AddItem(text);
        option.Select(selected);
        option.ItemSelected += index => { apply((int)index); SaveSettings(); if (title == T("Dil", "Language")) RefreshSettings(); };
        row.AddChild(option);
    }

    private void SaveSettings()
    {
        Settings.Save(); Settings.ApplyInputMap(); Audio.Apply(Settings); Effects.ReducedMotion = Settings.ReducedMotion;
        ApplyDisplay();
        ApplyAccessibility();
    }

    private void ApplyAccessibility()
    {
        if (_scanlines.Material is ShaderMaterial material)
            material.SetShaderParameter("strength", !Settings.RetroFilter || Settings.HighContrast ? 0f : Settings.ReducedMotion ? 0.04f : 0.11f);
        foreach (Label label in _root.FindChildren("*", "Label", true, false).OfType<Label>())
        {
            label.AddThemeColorOverride("font_color", Settings.HighContrast ? Colors.White : new Color("e5e8d7"));
            if (Settings.HighContrast && label != _toast) label.AddThemeFontSizeOverride("font_size", 10);
        }
        _healthBar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = Settings.HighContrast ? new Color("fff06b") : new Color("df6376") });
        _manaBar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = Settings.HighContrast ? Colors.White : new Color("5dc7d4") });
    }

    private void ApplyDisplay()
    {
        if (DisplayServer.GetName() == "headless") return;
        Vector2I[] sizes = { new(640, 360), new(960, 540), new(1280, 720) };
        DisplayServer.WindowSetMode(Settings.Fullscreen ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
        if (!Settings.Fullscreen) DisplayServer.WindowSetSize(sizes[Settings.Resolution]);
    }

    private string ActionName(string action) => action switch
    {
        "move_up" => T("Yukarı", "Up"), "move_down" => T("Aşağı", "Down"),
        "move_left" => T("Sol", "Left"), "move_right" => T("Sağ", "Right"),
        "attack" => T("Saldırı", "Attack"), "magic" => T("Büyü", "Magic"), "interact" => T("Etkileşim", "Interact"),
        "journal" => T("Günlük", "Journal"), "restart" => T("Yeniden", "Restart"),
        _ => T("Yeni tohum", "New seed")
    };
    private string T(string turkish, string english) => Settings.Language == "en" ? english : turkish;

    private string LocalizeNotice(string message)
    {
        if (Settings.Language != "en") return message;
        if (message.StartsWith("Bilge [E]")) return "Sage [E]: quest • WASD: move • Space: attack • Q: magic • Esc: menu";
        if (message.StartsWith("GÜNLÜK")) return $"JOURNAL • {EnglishQuestStatus()} • Gold {Game.Coins}";
        if (message.StartsWith("Seviye")) return $"Level {Game.PlayerLevel}! Health and attack increased.";
        if (message.StartsWith("Hazine")) return "Treasure +5 gold";
        if (message.StartsWith("Muhafız yenildi")) return "Guardian defeated! Return to the sage.";
        if (message.StartsWith("Yenildin")) return "You fell. Press R to retry this seed.";
        if (message.StartsWith("Zindan tamamlandı")) return "Dungeon complete! N: new seed • R: retry";
        if (message.StartsWith("Bilge: Başardın")) return "Sage: Well done! +50 gold and +30 health. Exit open.";
        if (message.StartsWith("Bilge: Çıkış")) return "Sage: The exit is in the guardian's room.";
        if (message.StartsWith("Bilge: Muhafız")) return "Sage: Defeat three foes and the guardian. [1] Accept [2] Later";
        if (message.StartsWith("Bilge: Cesur")) return "Sage: Brave choice. Return when you succeed.";
        if (message.StartsWith("Bilge: Hazır")) return "Sage: Speak to me when you are ready.";
        if (message.StartsWith("Bilge:")) return $"Sage: {EnglishQuestStatus()}";
        return message;
    }

    private string EnglishQuestStatus() => !Game.Quest.Accepted ? "talk to the sage" : Game.Quest.RewardClaimed ? "complete • find the exit"
        : $"{Math.Min(Game.Quest.Kills, 3)}/3 foes • guardian: {(Game.Quest.BossDefeated ? "down" : "alive")}";

    private void ShowToast(string text)
    {
        if (_toast == null) return;
        _toast.Text = text; _toastTime = 3.5f;
        _toast.Modulate = Colors.White;
        if (!Settings.ReducedMotion) { _toast.Scale = new Vector2(1.06f, 1.06f); CreateTween().TweenProperty(_toast, "scale", Vector2.One, 0.16f); }
    }

    private void OnPlayerDamaged(int amount, int remaining)
    {
        Effects.PlayerHurt(Game.Player.GlobalPosition, amount);
        Audio.PlayWorld(remaining == 0 ? "death" : "hit", Game.Player.GlobalPosition);
    }

    public override void _Process(double delta)
    {
        if (Game == null || _healthText == null) return;
        _healthText.Text = $"{T("CAN", "HP")} {Game.PlayerHealth}/{DungeonBalance.PlayerMaxHealth(Game.PlayerLevel)}";
        _healthBar.MaxValue = DungeonBalance.PlayerMaxHealth(Game.PlayerLevel); _healthBar.Value = Game.PlayerHealth;
        if (_started && !_pausedByMenu && !Game.Won) _mana = Mathf.Min(100, _mana + (float)delta * 7);
        _manaBar.Value = _mana;
        _manaText.Text = $"MANA {(int)_mana}";
        _coinText.Text = Game.Coins.ToString();
        _questText.Text = Settings.Language == "en" ? $"Quest: {EnglishQuestStatus()}" : Game.Quest.Status;
        DungeonEnemy? boss = Game.Enemies.FirstOrDefault(enemy => enemy.Kind == EnemyKind.Boss);
        _bossBar.Visible = boss != null && _started;
        if (boss != null) { _bossBar.MaxValue = boss.Stats.Health; _bossBar.Value = boss.Health; }
        _toastTime = Mathf.Max(0, _toastTime - (float)delta);
        if (_toastTime == 0) _toast.Text = "";
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo) return;
        if (_waitingKey != null)
        {
            if (key.Keycode == Key.Escape) { _waitingKey = null; RefreshSettings(); return; }
            string action = _waitingKey;
            _waitingKey = null;
            long previous = Settings.Keys[action];
            string? conflict = Settings.Keys.FirstOrDefault(pair => pair.Key != action && pair.Value == (long)key.Keycode).Key;
            if (conflict != null) Settings.Keys[conflict] = previous;
            Settings.Keys[action] = (long)key.Keycode;
            SaveSettings(); RefreshSettings();
            GetViewport().SetInputAsHandled();
            return;
        }
        if (_started && !_pausedByMenu && !_settingsPanel.Visible && @event.IsActionPressed("magic") && _mana >= 35)
        {
            _mana -= 35;
            Effects.Magic(Game.Player.GlobalPosition);
            Audio.PlayWorld("quest", Game.Player.GlobalPosition);
            foreach (DungeonEnemy enemy in Game.Enemies.ToArray())
                if (enemy.State != EnemyState.Death && enemy.GlobalPosition.DistanceTo(Game.Player.GlobalPosition) < 54)
                    enemy.Hurt(DungeonBalance.PlayerDamage(Game.PlayerLevel) + 4, Game.Player.GlobalPosition);
            GetViewport().SetInputAsHandled();
            return;
        }
        if (key.Keycode == Key.Escape)
        {
            if (_settingsPanel.Visible) { _settingsPanel.Visible = false; _menuPanel.Visible = true; RefreshMenu(_settingsFromPause); }
            else if (_pausedByMenu) Resume();
            else if (_started) OpenPause();
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _ExitTree()
    {
        GetTree().Paused = false;
        Engine.TimeScale = 1;
    }
}
