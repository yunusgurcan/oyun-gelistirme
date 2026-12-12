#nullable enable
using Godot;

public enum WeaponKind { Sword, Bow, Staff }

public readonly record struct DamageInfo(int Amount, Vector2 Knockback, bool Critical);

public sealed record WeaponDefinition(
    WeaponKind Kind, string Name, int BaseDamage, float CooldownSeconds,
    float Range, float CriticalChance, int Projectiles, bool Homing, int UpgradePrice);

public static class WeaponCatalog
{
    public static readonly WeaponDefinition Sword = new(WeaponKind.Sword, "Kılıç", 9, 0.35f, 25f, 0.16f, 0, false, 18);
    public static readonly WeaponDefinition Bow = new(WeaponKind.Bow, "Yay", 6, 0.55f, 200f, 0.12f, 1, false, 22);
    public static readonly WeaponDefinition Staff = new(WeaponKind.Staff, "Asa", 5, 0.85f, 200f, 0.10f, 3, true, 27);

    public static WeaponDefinition Get(WeaponKind kind) => kind switch
    {
        WeaponKind.Sword => Sword,
        WeaponKind.Bow => Bow,
        WeaponKind.Staff => Staff,
        _ => throw new System.ArgumentOutOfRangeException(nameof(kind))
    };
}

public sealed class WeaponLoadout
{
    private readonly Dictionary<WeaponKind, int> _upgrades = new();
    public WeaponKind Equipped { get; private set; } = WeaponKind.Sword;
    public int EquipmentBonus { get; private set; }
    public WeaponDefinition Current => WeaponCatalog.Get(Equipped);

    public void Equip(WeaponKind kind) { _ = WeaponCatalog.Get(kind); Equipped = kind; }
    public int UpgradeLevel(WeaponKind kind) => _upgrades.GetValueOrDefault(kind);
    public int Damage => Current.BaseDamage + UpgradeLevel(Equipped) * 2 + EquipmentBonus;
    public int UpgradeCost => Current.UpgradePrice * (UpgradeLevel(Equipped) + 1);
    public void Upgrade() => _upgrades[Equipped] = UpgradeLevel(Equipped) + 1;
    public void SetEquipmentBonus(int bonus) => EquipmentBonus = System.Math.Clamp(bonus, 0, 20);
    public Dictionary<string, int> ExportUpgrades() => _upgrades.ToDictionary(k => k.Key.ToString(), v => v.Value);
    public void Restore(WeaponKind equipped, Dictionary<string, int> upgrades, int bonus)
    {
        Equip(equipped);
        _upgrades.Clear();
        foreach (var pair in upgrades)
            if (System.Enum.TryParse(pair.Key, out WeaponKind kind) && pair.Value is >= 0 and <= 20)
                _upgrades[kind] = pair.Value;
        SetEquipmentBonus(bonus);
    }
}

public static class CombatMath
{
    public static DamageInfo Roll(int baseDamage, float criticalChance, Vector2 direction, RandomNumberGenerator random)
    {
        bool critical = random.Randf() < Mathf.Clamp(criticalChance, 0, 1);
        int amount = Mathf.Max(1, critical ? Mathf.RoundToInt(baseDamage * 1.5f) : baseDamage);
        return new DamageInfo(amount, direction.Normalized() * (critical ? 150f : 100f), critical);
    }
}
