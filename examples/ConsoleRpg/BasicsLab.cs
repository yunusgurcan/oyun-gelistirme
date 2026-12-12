namespace ConsoleRpg;

public static class BasicsLab
{
    public const int MaximumLevel = 10;

    public static CharacterStats CreateStats(string levelText)
    {
        if (!int.TryParse(levelText, out int level))
            throw new FormatException("Seviye tam sayı olmalı.");
        if (level < 1 || level > MaximumLevel)
            throw new ArgumentOutOfRangeException(nameof(levelText), "Seviye 1–10 arasında olmalı.");

        double healthGrowth = level * 2.5;
        int maxHealth = 18 + (int)Math.Round(healthGrowth);
        return new CharacterStats(maxHealth, 4 + level, level / 2, 5 + level);
    }

    public static string RankByScore(int score)
    {
        if (score >= 12) return "Altın";
        else if (score >= 6) return "Gümüş";
        else return "Bronz";
    }
}
