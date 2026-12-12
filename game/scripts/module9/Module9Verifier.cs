#nullable enable
using Godot;

namespace Module9;

public partial class Module9Verifier : Node
{
    public override async void _Ready()
    {
        try
        {
            VerifyContracts();
            VerifyData();
            VerifyServices();
            VerifyPool();
            PackedScene scene = GD.Load<PackedScene>("res://scenes/module9_modular_arena.tscn");
            var arena = scene.Instantiate<ModularArena>();
            AddChild(arena);
            VerifyArena(arena);
            PoolBenchmark result = arena.RunBenchmark();
            Check(result.DirectBytes > result.PooledBytes && result.ObjectsCreated == 64, "pool allocation comparison");
            GD.Print($"MODUL9_BENCH {result.Summary}");
            arena.QueueFree();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            Check(((EventBus)GameServices.Instance.Events).ListenerCount == 0, "event subscriptions released");
            GD.Print("MODUL9_OK contracts, data, services, pools, arena, save, events");
            await ToSignal(GetTree().CreateTimer(0.25), SceneTreeTimer.SignalName.Timeout);
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError($"MODUL9_FAIL {exception}");
            GetTree().Quit(1);
        }
    }

    private static void VerifyContracts()
    {
        var events = new EventBus();
        int seen = 0;
        IDisposable handle = events.Subscribe<SpawnEvent>(_ => seen++);
        events.Publish(new SpawnEvent("test", Vector2.Zero));
        Check(seen == 1 && events.ListenerCount == 1, "observer event");
        handle.Dispose(); handle.Dispose();
        events.Publish(new SpawnEvent("test", Vector2.Zero));
        Check(seen == 1 && events.ListenerCount == 0, "observer unsubscribe");
        Check(new BonusDamageDecorator(new FlatDamagePolicy(), 3).Resolve(4) == 7, "damage decorator");
    }

    private static void VerifyData()
    {
        Check(JsonBalance.Load("res://data/module9/balance.json").Valid, "JSON balance");
        foreach (string id in new[] { "player", "melee", "ranged" })
            Check(DefinitionLoader.Require<ActorDefinition>($"res://data/module9/{id}.tres", data => data.Valid).Valid, $"actor {id}");
        foreach (string id in new[] { "sword", "bow" })
            Check(DefinitionLoader.Require<WeaponData>($"res://data/module9/{id}.tres", data => data.Valid).Valid, $"weapon {id}");
        Check(DefinitionLoader.Require<AbilityData>("res://data/module9/pulse.tres", data => data.Valid).Valid, "ability");
        Check(!new ActorDefinition { MaxHealth = 0 }.Valid && !new WeaponData { Damage = 0 }.Valid, "resource validation");
        Check(!new JsonBalance { SpawnInterval = 0 }.Valid && !new SessionSnapshot { Version = 99 }.Valid, "serialized validation");
    }

    private void VerifyServices()
    {
        GameServices services = GameServices.Instance ?? throw new InvalidOperationException("autoload ready");
        Check(services.Scenes.CanOpen("res://scenes/module9_modular_arena.tscn"), "scene manager valid scene");
        Check(!services.Scenes.CanOpen("res://scenes/absent.tscn"), "scene manager missing scene");
        var state = new SessionState(); state.Reset(3); state.AddScore(20); state.NextWave();
        Check(state.Wave == 4 && state.Score == 20 && state.HighScore == 20, "session state");
        var saves = new SessionSaveManager(ProjectSettings.GlobalizePath("user://module9_verifier_session.json"));
        saves.Save(new SessionSnapshot { Wave = 4, Score = 20, HighScore = 30, Health = 40,
            Inventory = new Dictionary<string, int> { ["potion"] = 2 } });
        Check(saves.TryLoad(out SessionSnapshot? loaded) && loaded!.Wave == 4 && loaded.Inventory["potion"] == 2, "save roundtrip");
    }

    private static void VerifyPool()
    {
        var pool = new ObjectPool<object>(() => new object(), preload: 2);
        Check(pool.Created == 2 && pool.Available == 2, "pool preload");
        object first = pool.Rent();
        Check(pool.Active == 1 && pool.OwnsActive(first), "pool rent");
        pool.Return(first);
        Check(ReferenceEquals(first, pool.Rent()), "pool reuse");
        pool.Return(first);
        bool rejected = false;
        try { pool.Return(first); } catch (InvalidOperationException) { rejected = true; }
        Check(rejected, "double return rejected");
    }

    private static void VerifyArena(ModularArena arena)
    {
        Check(arena.Player.Health.Current == 80 && arena.Player.Movement.Speed > 0, "component composition");
        Check(arena.Waves.Created == 8 && arena.ProjectilesCreated == 24 && arena.EffectsCreated == 16, "entity preload");
        Check(arena.Player.Inventory.Count("potion") == 1, "inventory component");
        int initialScore = GameServices.Instance.Session.Score;
        ModularActor enemy = arena.SpawnEnemy(false, arena.Player.Position + new Vector2(10, 0));
        Check(arena.ActiveEnemies == 1, "factory and enemy brain");
        int dealt = new AttackCommand(enemy).ExecuteAndMeasure(arena.Player);
        Check(dealt > 0, "command and combat strategy");
        enemy.Health.Damage(999);
        Check(arena.ActiveEnemies == 0 && GameServices.Instance.Session.Score > initialScore, "death event and reward");
        ModularActor recycled = arena.SpawnEnemy(false, arena.Player.Position + new Vector2(45, 0));
        Check(ReferenceEquals(enemy, recycled), "enemy entity reuse");
        arena.ResetArena();
        Check(arena.ActiveEnemies == 0 && arena.Projectiles.Active == 0, "arena reset");
        ModularActor archer = arena.SpawnEnemy(true, arena.Player.Position + new Vector2(55, 0));
        Check(archer.Combat.Attack(arena.Player) > 0 && arena.Projectiles.Active == 1, "ranged projectile");
        arena.StepPools(0.1f);
        Check(arena.Projectiles.Active == 1, "projectile step");
        arena.ResetArena();
        Check(arena.Projectiles.Active == 0, "projectile returned");
    }

    private static void Check(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException(label);
    }
}

internal static class CommandVerifierExtensions
{
    public static int ExecuteAndMeasure(this AttackCommand command, ModularActor actor)
    {
        int before = command.Target?.Health.Current ?? 0;
        command.Execute(actor, 0);
        return before - (command.Target?.Health.Current ?? 0);
    }
}
