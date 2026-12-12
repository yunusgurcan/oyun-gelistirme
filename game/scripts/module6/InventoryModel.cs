#nullable enable
using System;

public enum ItemKind { Potion, Iron, Charm, Coin }
public sealed record ItemDefinition(string Id, string Name, ItemKind Kind, int MaxStack, int Price, int Healing = 0, int AttackBonus = 0);
public sealed record ItemStack(string ItemId, int Count);

public static class ItemCatalog
{
    public static readonly ItemDefinition Potion = new("potion", "İksir", ItemKind.Potion, 5, 12, Healing: 15);
    public static readonly ItemDefinition Iron = new("iron", "Demir", ItemKind.Iron, 10, 8);
    public static readonly ItemDefinition Charm = new("charm", "Tılsım", ItemKind.Charm, 1, 35, AttackBonus: 2);
    public static readonly ItemDefinition Coin = new("coin", "Altın", ItemKind.Coin, 99, 1);
    private static readonly Dictionary<string, ItemDefinition> All = new(StringComparer.Ordinal)
    {
        [Potion.Id] = Potion, [Iron.Id] = Iron, [Charm.Id] = Charm, [Coin.Id] = Coin
    };
    public static bool TryGet(string id, out ItemDefinition definition) => All.TryGetValue(id, out definition!);
}

public sealed class InventoryModel
{
    public const int Capacity = 8;
    private readonly ItemStack?[] _slots = new ItemStack?[Capacity];
    public ItemStack? Get(int index) => index is >= 0 and < Capacity ? _slots[index] : null;
    public IReadOnlyList<ItemStack?> Slots => _slots;

    public int Add(string id, int amount)
    {
        if (!ItemCatalog.TryGet(id, out var definition) || amount <= 0) return amount;
        int remaining = amount;
        for (int i = 0; i < Capacity && remaining > 0; i++)
        {
            if (_slots[i] is not { } stack || stack.ItemId != id || stack.Count >= definition.MaxStack) continue;
            int placed = Math.Min(remaining, definition.MaxStack - stack.Count);
            _slots[i] = stack with { Count = stack.Count + placed };
            remaining -= placed;
        }
        for (int i = 0; i < Capacity && remaining > 0; i++)
        {
            if (_slots[i] is not null) continue;
            int placed = Math.Min(remaining, definition.MaxStack);
            _slots[i] = new ItemStack(id, placed);
            remaining -= placed;
        }
        return remaining;
    }

    public bool Consume(int index, int amount = 1)
    {
        if (Get(index) is not { } stack || amount <= 0 || stack.Count < amount) return false;
        _slots[index] = stack.Count == amount ? null : stack with { Count = stack.Count - amount };
        return true;
    }

    public ItemStack? Drop(int index)
    {
        ItemStack? item = Get(index);
        if (item is not null) _slots[index] = null;
        return item;
    }

    public bool MoveOrMerge(int from, int to)
    {
        if (from == to || Get(from) is not { } source || to is < 0 or >= Capacity) return false;
        ItemStack? target = _slots[to];
        ItemDefinition definition = ItemCatalog.TryGet(source.ItemId, out var item) ? item : throw new InvalidOperationException();
        if (target is not null && target.ItemId == source.ItemId && target.Count < definition.MaxStack)
        {
            int moved = Math.Min(source.Count, definition.MaxStack - target.Count);
            _slots[to] = target with { Count = target.Count + moved };
            _slots[from] = moved == source.Count ? null : source with { Count = source.Count - moved };
        }
        else
        {
            _slots[to] = source;
            _slots[from] = target;
        }
        return true;
    }

    public int Count(string id) => _slots.Where(s => s?.ItemId == id).Sum(s => s!.Count);

    public void Restore(IReadOnlyList<ItemStack?> saved)
    {
        Array.Clear(_slots);
        for (int i = 0; i < Math.Min(Capacity, saved.Count); i++)
        {
            ItemStack? stack = saved[i];
            if (stack is not null && ItemCatalog.TryGet(stack.ItemId, out var definition) && stack.Count is > 0 && stack.Count <= definition.MaxStack)
                _slots[i] = stack;
        }
    }
}
