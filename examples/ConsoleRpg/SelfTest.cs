using System.Linq;

namespace ConsoleRpg;

public static class SelfTest
{
    public static void Run()
    {
        CharacterStats novice = BasicsLab.CreateStats("1");
        Check(novice.MaxHealth == 20 && novice.Attack == 5, "Tür dönüşümü ve istatistik");
        Check(BasicsLab.RankByScore(13) == "Altın" && BasicsLab.RankByScore(7) == "Gümüş", "If/else if");
        Expect<FormatException>(() => BasicsLab.CreateStats("abc"));
        Check(DamageCalculator.Calculate(8, 3, DamageType.Physical) == 5, "Fiziksel hasar");
        Check(DamageCalculator.Calculate(8, 3, DamageType.Piercing) == 7, "Delici hasar");
        Check(DamageCalculator.Calculate(0, 100, DamageType.Magic) == 1, "Asgari hasar");
        Expect<ArgumentOutOfRangeException>(() => DamageCalculator.Calculate(-1, 2, DamageType.Physical));
        Expect<ArgumentException>(() => new Player("", new(10, 1, 1, 0)));

        var hero = new Player("Test", new(20, 6, 2, 6));
        var enemy = new Enemy("Hedef", new(30, 1, 4, 0), 2);
        IWeapon[] weapons = [new Sword(), new Bow(), new Staff()];
        int[] damages = weapons.Select(weapon => weapon.Use(hero, enemy).Damage).ToArray();
        Check(damages[0] == 5 && damages[1] == 5 && damages[2] == 9, "Silah polimorfizmi");
        Check(hero.Mana == 3, "Asa mana tüketimi");
        Check(hero.Heal(5) == 0, "Tam sağlıkta iyileştirme");
        hero.ReceiveAttack(8, DamageType.Physical);
        Check(hero.Heal() == 5, "Opsiyonel iyileştirme parametresi");

        var bag = hero.Inventory;
        var potion = new Item("İksir", ItemKind.Potion, 8);
        bag.Add(potion);
        bag.QueueLoot(new Item("Altın", ItemKind.Coin, 2));
        Check(bag.PendingLoot == 1 && bag.TakeLoot()?.Name == "Altın", "Queue ganimet");
        Check(bag.Count("Altın") == 1 && bag.Discovered.Contains("Altın"), "Dictionary/HashSet");
        Check(bag.UndoLastAdd()?.Name == "Altın" && bag.Count("Altın") == 0, "Stack geri alma");
        Check(bag.UsePotion(hero) && bag.Count("İksir") == 0, "List iksir tüketimi");

        List<Enemy> waves = WaveFactory.Create(3);
        Func<Enemy, bool> armored = e => e.Stats.Defense >= 4;
        Check(waves.Count == 3 && waves.Count(armored) == 1, "Dalga ve LINQ/Func");

        var events = new GameEvents();
        int messages = 0;
        events.Message += _ => messages++;
        events.PublishMessage("test");
        Check(messages == 1, "Delegate/event/lambda");
        int lootEvents = 0;
        events.LootFound += _ => lootEvents++;
        events.PublishLoot(new Item("Anahtar", ItemKind.Key));
        Check(lootEvents == 1, "Ganimet olayı");

        var game = new RpgGame();
        game.RunDemo(_ => { });
        Check(game.Won && game.Score == 13 && game.Hero.IsAlive, "Üç dalgalı oyun akışı");
        Console.WriteLine("Modül 4 testleri geçti: savaş, envanter, olaylar ve 3 dalgalı RPG.");
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException($"Test başarısız: {name}");
    }

    private static void Expect<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Beklenen hata oluşmadı: {typeof(T).Name}");
    }
}
