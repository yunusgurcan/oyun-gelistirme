#nullable enable
using System;
using System.IO;
using System.Text.Json;
using Godot;

public sealed class ArenaSaveData
{
    public int Version { get; set; } = SaveService.CurrentVersion;
    public int Slot { get; set; }
    public int Wave { get; set; } = 1;
    public bool Completed { get; set; }
    public int MaxHealth { get; set; } = 40;
    public int Health { get; set; } = 40;
    public int Level { get; set; } = 1;
    public int Xp { get; set; }
    public int SkillPoints { get; set; }
    public int Score { get; set; }
    public int Gold { get; set; }
    public int HighScore { get; set; }
    public WeaponKind Equipped { get; set; } = WeaponKind.Sword;
    public int EquipmentBonus { get; set; }
    public Dictionary<string, int> Upgrades { get; set; } = new();
    public List<SkillKind> Skills { get; set; } = new();
    public List<ItemStack?> Inventory { get; set; } = new();
}

public sealed class SaveService
{
    public const int CurrentVersion = 1;
    private readonly string _directory;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public SaveService(string? directory = null)
    {
        _directory = directory ?? ProjectSettings.GlobalizePath("user://module6");
    }

    public string SlotPath(int slot) => Path.Combine(_directory, $"slot_{slot}.json");

    public void Save(ArenaSaveData data)
    {
        if (!Validate(data)) throw new InvalidDataException("Kayıt verisi geçersiz.");
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SlotPath(data.Slot), JsonSerializer.Serialize(data, Options));
    }

    public bool TryLoad(int slot, out ArenaSaveData? data)
    {
        data = null;
        if (slot is < 0 or > 2 || !File.Exists(SlotPath(slot))) return false;
        try
        {
            ArenaSaveData? parsed = JsonSerializer.Deserialize<ArenaSaveData>(File.ReadAllText(SlotPath(slot)));
            if (parsed is null || parsed.Slot != slot || !Validate(parsed)) return false;
            data = parsed;
            return true;
        }
        catch (Exception error) when (error is IOException or JsonException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public int ReadHighScore()
    {
        string path = Path.Combine(_directory, "high_score.json");
        if (!File.Exists(path)) return 0;
        try
        {
            int? value = JsonSerializer.Deserialize<int>(File.ReadAllText(path));
            return Math.Clamp(value ?? 0, 0, 1_000_000);
        }
        catch (Exception error) when (error is IOException or JsonException or UnauthorizedAccessException) { return 0; }
    }

    public void RecordHighScore(int score)
    {
        int best = Math.Max(ReadHighScore(), Math.Clamp(score, 0, 1_000_000));
        Directory.CreateDirectory(_directory);
        File.WriteAllText(Path.Combine(_directory, "high_score.json"), JsonSerializer.Serialize(best));
    }

    public static bool Validate(ArenaSaveData? data)
    {
        if (data is null || data.Version != CurrentVersion || data.Slot is < 0 or > 2 || data.Wave is < 1 or > 99 || data.Completed && data.Wave < 3)
            return false;
        if (data.MaxHealth is < 1 or > 1000 || data.Health < 1 || data.Health > data.MaxHealth || data.Level is < 1 or > 20)
            return false;
        int nextThreshold = data.Level * data.Level * 20;
        if (data.Xp < 0 || data.Xp >= nextThreshold || data.SkillPoints < 0 || data.SkillPoints > data.Level - 1)
            return false;
        if (data.Score is < 0 or > 1_000_000 || data.Gold is < 0 or > 1_000_000 || data.HighScore is < 0 or > 1_000_000 || data.HighScore < data.Score)
            return false;
        if (!Enum.IsDefined(data.Equipped) || data.EquipmentBonus is < 0 or > 20 || data.Inventory is null || data.Inventory.Count != InventoryModel.Capacity || data.Upgrades is null || data.Skills is null)
            return false;
        foreach (ItemStack? stack in data.Inventory)
            if (stack is not null && (!ItemCatalog.TryGet(stack.ItemId, out var definition) || stack.Count < 1 || stack.Count > definition.MaxStack))
                return false;
        foreach (var pair in data.Upgrades)
            if (!Enum.TryParse<WeaponKind>(pair.Key, out WeaponKind kind) || !Enum.IsDefined(kind) || pair.Value is < 0 or > 20) return false;
        HashSet<SkillKind> savedSkills = data.Skills.ToHashSet();
        if (savedSkills.Count != data.Skills.Count || savedSkills.Count + data.SkillPoints > data.Level - 1) return false;
        foreach (SkillKind kind in savedSkills)
        {
            SkillDefinition? definition = SkillCatalog.All.FirstOrDefault(s => s.Kind == kind);
            if (definition is null || definition.Prerequisite is { } required && !savedSkills.Contains(required)) return false;
        }
        return true;
    }
}
