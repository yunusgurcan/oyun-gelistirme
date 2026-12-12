namespace ConsoleRpg;

public delegate void GameMessage(string text);

public sealed class GameEvents
{
    public event GameMessage? Message;
    public event Action<Enemy>? EnemyDefeated;
    public event Action<Item>? LootFound;

    public void PublishMessage(string text) => Message?.Invoke(text);
    public void PublishDefeat(Enemy enemy) => EnemyDefeated?.Invoke(enemy);
    public void PublishLoot(Item item) => LootFound?.Invoke(item);
}
