#nullable enable
using Godot;

namespace Module9;

public interface IEventBus
{
    IDisposable Subscribe<T>(Action<T> listener);
    void Publish<T>(T message);
}

public sealed class EventBus : IEventBus
{
    private readonly Dictionary<Type, List<Delegate>> _listeners = new();
    public int ListenerCount => _listeners.Values.Sum(list => list.Count);

    public IDisposable Subscribe<T>(Action<T> listener)
    {
        if (!_listeners.TryGetValue(typeof(T), out List<Delegate>? list)) _listeners[typeof(T)] = list = new();
        list.Add(listener);
        return new Subscription(() => { list.Remove(listener); if (list.Count == 0) _listeners.Remove(typeof(T)); });
    }

    public void Publish<T>(T message)
    {
        if (!_listeners.TryGetValue(typeof(T), out List<Delegate>? list)) return;
        foreach (Action<T> listener in list.ToArray().Cast<Action<T>>()) listener(message);
    }

    private sealed class Subscription(Action dispose) : IDisposable
    {
        private Action? _dispose = dispose;
        public void Dispose() { _dispose?.Invoke(); _dispose = null; }
    }
}

public readonly record struct DamageEvent(string ActorId, int Amount, int Remaining);
public readonly record struct DeathEvent(string ActorId, Vector2 Position);
public readonly record struct SpawnEvent(string ActorId, Vector2 Position);
public readonly record struct PickupEvent(string ItemId, int Count);

public interface IHealth
{
    int Current { get; }
    int Maximum { get; }
    bool Alive { get; }
    int Damage(int amount);
    int Heal(int amount);
}

public interface IMovement
{
    float Speed { get; }
    void Move(Vector2 direction, float delta);
}

public interface ICombat
{
    bool CanAttack { get; }
    void Tick(float delta);
    int Attack(ModularActor target);
}

public interface IInventory
{
    int Count(string id);
    bool Add(string id, int amount);
    bool Consume(string id, int amount);
}

public interface IDamagePolicy { int Resolve(int baseDamage); }
public sealed class FlatDamagePolicy : IDamagePolicy
{
    public int Resolve(int baseDamage) => Math.Max(1, baseDamage);
}
public sealed class BonusDamageDecorator(IDamagePolicy inner, int bonus) : IDamagePolicy
{
    public int Resolve(int baseDamage) => Math.Max(1, inner.Resolve(baseDamage) + bonus);
}
public sealed class LegacyCombatAdapter(float criticalChance, RandomNumberGenerator random) : IDamagePolicy
{
    public int Resolve(int baseDamage) => CombatMath.Roll(baseDamage, criticalChance, Vector2.Right, random).Amount;
}

public interface IGameCommand { void Execute(ModularActor actor, float delta); }
public readonly record struct MoveCommand(Vector2 Direction) : IGameCommand
{
    public void Execute(ModularActor actor, float delta) => actor.Movement.Move(Direction, delta);
}
public readonly record struct AttackCommand(ModularActor? Target) : IGameCommand
{
    public void Execute(ModularActor actor, float delta) { if (Target != null) actor.Combat.Attack(Target); }
}

public interface IActorFactory { ModularActor Create(ActorDefinition definition, Vector2 position, bool player); }
public interface IWaveFactory
{
    ModularActor CreateMelee(Vector2 position);
    ModularActor CreateRanged(Vector2 position);
}
