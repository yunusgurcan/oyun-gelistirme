#nullable enable
using Godot;

public partial class ArenaEnemy : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 35f;
    [Export] public float Gravity { get; set; } = 650f;

    public int Tier { get; private set; } = 1;
    public Node2D Target { get; set; } = null!;
    public HealthComponent Health { get; private set; } = null!;
    public event System.Action<ArenaEnemy, bool>? Defeated;
    private Vector2 _knockback;

    public void Configure(int tier, Node2D target)
    {
        Tier = Mathf.Clamp(tier, 1, 20);
        Target = target;
        GetNode<HealthComponent>("Health").MaxHealth = 14 + Tier * 5;
        Speed = 28 + Tier * 7;
    }

    public override void _Ready()
    {
        Health = GetNode<HealthComponent>("Health");
        Hurtbox hurtbox = GetNode<Hurtbox>("Hurtbox");
        hurtbox.Health = Health;
        hurtbox.Damaged += OnDamaged;
        AttackHitbox contact = GetNode<AttackHitbox>("ContactHitbox");
        contact.Hit = new DamageInfo(3 + Tier, Vector2.Right * 70f, false);
        contact.Lifetime = -1;
        contact.RepeatSeconds = 0.7f;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Health.IsDead || !IsInstanceValid(Target)) return;
        float direction = Mathf.Sign(Target.GlobalPosition.X - GlobalPosition.X);
        Velocity = new Vector2(direction * Speed + _knockback.X, Velocity.Y + Gravity * (float)delta);
        _knockback = _knockback.MoveToward(Vector2.Zero, 260f * (float)delta);
        MoveAndSlide();
    }

    public int ReceiveDamage(int amount, bool critical = false)
        => GetNode<Hurtbox>("Hurtbox").Apply(new DamageInfo(amount, Vector2.Right * 90f, critical));

    private void OnDamaged(DamageInfo hit, int amount)
    {
        _knockback = hit.Knockback;
        Modulate = hit.Critical ? Colors.Yellow : Colors.White;
        if (Health.IsDead)
        {
            Defeated?.Invoke(this, hit.Critical);
            QueueFree();
        }
    }
}
