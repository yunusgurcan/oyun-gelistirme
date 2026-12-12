using Godot;

public partial class Module8Verifier : Node
{
    public override async void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        try
        {
            VerifySettings();
            VerifyAssets();
            PackedScene scene = GD.Load<PackedScene>("res://scenes/module8_polished_dungeon.tscn");
            var polished = scene.Instantiate<PolishedDungeon>();
            AddChild(polished);
            Check(polished.InMenu && GetTree().Paused, "main menu pauses game");
            Check(polished.Game.GetNode<CanvasLayer>("LegacyHud").Visible == false, "replaced HUD");
            Check(AudioServer.GetBusIndex("Music") >= 0 && AudioServer.GetBusIndex("SFX") >= 0, "audio buses");
            Check(polished.GetNode("PolishedUi/ResponsiveRoot/Hud") is NinePatchRect, "responsive HUD");
            Check(polished.GetNode("PolishedUi/ResponsiveRoot/ActionSlots") is HBoxContainer, "inventory art");
            Button settingsButton = polished.FindChildren("*", "Button", true, false).OfType<Button>().First(button => button.Text.Contains("Ayarlar") || button.Text.Contains("Settings"));
            settingsButton.EmitSignal(Button.SignalName.Pressed);
            Check(polished.GetNode<Control>("PolishedUi/ResponsiveRoot/MenuBackdrop/SettingsPanel").Visible, "settings view");
            Button backButton = polished.FindChildren("*", "Button", true, false).OfType<Button>().First(button => button.Text.Contains("Geri") || button.Text.Contains("Back"));
            backButton.EmitSignal(Button.SignalName.Pressed);
            Button start = polished.FindChildren("*", "Button", true, false).OfType<Button>().First(button => button.Text.Contains("Başla") || button.Text.Contains("Start"));
            start.EmitSignal(Button.SignalName.Pressed);
            Check(!polished.InMenu && !GetTree().Paused, "start game");
            polished.OpenPause();
            Check(polished.InMenu && GetTree().Paused, "pause game");
            polished.Resume();
            Check(!polished.InMenu && !GetTree().Paused, "resume game");
            int health = polished.Game.PlayerHealth;
            polished.Game.HurtPlayer(5);
            Check(polished.Game.PlayerHealth < health, "damage feedback event");
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            Check(polished.Effects.GetChildCount() > 0, "particle and light effects");
            DungeonEnemy boss = polished.Game.Enemies.Single(enemy => enemy.Kind == EnemyKind.Boss);
            boss.Hurt(9999, polished.Game.Player.GlobalPosition);
            Check(polished.Effects.GetChildren().OfType<GpuParticles2D>().Any(), "boss GPU explosion");
            GD.Print("MODUL8_OK UI, settings, audio, menu, pause, HUD, VFX");
            GetTree().Paused = false; Engine.TimeScale = 1;
            polished.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree().CreateTimer(0.25, true, false, true), SceneTreeTimer.SignalName.Timeout);
            GC.Collect(); GC.WaitForPendingFinalizers();
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GetTree().Paused = false; Engine.TimeScale = 1;
            GD.PushError($"MODUL8_FAIL {exception}"); GetTree().Quit(1);
        }
    }

    private static void Check(bool okay, string message)
    {
        if (!okay) throw new Exception(message);
    }

    private static void VerifySettings()
    {
        string path = ProjectSettings.GlobalizePath("user://module8_verifier_settings.json");
        var settings = new Module8Settings { Master = 2, Music = -1, Language = "xx", Resolution = 99 };
        settings.Keys["attack"] = (long)Key.F;
        settings.Save(path);
        Module8Settings loaded = Module8Settings.Load(path);
        Check(loaded.Master == 1 && loaded.Music == 0 && loaded.Language == "tr" && loaded.Resolution == 2, "settings validation");
        Check(loaded.Keys["attack"] == (long)Key.F && loaded.Keys.ContainsKey("magic"), "key binding persistence");
        loaded.ApplyInputMap();
        Check(InputMap.HasAction("attack") && InputMap.HasAction("magic"), "input map");
    }

    private static void VerifyAssets()
    {
        Check(GD.Load<Font>("res://assets/module8/ui/pixel_font.fnt") != null, "bitmap pixel font");
        foreach (string name in new[] { "panel", "button", "slot", "heart", "mana", "coin", "sword", "sound", "spark" })
            Check(GD.Load<Texture2D>($"res://assets/module8/ui/{name}.png") != null, $"UI asset {name}");
        foreach (string name in new[] { "menu_loop", "battle_loop", "hit", "collect", "quest", "death", "ui", "boss" })
            Check(GD.Load<AudioStream>($"res://assets/module8/audio/{name}.wav") != null, $"audio asset {name}");
        foreach (string name in new[] { "damage_flash", "pixel_outline", "retro_scanlines" })
            Check(GD.Load<Shader>($"res://assets/module8/shaders/{name}.gdshader") != null, $"shader {name}");
    }
}
