namespace ConsoleRpg;

public interface IWeapon
{
    string Name { get; }
    AttackResult Use(Character source, Character target);
}

public sealed class Sword : IWeapon
{
    public string Name => "Kılıç";

    public AttackResult Use(Character source, Character target)
    {
        int damage = target.ReceiveAttack(source.Stats.Attack + 3, DamageType.Physical);
        return new(damage, DamageType.Physical, $"{source.Name} kılıçla {damage} hasar verdi.");
    }
}

public sealed class Bow : IWeapon
{
    public string Name => "Yay";

    public AttackResult Use(Character source, Character target)
    {
        int damage = target.ReceiveAttack(source.Stats.Attack + 1, DamageType.Piercing);
        return new(damage, DamageType.Piercing, $"{source.Name} okla {damage} hasar verdi.");
    }
}

public sealed class Staff : IWeapon
{
    public string Name => "Asa";

    public AttackResult Use(Character source, Character target)
    {
        const int manaCost = 3;
        if (!source.SpendMana(manaCost))
            return new(0, DamageType.Magic, "Büyü için yeterli mana yok.");

        int damage = target.ReceiveAttack(source.Stats.Attack + 4, DamageType.Magic);
        return new(damage, DamageType.Magic, $"{source.Name} büyüyle {damage} hasar verdi.");
    }
}
