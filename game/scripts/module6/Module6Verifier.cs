#nullable enable
using System.IO;
using Godot;

public partial class Module6Verifier : Node
{
    public override void _Ready()
    {
        try
        {
            VerifyHealth();
            VerifyCombatAndEquipment();
            VerifyInventory();
            VerifyProgressionAndSkills();
            VerifyEconomyAndSaving();
            GD.Print("Modül 6 model testleri geçti: can, savaş, envanter, XP, yetenek, ekonomi, JSON kayıt.");
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PushError($"Modül 6 model testi başarısız: {error}");
            GetTree().Quit(1);
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void VerifyHealth()
    {
        var health = new HealthComponent { MaxHealth = 30, InvulnerabilitySeconds = 0.5f };
        health.Reset(30);
        int deaths = 0;
        health.Died += () => deaths++;
        Check(health.TakeDamage(8) == 8 && health.Current == 22, "Hasar");
        Check(health.TakeDamage(8) == 0, "Geçici dokunulmazlık");
        health.Tick(0.6f);
        Check(health.Heal(4) == 4 && health.Current == 26, "İyileşme");
        health.IncreaseMaximum(5);
        Check(health.MaxHealth == 35 && health.Current == 31, "Maksimum can gelişimi");
        Check(health.TakeDamage(100, true) == 31 && deaths == 1, "Ölüm olayı");
        Check(health.Heal(10) == 0, "Ölümden sonra iyileşmeme");
        health.Free();
    }

    private static void VerifyCombatAndEquipment()
    {
        var random = new RandomNumberGenerator { Seed = 1 };
        DamageInfo hit = CombatMath.Roll(10, 1f, Vector2.Right, random);
        Check(hit.Critical && hit.Amount == 15 && hit.Knockback.X > 100, "Kritik ve knockback");
        var loadout = new WeaponLoadout();
        Check(loadout.Damage == 9 && loadout.Current.Kind == WeaponKind.Sword, "Yakın silah");
        loadout.Upgrade();
        loadout.SetEquipmentBonus(2);
        Check(loadout.Damage == 13 && loadout.UpgradeCost == 36, "Silah geliştirme ve bonus");
        loadout.Equip(WeaponKind.Staff);
        Check(loadout.Current.Homing && loadout.Current.Projectiles == 3, "Takipli çoklu mermi silahı");
        loadout.Restore(WeaponKind.Sword, loadout.ExportUpgrades(), 2);
        Check(loadout.Damage == 13, "Silah verisi geri yükleme");
    }

    private static void VerifyInventory()
    {
        var bag = new InventoryModel();
        Check(bag.Add("potion", 7) == 0 && bag.Get(0)?.Count == 5 && bag.Get(1)?.Count == 2, "Stack sınırı");
        Check(bag.MoveOrMerge(1, 2) && bag.Get(2)?.Count == 2, "Slot sürükleme");
        Check(bag.Consume(0) && bag.Get(0)?.Count == 4, "Eşya kullanımı");
        Check(bag.Drop(2)?.Count == 2 && bag.Get(2) is null, "Eşya bırakma");
        Check(bag.Add("unknown", 1) == 1, "Bilinmeyen eşya reddi");
        var restored = bag.Slots.ToList();
        var copy = new InventoryModel();
        copy.Restore(restored);
        Check(copy.Count("potion") == 4, "Envanter yükleme");
    }

    private static void VerifyProgressionAndSkills()
    {
        var xp = new ExperienceModel();
        xp.Gain(45);
        Check(xp.Level == 2 && xp.Xp == 25 && xp.SkillPoints == 1 && xp.BonusHealth == 5, "XP eşiği");
        var skills = new SkillTreeModel();
        Check(!skills.Unlock(SkillKind.Focus, xp), "Yetenek ön koşulu");
        Check(skills.RandomOptions(123).Count == 2, "Rastgele seçenek havuzu");
        int optionSets = Enumerable.Range(1, 20)
            .Select(seed => string.Join(",", skills.RandomOptions(seed).OrderBy(kind => kind)))
            .Distinct().Count();
        Check(optionSets > 1, "Rastgele geliştirme çeşitliliği");
        Check(skills.Unlock(SkillKind.Burst, xp) && skills.Activate(SkillKind.Burst), "Aktif yetenek");
        Check(skills.IsBuffed("burst") && !skills.Activate(SkillKind.Burst), "Cooldown");
        skills.Tick(1.1f);
        Check(!skills.IsBuffed("burst") && skills.CooldownRemaining(SkillKind.Burst) > 0, "Buff süresi");
        skills.AddEffect("slow", 2f);
        Check(skills.IsBuffed("slow"), "Debuff");
        skills.Tick(2.1f);
        Check(!skills.IsBuffed("slow"), "Debuff bitişi");
        xp.Gain(60);
        Check(xp.Level == 3 && xp.SkillPoints == 1 && skills.Unlock(SkillKind.Focus, xp), "Seviye ve yetenek ağacı");
    }

    private static void VerifyEconomyAndSaving()
    {
        var economy = new EconomyModel();
        economy.RewardEnemy(2, true);
        Check(economy.Gold == 6 && economy.Score == 65 && economy.HighScore == 65, "Düşman ödülü");
        Check(!economy.Spend(7) && economy.Spend(5) && economy.Gold == 1, "Satın alma kuralı");

        var data = new ArenaSaveData
        {
            Slot = 2, Wave = 2, MaxHealth = 45, Health = 37, Level = 2, Xp = 10,
            SkillPoints = 0, Score = 65, Gold = 1, HighScore = 65,
            Equipped = WeaponKind.Bow, Skills = [SkillKind.Guard],
            Inventory = Enumerable.Repeat<ItemStack?>(null, InventoryModel.Capacity).ToList()
        };
        data.Inventory[0] = new ItemStack("potion", 2);
        Check(SaveService.Validate(data), "Kayıt doğrulama");
        string testPath = ProjectSettings.GlobalizePath("user://module6_verifier");
        var save = new SaveService(testPath);
        save.Save(data);
        Check(save.TryLoad(2, out ArenaSaveData? loaded) && loaded?.Inventory[0]?.Count == 2, "JSON disk turu");
        save.RecordHighScore(65);
        Check(save.ReadHighScore() == 65, "Yüksek skor");
        File.WriteAllText(save.SlotPath(1), "{geçersiz-json");
        Check(!save.TryLoad(1, out _), "Bozuk JSON reddi");
        data.Version = 99;
        Check(!SaveService.Validate(data), "Kayıt sürümü reddi");
        data.Version = SaveService.CurrentVersion;
        data.Completed = true;
        Check(!SaveService.Validate(data), "Erken tamamlanma kaydı reddi");
        data.Completed = false;
        data.Inventory[0] = new ItemStack("potion", 99);
        Check(!SaveService.Validate(data), "Geçersiz stack reddi");
        Check(File.Exists(save.SlotPath(2)), "Kayıt dosyası oluştu");
    }
}
