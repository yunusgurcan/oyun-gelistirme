namespace ConsoleRpg;

public enum DamageType { Physical, Piercing, Magic }
public enum ItemKind { Potion, Coin, Key }

public readonly record struct CharacterStats(int MaxHealth, int Attack, int Defense, int MaxMana)
{
    public bool IsValid => MaxHealth > 0 && Attack >= 0 && Defense >= 0 && MaxMana >= 0;
}

public readonly record struct AttackResult(int Damage, DamageType Type, string Message);
public readonly record struct Item(string Name, ItemKind Kind, int Value = 0);

public static class DamageCalculator
{
    public static int Calculate(int attack, int defense, DamageType type)
    {
        if (attack < 0) throw new ArgumentOutOfRangeException(nameof(attack));
        if (defense < 0) throw new ArgumentOutOfRangeException(nameof(defense));

        int effectiveDefense = type switch
        {
            DamageType.Piercing => defense / 2,
            DamageType.Magic => defense / 4,
            _ => defense
        };
        return Math.Max(1, attack - effectiveDefense);
    }
}

public abstract class Character
{
    protected Character(string name, CharacterStats stats)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ad gerekli.", nameof(name));
        if (!stats.IsValid) throw new ArgumentException("İstatistikler geçersiz.", nameof(stats));
        Name = name;
        Stats = stats;
        Health = stats.MaxHealth;
        Mana = stats.MaxMana;
    }

    public string Name { get; }
    public CharacterStats Stats { get; }
    public int Health { get; private set; }
    public int Mana { get; private set; }
    public bool IsAlive => Health > 0;
    public event Action<Character, int>? HealthChanged;

    public int ReceiveAttack(int attack, DamageType type)
    {
        if (!IsAlive) return 0;
        int damage = Math.Min(Health, DamageCalculator.Calculate(attack, Stats.Defense, type));
        Health -= damage;
        HealthChanged?.Invoke(this, -damage);
        return damage;
    }

    public int Heal(int amount = 5)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (!IsAlive) return 0;
        int restored = Math.Min(amount, Stats.MaxHealth - Health);
        Health += restored;
        if (restored > 0) HealthChanged?.Invoke(this, restored);
        return restored;
    }

    public bool SpendMana(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (Mana < amount) return false;
        Mana -= amount;
        return true;
    }

    public virtual string Describe() => $"{Name}: {Health}/{Stats.MaxHealth} HP, {Mana}/{Stats.MaxMana} MP";
}

public sealed class Player : Character
{
    public Player(string name, CharacterStats stats) : base(name, stats) { }
    public Inventory Inventory { get; } = new();
    public IWeapon EquippedWeapon { get; set; } = new Sword();

    public AttackResult Attack(Enemy target) => Attack(target, EquippedWeapon);
    public AttackResult Attack(Enemy target, IWeapon weapon) => weapon.Use(this, target);

    public override string Describe() => base.Describe() + $", silah: {EquippedWeapon.Name}";
}

public sealed class Enemy : Character
{
    public Enemy(string name, CharacterStats stats, int reward) : base(name, stats)
    {
        Reward = reward;
    }

    public int Reward { get; }
    public override string Describe() => base.Describe() + $", ödül: {Reward} altın";
}
