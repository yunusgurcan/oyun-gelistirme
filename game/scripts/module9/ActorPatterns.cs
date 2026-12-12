#nullable enable
using Godot;

namespace Module9;

public sealed class ActorFactory(IEventBus events, Action<Vector2, Vector2, int, bool> fire, Node2D parent) : IActorFactory
{
    public ModularActor Create(ActorDefinition definition, Vector2 position, bool player)
    {
        IDamagePolicy policy = player
            ? new BonusDamageDecorator(new LegacyCombatAdapter(0.12f, new RandomNumberGenerator()), 1)
            : new FlatDamagePolicy();
        ICombatStrategy strategy = definition.Ranged ? new RangedStrategy(fire) : new MeleeStrategy();
        var actor = new ModularActor();
        actor.Configure(definition, position, player, events, policy, strategy);
        actor.CacheDependencies(events, policy, strategy);
        parent.AddChild(actor);
        if (!player) actor.Deactivate();
        return actor;
    }
}

public sealed class DungeonWaveFactory : IWaveFactory
{
    private readonly ActorDefinition _melee;
    private readonly ActorDefinition _ranged;
    private readonly ObjectPool<ModularActor> _meleePool;
    private readonly ObjectPool<ModularActor> _rangedPool;
    public int Created => _meleePool.Created + _rangedPool.Created;
    public int Active => _meleePool.Active + _rangedPool.Active;

    public DungeonWaveFactory(IActorFactory actors, ActorDefinition melee, ActorDefinition ranged)
    {
        _melee = melee; _ranged = ranged;
        _meleePool = new ObjectPool<ModularActor>(() => actors.Create(melee, Vector2.Zero, false), onReturn: actor => actor.Deactivate(), preload: 4);
        _rangedPool = new ObjectPool<ModularActor>(() => actors.Create(ranged, Vector2.Zero, false), onReturn: actor => actor.Deactivate(), preload: 4);
    }
    public ModularActor CreateMelee(Vector2 position)
    {
        ModularActor actor = _meleePool.Rent(); actor.Reactivate(_melee, position); return actor;
    }
    public ModularActor CreateRanged(Vector2 position)
    {
        ModularActor actor = _rangedPool.Rent(); actor.Reactivate(_ranged, position); return actor;
    }
    public void Recycle(ModularActor actor)
    {
        if (_meleePool.OwnsActive(actor)) _meleePool.Return(actor);
        else if (_rangedPool.OwnsActive(actor)) _rangedPool.Return(actor);
        else throw new InvalidOperationException("Enemy does not belong to wave factory");
    }
}

public interface IEnemyState
{
    string Name { get; }
    void Enter(EnemyBrain brain);
    void Tick(EnemyBrain brain, float delta);
}

public sealed class PatrolState : IEnemyState
{
    public string Name => "Patrol";
    public void Enter(EnemyBrain brain) { }
    public void Tick(EnemyBrain brain, float delta)
    {
        brain.PatrolTime += delta;
        Vector2 target = brain.Home + new Vector2(Mathf.Cos(brain.PatrolTime), Mathf.Sin(brain.PatrolTime)) * 18;
        brain.Actor.Movement.Move(target - brain.Actor.GlobalPosition, delta);
    }
}
public sealed class ChaseState : IEnemyState
{
    public string Name => "Chase";
    public void Enter(EnemyBrain brain) { }
    public void Tick(EnemyBrain brain, float delta) => brain.Actor.Movement.Move(brain.Player.GlobalPosition - brain.Actor.GlobalPosition, delta);
}
public sealed class EnemyAttackState : IEnemyState
{
    public string Name => "Attack";
    public void Enter(EnemyBrain brain) { }
    public void Tick(EnemyBrain brain, float delta)
    {
        brain.Actor.Movement.Move(Vector2.Zero, delta);
        brain.Actor.Combat.Attack(brain.Player);
    }
}
public sealed class RetreatState : IEnemyState
{
    public string Name => "Retreat";
    public void Enter(EnemyBrain brain) { }
    public void Tick(EnemyBrain brain, float delta) => brain.Actor.Movement.Move(brain.Actor.GlobalPosition - brain.Player.GlobalPosition, delta);
}

// Template Method: the perception/transition/action sequence is fixed; subclasses pick behavior.
public abstract class EnemyBrain(ModularActor actor, ModularActor player)
{
    private readonly IEnemyState _patrol = new PatrolState();
    private readonly IEnemyState _chase = new ChaseState();
    private readonly IEnemyState _attack = new EnemyAttackState();
    private IEnemyState? _state;
    private float _senseTimer;
    private bool _seesPlayer;
    public ModularActor Actor { get; } = actor;
    public ModularActor Player { get; } = player;
    public Vector2 Home { get; } = actor.GlobalPosition;
    public float PatrolTime { get; set; }
    public string StateName => _state?.Name ?? "Idle";
    public int SenseCount { get; private set; }
    public float SenseInterval { get; set; } = 0.2f;

    public void Tick(float delta)
    {
        if (!Actor.Health.Alive || !Player.Health.Alive) return;
        Actor.Combat.Tick(delta);
        _senseTimer -= delta;
        if (_senseTimer <= 0) { _senseTimer = SenseInterval; SenseCount++; _seesPlayer = Sense(); }
        IEnemyState next = Choose(_seesPlayer, Actor.GlobalPosition.DistanceTo(Player.GlobalPosition));
        if (!ReferenceEquals(next, _state)) { _state = next; _state.Enter(this); }
        _state.Tick(this, delta);
    }
    protected virtual bool Sense() => Actor.GlobalPosition.DistanceTo(Player.GlobalPosition) < 140;
    protected virtual IEnemyState Choose(bool sees, float distance) => !sees ? _patrol : distance < Actor.AttackRange ? _attack : _chase;
    protected IEnemyState Patrol => _patrol;
    protected IEnemyState Chase => _chase;
    protected IEnemyState Attack => _attack;
}

public sealed class MeleeBrain(ModularActor actor, ModularActor player) : EnemyBrain(actor, player);
public sealed class RangedBrain(ModularActor actor, ModularActor player) : EnemyBrain(actor, player)
{
    private readonly IEnemyState _retreat = new RetreatState();
    protected override IEnemyState Choose(bool sees, float distance)
    {
        if (!sees) return Patrol;
        if (distance < 35) return _retreat;
        return distance <= Actor.AttackRange ? Attack : Chase;
    }
}
