using Godot;

public sealed class DungeonMap
{
    public const int Width = 42;
    public const int Height = 28;
    public const int CellSize = 16;
    public readonly bool[,] Floor = new bool[Width, Height];
    public readonly List<Rect2I> Rooms = new();
    public readonly List<Vector2I> Loot = new();
    public Vector2I Start;
    public Vector2I Npc;
    public Vector2I Boss;
    public int Seed;

    public bool IsFloor(Vector2I cell) => cell.X >= 0 && cell.Y >= 0 && cell.X < Width && cell.Y < Height && Floor[cell.X, cell.Y];
    public Vector2 World(Vector2I cell) => (Vector2)cell * CellSize + Vector2.One * CellSize / 2f;
    public Vector2I Cell(Vector2 world) => new(Mathf.FloorToInt(world.X / CellSize), Mathf.FloorToInt(world.Y / CellSize));

    public HashSet<Vector2I> Reachable(Vector2I origin)
    {
        var seen = new HashSet<Vector2I>();
        if (!IsFloor(origin)) return seen;
        var queue = new Queue<Vector2I>();
        queue.Enqueue(origin);
        seen.Add(origin);
        Vector2I[] directions = { Vector2I.Up, Vector2I.Down, Vector2I.Left, Vector2I.Right };
        while (queue.Count > 0)
        {
            Vector2I cell = queue.Dequeue();
            foreach (Vector2I direction in directions)
            {
                Vector2I next = cell + direction;
                if (IsFloor(next) && seen.Add(next)) queue.Enqueue(next);
            }
        }
        return seen;
    }

    public AStarGrid2D CreatePathGrid()
    {
        var grid = new AStarGrid2D { Region = new Rect2I(0, 0, Width, Height), CellSize = Vector2.One * CellSize, DiagonalMode = AStarGrid2D.DiagonalModeEnum.Never };
        grid.Update();
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                if (!Floor[x, y]) grid.SetPointSolid(new Vector2I(x, y));
        return grid;
    }
}

public static class DungeonGenerator
{
    public static DungeonMap Generate(int seed)
    {
        var map = new DungeonMap { Seed = seed };
        var random = new Random(seed);
        // A guaranteed entry room makes every seed playable. Other rooms vary by seed.
        AddRoom(map, new Rect2I(2, 2, 8, 7));
        for (int attempt = 0; attempt < 110 && map.Rooms.Count < 9; attempt++)
        {
            int w = random.Next(5, 10), h = random.Next(5, 9);
            var room = new Rect2I(random.Next(2, DungeonMap.Width - w - 2), random.Next(2, DungeonMap.Height - h - 2), w, h);
            if (map.Rooms.Any(existing => existing.Grow(2).Intersects(room))) continue;
            AddRoom(map, room);
        }
        // A fallback is useful even if the random placer has an unusually bad run.
        if (map.Rooms.Count < 3) AddRoom(map, new Rect2I(30, 18, 8, 7));
        for (int i = 1; i < map.Rooms.Count; i++)
        {
            Vector2I previous = Center(map.Rooms[i - 1]);
            Vector2I current = Center(map.Rooms[i]);
            if (random.Next(2) == 0) { DigHorizontal(map, previous.X, current.X, previous.Y); DigVertical(map, previous.Y, current.Y, current.X); }
            else { DigVertical(map, previous.Y, current.Y, previous.X); DigHorizontal(map, previous.X, current.X, current.Y); }
        }
        map.Start = Center(map.Rooms[0]);
        map.Npc = map.Start + Vector2I.Right * 2;
        map.Boss = Center(map.Rooms[^1]);
        for (int i = 1; i < map.Rooms.Count - 1; i++)
            map.Loot.Add(Center(map.Rooms[i]));
        return map;
    }

    private static Vector2I Center(Rect2I room) => room.Position + room.Size / 2;
    private static void AddRoom(DungeonMap map, Rect2I room)
    {
        map.Rooms.Add(room);
        for (int y = room.Position.Y; y < room.End.Y; y++)
            for (int x = room.Position.X; x < room.End.X; x++) map.Floor[x, y] = true;
    }
    private static void DigHorizontal(DungeonMap map, int a, int b, int y)
    {
        for (int x = Math.Min(a, b); x <= Math.Max(a, b); x++) map.Floor[x, y] = true;
    }
    private static void DigVertical(DungeonMap map, int a, int b, int x)
    {
        for (int y = Math.Min(a, b); y <= Math.Max(a, b); y++) map.Floor[x, y] = true;
    }
}
