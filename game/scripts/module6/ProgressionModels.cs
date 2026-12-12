#nullable enable
using System;

public sealed class ExperienceModel
{
    public int Level { get; private set; } = 1;
    public int Xp { get; private set; }
    public int SkillPoints { get; private set; }
    public int BonusHealth => (Level - 1) * 5;
    public int BonusAttack => (Level - 1) * 2;
    public int NextThreshold => Level * Level * 20;
    public event Action<int>? LeveledUp;

    public void Gain(int amount)
    {
        if (amount <= 0) return;
        Xp += amount;
        while (Xp >= NextThreshold && Level < 20)
        {
            Xp -= NextThreshold;
            Level++;
            SkillPoints++;
            LeveledUp?.Invoke(Level);
        }
    }

    public bool SpendPoint()
    {
        if (SkillPoints <= 0) return false;
        SkillPoints--;
        return true;
    }

    public void Restore(int level, int xp, int points)
    {
        Level = Math.Clamp(level, 1, 20);
        Xp = Math.Clamp(xp, 0, NextThreshold - 1);
        SkillPoints = Math.Clamp(points, 0, Level - 1);
    }
}

public enum SkillKind { Burst, Guard, Focus, Swift, Vitality }
public sealed record SkillDefinition(SkillKind Kind, string Name, bool Active, float Cooldown, SkillKind? Prerequisite = null);

public static class SkillCatalog
{
    public static readonly SkillDefinition Burst = new(SkillKind.Burst, "Üçlü atış", true, 5f);
    public static readonly SkillDefinition Guard = new(SkillKind.Guard, "Zırh", false, 0f);
    public static readonly SkillDefinition Focus = new(SkillKind.Focus, "Odak", false, 0f, SkillKind.Burst);
    public static readonly SkillDefinition Swift = new(SkillKind.Swift, "Çeviklik", false, 0f, SkillKind.Guard);
    public static readonly SkillDefinition Vitality = new(SkillKind.Vitality, "Dayanıklılık", false, 0f);
    public static IReadOnlyList<SkillDefinition> All { get; } = [Burst, Guard, Focus, Swift, Vitality];
}

public sealed class SkillTreeModel
{
    private readonly HashSet<SkillKind> _unlocked = [];
    private readonly Dictionary<SkillKind, float> _cooldowns = new();
    private readonly Dictionary<string, float> _effects = new();
    public IReadOnlyCollection<SkillKind> Unlocked => _unlocked;
    public bool Has(SkillKind kind) => _unlocked.Contains(kind);
    public float CooldownRemaining(SkillKind kind) => _cooldowns.GetValueOrDefault(kind);
    public bool IsBuffed(string id) => _effects.GetValueOrDefault(id) > 0;

    public bool Unlock(SkillKind kind, ExperienceModel experience)
    {
        SkillDefinition? definition = SkillCatalog.All.FirstOrDefault(s => s.Kind == kind);
        if (definition is null || Has(kind) || definition.Prerequisite is { } required && !Has(required)) return false;
        if (!experience.SpendPoint()) return false;
        _unlocked.Add(kind);
        return true;
    }

    public bool Activate(SkillKind kind)
    {
        SkillDefinition? definition = SkillCatalog.All.FirstOrDefault(s => s.Kind == kind);
        if (definition is null || !definition.Active || !Has(kind) || CooldownRemaining(kind) > 0) return false;
        _cooldowns[kind] = definition.Cooldown;
        _effects["burst"] = 1.0f;
        return true;
    }

    public void AddEffect(string id, float duration)
    {
        if (duration > 0) _effects[id] = Math.Max(_effects.GetValueOrDefault(id), duration);
    }

    public void Tick(float delta)
    {
        foreach (SkillKind kind in _cooldowns.Keys.ToArray()) _cooldowns[kind] = Math.Max(0, _cooldowns[kind] - delta);
        foreach (string id in _effects.Keys.ToArray()) _effects[id] = Math.Max(0, _effects[id] - delta);
    }

    public IReadOnlyList<SkillKind> RandomOptions(int seed, int count = 2)
    {
        var available = SkillCatalog.All.Where(s => !Has(s.Kind) && (s.Prerequisite is null || Has(s.Prerequisite.Value))).Select(s => s.Kind).ToList();
        var random = new Random(seed);
        return available.OrderBy(_ => random.Next()).Take(Math.Clamp(count, 0, available.Count)).ToArray();
    }

    public void Restore(IEnumerable<SkillKind> skills)
    {
        _unlocked.Clear();
        foreach (SkillKind skill in skills)
            if (SkillCatalog.All.Any(s => s.Kind == skill)) _unlocked.Add(skill);
        _cooldowns.Clear();
        _effects.Clear();
    }
}
