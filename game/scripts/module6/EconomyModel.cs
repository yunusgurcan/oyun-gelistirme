#nullable enable
using System;

public sealed class EconomyModel
{
    public int Score { get; private set; }
    public int Gold { get; private set; }
    public int HighScore { get; private set; }

    public void RewardEnemy(int wave, bool criticalFinish)
    {
        int reward = Math.Max(1, wave) * 3;
        Gold += reward;
        Score += reward * 10 + (criticalFinish ? 5 : 0);
        HighScore = Math.Max(HighScore, Score);
    }

    public bool Spend(int price)
    {
        if (price < 0 || Gold < price) return false;
        Gold -= price;
        return true;
    }

    public void GrantGold(int amount) { if (amount > 0) Gold += amount; }
    public void Restore(int score, int gold, int highScore)
    {
        Score = Math.Clamp(score, 0, 1_000_000);
        Gold = Math.Clamp(gold, 0, 1_000_000);
        HighScore = Math.Max(Score, Math.Clamp(highScore, 0, 1_000_000));
    }
}
