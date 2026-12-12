#nullable enable
using Godot;

namespace Module9;

public partial class VitalityComponent : Node, IHealth
{
    private IEventBus _events = null!;
    private ModularActor _owner = null!;
    public int Current { get; private set; }
    public int Maximum { get; private set; }
    public bool Alive => Current > 0;
    public event Action? Died;

    public void Configure(ModularActor owner, IEventBus events, int maximum)
    {
        _owner = owner; _events = events;
        Maximum = Math.Max(1, maximum); Current = Maximum;
    }
    public int Damage(int amount)
    {
        if (amount <= 0 || !Alive) return 0;
        int taken = Math.Min(amount, Current);
        Current -= taken;
        _events.Publish(new DamageEvent(_owner.ActorId, taken, Current));
        if (!Alive) { _events.Publish(new DeathEvent(_owner.ActorId, _owner.GlobalPosition)); Died?.Invoke(); }
        return taken;
    }
    public int Heal(int amount)
    {
        if (!Alive || amount <= 0) return 0;
        int value = Math.Min(amount, Maximum - Current);
        Current += value; return value;
    }
    public void Reset() => Current = Maximum;
}

public partial class MotionComponent : Node, IMovement
{
    private ModularActor _owner = null!;
    public float Speed { get; private set; }
    public float Acceleration { get; private set; } = 400;
    public void Configure(ModularActor owner, float speed, float acceleration = 400)
    {
        _owner = owner; Speed = speed; Acceleration = acceleration;
    }
    public void Move(Vector2 direction, float delta)
    {
        if (!_owner.Health.Alive) return;
        _owner.Velocity = _owner.Velocity.MoveToward(direction.Normalized() * Speed, Acceleration * delta);
        _owner.MoveAndSlide();
    }
}

public interface ICombatStrategy { int Strike(ModularActor owner, ModularActor target, int damage); }
public sealed class MeleeStrategy : ICombatStrategy
{
    public int Strike(ModularActor owner, ModularActor target, int damage)
    {
        if (owner.GlobalPosition.DistanceTo(target.GlobalPosition) > owner.AttackRange) return 0;
        return target.Health.Damage(damage);
    }
}
public sealed class RangedStrategy(Action<Vector2, Vector2, int, bool> fire) : ICombatStrategy
{
    public int Strike(ModularActor owner, ModularActor target, int damage)
    {
        if (owner.GlobalPosition.DistanceTo(target.GlobalPosition) > owner.AttackRange) return 0;
        fire(owner.GlobalPosition, (target.GlobalPosition - owner.GlobalPosition).Normalized(), damage, !owner.IsPlayer);
        return damage;
    }
}

public partial class CombatComponent : Node, ICombat
{
    private ModularActor _owner = null!;
    private IDamagePolicy _policy = null!;
    private ICombatStrategy _strategy = null!;
    private int _baseDamage;
    private float _cooldown;
    private float _remaining;
    public bool CanAttack => _remaining <= 0 && _owner.Health.Alive;
    public void Configure(ModularActor owner, IDamagePolicy policy, ICombatStrategy strategy, int damage, float cooldown)
    {
        _owner = owner; _policy = policy; _strategy = strategy; _baseDamage = damage; _cooldown = cooldown; _remaining = 0;
    }
    public void Tick(float delta) => _remaining = Math.Max(0, _remaining - delta);
    public int Attack(ModularActor target)
    {
        if (!CanAttack || !target.Health.Alive) return 0;
        int result = _strategy.Strike(_owner, target, _policy.Resolve(_baseDamage));
        if (result > 0) _remaining = _cooldown;
        return result;
    }
}

public partial class BagComponent : Node, IInventory
{
    private IEventBus _events = null!;
    private readonly Dictionary<string, int> _items = new();
    public int Capacity { get; private set; } = 8;
    public void Configure(IEventBus events, int capacity = 8) { _events = events; Capacity = Math.Max(1, capacity); _items.Clear(); }
    public int Count(string id) => _items.GetValueOrDefault(id);
    public bool Add(string id, int amount)
    {
        if (string.IsNullOrWhiteSpace(id) || amount <= 0 || !_items.ContainsKey(id) && _items.Count >= Capacity) return false;
        _items[id] = Count(id) + amount;
        _events.Publish(new PickupEvent(id, amount));
        return true;
    }
    public bool Consume(string id, int amount)
    {
        if (amount <= 0 || Count(id) < amount) return false;
        int left = Count(id) - amount;
        if (left == 0) _items.Remove(id); else _items[id] = left;
        return true;
    }
    public Dictionary<string, int> Snapshot() => new(_items);
    public void Restore(Dictionary<string, int> values)
    {
        _items.Clear();
        foreach (var pair in values.Take(Capacity)) if (!string.IsNullOrWhiteSpace(pair.Key) && pair.Value > 0) _items[pair.Key] = pair.Value;
    }
}

public partial class ModularActor : CharacterBody2D
{
    public string ActorId { get; private set; } = "actor";
    public bool IsPlayer { get; private set; }
    public float AttackRange { get; private set; }
    public VitalityComponent Health { get; private set; } = null!;
    public MotionComponent Movement { get; private set; } = null!;
    public CombatComponent Combat { get; private set; } = null!;
    public BagComponent Inventory { get; private set; } = null!;
    private Polygon2D _shape = null!;

    public void Configure(ActorDefinition definition, Vector2 position, bool player, IEventBus events, IDamagePolicy damagePolicy, ICombatStrategy strategy)
    {
        if (!definition.Valid) throw new ArgumentException("Invalid actor definition");
        ActorId = definition.Id; IsPlayer = player; AttackRange = definition.Range;
        Position = position; CollisionLayer = player ? 2u : 4u; CollisionMask = 1;
        Health = new VitalityComponent(); Movement = new MotionComponent(); Combat = new CombatComponent(); Inventory = new BagComponent();
        AddChild(Health); AddChild(Movement); AddChild(Combat); AddChild(Inventory);
        Health.Configure(this, events, definition.MaxHealth);
        Movement.Configure(this, definition.Speed);
        Combat.Configure(this, damagePolicy, strategy, definition.Damage, definition.AttackCooldown);
        Inventory.Configure(events);
        AddChild(new CollisionShape2D { Shape = new CircleShape2D { Radius = player ? 5 : 6 } });
        _shape = new Polygon2D { Polygon = new[] { new Vector2(-6, -6), new Vector2(6, -6), new Vector2(6, 6), new Vector2(-6, 6) }, Color = definition.Color };
        AddChild(_shape);
        if (player) { _shape.Visible = false; AddChild(new Sprite2D { Texture = GD.Load<Texture2D>("res://assets/module2/characters/explorer_16_alt.png") }); }
    }

    public void Reactivate(ActorDefinition definition, Vector2 position)
    {
        ActorId = definition.Id; Position = position; AttackRange = definition.Range;
        Health.Configure(this, _events!, definition.MaxHealth);
        Movement.Configure(this, definition.Speed);
        Combat.Configure(this, _damagePolicy!, _strategy!, definition.Damage, definition.AttackCooldown);
        _shape.Color = definition.Color;
        Velocity = Vector2.Zero; Visible = true; CollisionLayer = 4; SetPhysicsProcess(true);
    }

    private IEventBus? _events;
    private IDamagePolicy? _damagePolicy;
    private ICombatStrategy? _strategy;
    public void CacheDependencies(IEventBus events, IDamagePolicy damagePolicy, ICombatStrategy strategy)
    {
        _events = events; _damagePolicy = damagePolicy; _strategy = strategy;
    }
    public void Equip(WeaponData weapon, ICombatStrategy strategy)
    {
        if (!weapon.Valid || _damagePolicy == null) throw new ArgumentException("Invalid weapon");
        AttackRange = weapon.Range;
        Combat.Configure(this, _damagePolicy, strategy, weapon.Damage, weapon.Cooldown);
    }
    public void Deactivate()
    {
        Visible = false; CollisionLayer = 0; Velocity = Vector2.Zero; SetPhysicsProcess(false);
    }
}
