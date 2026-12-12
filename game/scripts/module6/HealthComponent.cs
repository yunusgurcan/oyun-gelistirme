#nullable enable
using Godot;

public partial class HealthComponent : Node
{
    [Export] public int MaxHealth { get; set; } = 100;
    [Export] public float InvulnerabilitySeconds { get; set; } = 0.55f;

    public int Current { get; private set; }
    public bool IsDead => Current <= 0;
    public bool IsInvulnerable => _invulnerability > 0;
    public event System.Action<int, int>? Changed;
    public event System.Action? Died;

    private float _invulnerability;

    public override void _Ready() => Reset(MaxHealth);
    public override void _Process(double delta) => Tick((float)delta);

    public void Tick(float delta) => _invulnerability = Mathf.Max(0, _invulnerability - delta);

    public int TakeDamage(int amount, bool bypassInvulnerability = false)
    {
        if (amount <= 0 || IsDead || (IsInvulnerable && !bypassInvulnerability)) return 0;
        int actual = Mathf.Min(amount, Current);
        Current -= actual;
        _invulnerability = InvulnerabilitySeconds;
        Changed?.Invoke(Current, MaxHealth);
        if (IsDead) Died?.Invoke();
        return actual;
    }

    public int Heal(int amount)
    {
        if (amount <= 0 || IsDead) return 0;
        int actual = Mathf.Min(amount, MaxHealth - Current);
        Current += actual;
        if (actual > 0) Changed?.Invoke(Current, MaxHealth);
        return actual;
    }

    public void IncreaseMaximum(int amount)
    {
        if (amount <= 0) return;
        MaxHealth += amount;
        Current += amount;
        Changed?.Invoke(Current, MaxHealth);
    }

    public void Reset(int current)
    {
        MaxHealth = Mathf.Max(1, MaxHealth);
        Current = Mathf.Clamp(current, 0, MaxHealth);
        _invulnerability = 0;
        Changed?.Invoke(Current, MaxHealth);
    }
}
