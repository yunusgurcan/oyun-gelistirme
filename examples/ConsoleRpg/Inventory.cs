namespace ConsoleRpg;

public sealed class Inventory
{
    private readonly List<Item> _items = [];
    private readonly Dictionary<string, int> _counts = new(StringComparer.OrdinalIgnoreCase);
    private readonly Queue<Item> _lootQueue = new();
    private readonly Stack<Item> _recentAdds = new();
    private readonly HashSet<string> _discovered = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Item> Items => _items;
    public IReadOnlyCollection<string> Discovered => _discovered;
    public int PendingLoot => _lootQueue.Count;

    public void Add(Item item)
    {
        _items.Add(item);
        _counts[item.Name] = Count(item.Name) + 1;
        _recentAdds.Push(item);
        _discovered.Add(item.Name);
    }

    public int Count(string name) => _counts.GetValueOrDefault(name);

    public void QueueLoot(Item item) => _lootQueue.Enqueue(item);

    public Item? TakeLoot()
    {
        if (_lootQueue.Count == 0) return null;
        Item item = _lootQueue.Dequeue();
        Add(item);
        return item;
    }

    public bool UsePotion(Player player)
    {
        int index = _items.FindIndex(item => item.Kind == ItemKind.Potion);
        if (index < 0 || !player.IsAlive || player.Health == player.Stats.MaxHealth) return false;
        Item item = _items[index];
        _items.RemoveAt(index);
        _counts[item.Name]--;
        player.Heal(item.Value);
        return true;
    }

    public Item? UndoLastAdd()
    {
        while (_recentAdds.Count > 0)
        {
            Item item = _recentAdds.Pop();
            int index = _items.FindLastIndex(candidate => candidate == item);
            if (index < 0) continue;
            _items.RemoveAt(index);
            _counts[item.Name]--;
            return item;
        }
        return null;
    }
}
