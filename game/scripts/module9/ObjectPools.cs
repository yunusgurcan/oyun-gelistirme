#nullable enable
using Godot;
using System.Diagnostics;

namespace Module9;

public sealed class ObjectPool<T> where T : class
{
    private readonly Func<T> _create;
    private readonly Action<T>? _onRent;
    private readonly Action<T>? _onReturn;
    private readonly Stack<T> _free = new();
    private readonly HashSet<T> _active = new();
    private readonly List<T> _activeItems = new();
    public int Created { get; private set; }
    public int Active => _active.Count;
    public int Available => _free.Count;

    public ObjectPool(Func<T> create, Action<T>? onRent = null, Action<T>? onReturn = null, int preload = 0)
    {
        _create = create; _onRent = onRent; _onReturn = onReturn;
        for (int i = 0; i < preload; i++) _free.Push(New());
    }
    private T New() { Created++; return _create(); }
    public T Rent()
    {
        T item = _free.Count > 0 ? _free.Pop() : New();
        if (!_active.Add(item)) throw new InvalidOperationException("Pool item rented twice");
        _activeItems.Add(item);
        _onRent?.Invoke(item);
        return item;
    }
    public void Return(T item)
    {
        if (!_active.Remove(item)) throw new InvalidOperationException("Pool item was not active");
        _activeItems.Remove(item);
        _onReturn?.Invoke(item); _free.Push(item);
    }
    public bool OwnsActive(T item) => _active.Contains(item);
    public T[] ActiveSnapshot() => _active.ToArray();
    public T ActiveAt(int index) => _activeItems[index];
}

public partial class PooledProjectile : Node2D
{
    public Vector2 Velocity;
    public int Damage;
    public bool EnemyOwned;
    public float Lifetime;
    public bool Active { get; private set; }
    private Polygon2D _shape = null!;
    public override void _Ready()
    {
        _shape = new Polygon2D { Polygon = new[] { new Vector2(0, -3), new Vector2(3, 0), new Vector2(0, 3), new Vector2(-3, 0) } };
        AddChild(_shape); Hide();
    }
    public void Activate(Vector2 position, Vector2 direction, int damage, bool enemyOwned)
    {
        Position = position; Velocity = direction.Normalized() * 120; Damage = damage; EnemyOwned = enemyOwned; Lifetime = 2;
        Active = true; Visible = true; _shape.Color = enemyOwned ? new Color("ef778c") : new Color("86d7d8");
    }
    public void Deactivate() { Active = false; Visible = false; Velocity = Vector2.Zero; }
    public bool Step(float delta, Rect2 bounds)
    {
        if (!Active) return false;
        Position += Velocity * delta; Lifetime -= delta;
        return Lifetime > 0 && bounds.HasPoint(Position);
    }
}

public partial class PooledEffect : Node2D
{
    private float _remaining;
    private Polygon2D _shape = null!;
    public override void _Ready()
    {
        _shape = new Polygon2D { Polygon = new[] { new Vector2(-3, -3), new Vector2(3, -3), new Vector2(3, 3), new Vector2(-3, 3) } };
        AddChild(_shape); Hide();
    }
    public void Activate(Vector2 position, Color color)
    {
        Position = position; _remaining = 0.25f; _shape.Color = color; Visible = true; Modulate = Colors.White;
    }
    public bool Step(float delta)
    {
        _remaining -= delta;
        Modulate = new Color(1, 1, 1, Mathf.Clamp(_remaining / 0.25f, 0, 1));
        return _remaining > 0;
    }
    public void Deactivate() => Hide();
}

public readonly record struct PoolBenchmark(long DirectBytes, long PooledBytes, long DirectTicks, long PooledTicks, int ObjectsCreated)
{
    public string Summary => $"direct={DirectBytes} B/{DirectTicks} ticks; pooled={PooledBytes} B/{PooledTicks} ticks; created={ObjectsCreated}";
}

public static class PoolProfiler
{
    private sealed class BulletState { public int X; public int Y; }
    private static object? _sink;
    public static PoolBenchmark Run(int iterations = 20_000)
    {
        // Warm JIT before measuring; compare allocations, not an assumed wall-time speedup.
        var warm = new BulletState(); warm.X++;
        GC.Collect(); GC.WaitForPendingFinalizers();
        long directBefore = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        int checksum = 0;
        for (int i = 0; i < iterations; i++) { var bullet = new BulletState { X = i, Y = i + 1 }; checksum += bullet.X ^ bullet.Y; _sink = bullet; }
        long directTicks = Stopwatch.GetTimestamp() - start;
        long directBytes = GC.GetAllocatedBytesForCurrentThread() - directBefore;

        var pool = new ObjectPool<BulletState>(() => new BulletState(), preload: 64);
        GC.Collect(); GC.WaitForPendingFinalizers();
        long pooledBefore = GC.GetAllocatedBytesForCurrentThread();
        start = Stopwatch.GetTimestamp();
        for (int i = 0; i < iterations; i++) { BulletState bullet = pool.Rent(); bullet.X = i; bullet.Y = i + 1; checksum += bullet.X ^ bullet.Y; pool.Return(bullet); }
        long pooledTicks = Stopwatch.GetTimestamp() - start;
        long pooledBytes = GC.GetAllocatedBytesForCurrentThread() - pooledBefore;
        GC.KeepAlive(checksum); GC.KeepAlive(_sink);
        return new PoolBenchmark(directBytes, pooledBytes, directTicks, pooledTicks, pool.Created);
    }
}
