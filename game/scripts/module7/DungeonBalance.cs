using Godot;

public enum EnemyKind { Melee, Ranged, Fast, Tank, Support, Boss }
public enum EnemyState { Idle, Patrol, Chase, Attack, Hurt, Death }

public readonly record struct EnemyStats(int Health, int Damage, float Speed, float Detect, float AttackRange, float Cooldown, int Reward);

public static class DungeonBalance
{
    private static readonly Dictionary<EnemyKind, EnemyStats> Base = new()
    {
        [EnemyKind.Melee] = new(24, 5, 42, 105, 17, 1.15f, 6),
        [EnemyKind.Ranged] = new(16, 4, 34, 125, 96, 1.7f, 9),
        [EnemyKind.Fast] = new(13, 3, 68, 115, 15, 0.8f, 8),
        [EnemyKind.Tank] = new(55, 8, 24, 90, 20, 1.8f, 16),
        [EnemyKind.Support] = new(19, 2, 30, 120, 80, 2.2f, 11),
        [EnemyKind.Boss] = new(180, 10, 36, 190, 27, 1.6f, 75)
    };

    public static EnemyStats For(EnemyKind kind, int depth, float difficulty = 1)
    {
        EnemyStats value = Base[kind];
        float scale = (1 + Math.Max(0, depth - 1) * 0.11f) * Mathf.Clamp(difficulty, 0.85f, 1.3f);
        return value with { Health = Mathf.RoundToInt(value.Health * scale), Damage = Mathf.Max(1, Mathf.RoundToInt(value.Damage * scale)), Reward = Mathf.RoundToInt(value.Reward * (1 + depth * 0.08f)) };
    }

    public static int PlayerMaxHealth(int level) => 65 + Math.Max(0, level - 1) * 6;
    public static int PlayerDamage(int level) => 9 + Math.Max(0, level - 1) * 2;
    public static int ApplyArmor(int damage, int armor) => Math.Max(1, damage - Math.Max(0, armor));
    public static float Difficulty(int deaths, int roomsCleared) => Mathf.Clamp(1f + roomsCleared * 0.025f - deaths * 0.09f, 0.85f, 1.3f);
}

public sealed class QuestJournal
{
    public const int RequiredKills = 3;
    public int Kills { get; private set; }
    public bool Accepted { get; private set; }
    public bool BossDefeated { get; private set; }
    public bool RewardClaimed { get; private set; }
    public void Accept() => Accepted = true;
    public void RecordKill(bool boss)
    {
        if (!Accepted) return;
        if (boss) BossDefeated = true;
        else Kills++;
    }
    public bool CanClaim => Accepted && Kills >= RequiredKills && BossDefeated && !RewardClaimed;
    public bool Claim()
    {
        if (!CanClaim) return false;
        RewardClaimed = true;
        return true;
    }
    public string Status => !Accepted ? "Görev: Bilge ile konuş" : RewardClaimed ? "Görev tamamlandı • Hazine senin" : $"Görev: {Math.Min(Kills, RequiredKills)}/{RequiredKills} düşman • Muhafız: {(BossDefeated ? "yenildi" : "bekliyor")}";
}

public sealed record DialogueChoice(int Number, string Text, string Next);
public sealed record DialogueNode(string Id, string Line, DialogueChoice[] Choices);
public sealed record NpcProfile(string Name, string Role, string QuestTitle);

public static class DungeonDialogue
{
    public static readonly NpcProfile Sage = new("Bilge", "Zindan rehberi", "Muhafızın anahtarı");
    public static readonly Dictionary<string, DialogueNode> Nodes = new()
    {
        ["greeting"] = new("greeting", "Muhafız kapıyı tuttu. Üç yaratığı ve muhafızı yenebilir misin?", new[]
        {
            new DialogueChoice(1, "Görevi kabul et", "accepted"),
            new DialogueChoice(2, "Şimdilik bekle", "declined")
        }),
        ["accepted"] = new("accepted", "Cesur bir seçim. Başarınca bana dön.", Array.Empty<DialogueChoice>()),
        ["declined"] = new("declined", "Hazır olduğunda yine konuşuruz.", Array.Empty<DialogueChoice>())
    };
}

public sealed class PlayMetrics
{
    public int DamageTaken;
    public int Kills;
    public int Coins;
    public int Deaths;
    public int RoomsVisited;
    public string Summary() => $"Test: {RoomsVisited} oda, {Kills} düşman, {DamageTaken} hasar, {Coins} altın, {Deaths} ölüm";
}
