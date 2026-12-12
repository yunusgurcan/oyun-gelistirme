#nullable enable
using Godot;

public partial class Hurtbox : Area2D
{
    public HealthComponent Health { get; set; } = null!;
    public int Defense { get; set; }
    public event System.Action<DamageInfo, int>? Damaged;

    public int Apply(DamageInfo hit)
    {
        if (Health is null) return 0;
        int actual = Health.TakeDamage(Mathf.Max(1, hit.Amount - Defense));
        if (actual > 0) Damaged?.Invoke(hit, actual);
        return actual;
    }
}
