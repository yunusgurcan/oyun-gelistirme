using Godot;

public partial class Module7Verifier : Node
{
    public override async void _Ready()
    {
        try
        {
            VerifyGenerator();
            VerifyBalanceAndQuest();
            VerifyScene();
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            GD.Print("MODUL7_OK generator, navigation, terrain, AI, boss, quest, balance");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError($"MODUL7_FAIL {exception}");
            GetTree().Quit(1);
        }
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new Exception(message);
    }

    private static void VerifyGenerator()
    {
        foreach (int seed in new[] { 0, 1, 7319, -42, 2147483647 })
        {
            DungeonMap map = DungeonGenerator.Generate(seed);
            DungeonMap repeat = DungeonGenerator.Generate(seed);
            Check(map.Rooms.Count >= 3, "room count");
            Check(map.IsFloor(map.Start) && map.IsFloor(map.Npc) && map.IsFloor(map.Boss), "critical floor cells");
            HashSet<Vector2I> reachable = map.Reachable(map.Start);
            Check(reachable.Contains(map.Boss) && reachable.Contains(map.Npc), "critical paths");
            Check(map.Loot.All(reachable.Contains), "loot reachability");
            Check(map.CreatePathGrid().GetIdPath(map.Start, map.Boss).Count > 0, "A* boss path");
            for (int y = 0; y < DungeonMap.Height; y++)
                for (int x = 0; x < DungeonMap.Width; x++)
                    Check(map.Floor[x, y] == repeat.Floor[x, y], "seed determinism");
        }
        DungeonMap a = DungeonGenerator.Generate(7319), b = DungeonGenerator.Generate(7320);
        Check(a.Rooms.Count != b.Rooms.Count || a.Rooms.Where((room, i) => i < b.Rooms.Count && room != b.Rooms[i]).Any(), "different seeds");
    }

    private static void VerifyBalanceAndQuest()
    {
        Check(DungeonBalance.For(EnemyKind.Tank, 1).Health > DungeonBalance.For(EnemyKind.Fast, 1).Health, "tank health");
        Check(DungeonBalance.For(EnemyKind.Fast, 1).Speed > DungeonBalance.For(EnemyKind.Melee, 1).Speed, "fast speed");
        Check(DungeonBalance.For(EnemyKind.Boss, 4).Health > DungeonBalance.For(EnemyKind.Boss, 1).Health, "depth curve");
        Check(DungeonBalance.Difficulty(3, 0) < DungeonBalance.Difficulty(0, 3), "dynamic difficulty");
        var quest = new QuestJournal();
        quest.RecordKill(false);
        Check(quest.Kills == 0 && !quest.Claim(), "quest requires acceptance");
        quest.Accept();
        for (int i = 0; i < QuestJournal.RequiredKills; i++) quest.RecordKill(false);
        Check(!quest.CanClaim, "boss required");
        quest.RecordKill(true);
        Check(quest.Claim() && !quest.Claim() && quest.RewardClaimed, "single reward");
    }

    private void VerifyScene()
    {
        PackedScene scene = GD.Load<PackedScene>("res://scenes/module7_dungeon.tscn");
        var game = scene.Instantiate<DungeonGame>();
        AddChild(game);
        Check(game.Map != null && game.Player != null, "scene init");
        Check(game.Enemies.Count >= 6, "enemy roster");
        Check(game.Enemies.Any(enemy => enemy.Kind == EnemyKind.Boss), "boss spawned");
        Check(game.GetNode("GeneratedWorld/Floor") is TileMapLayer, "floor layer");
        Check(game.GetNode("GeneratedWorld/Walls") is TileMapLayer, "wall layer");
        Check(game.GetNode("GeneratedWorld/Decor") is TileMapLayer, "decoration layer");
        Check(game.GetNode("GeneratedWorld/NavigationRegion2D") is NavigationRegion2D, "nav region");
        game.Player.Position = game.Map.World(game.Map.Npc);
        game._Input(new InputEventKey { Keycode = Key.E, Pressed = true });
        game.ChooseDialogue(2);
        Check(!game.Quest.Accepted, "decline branch");
        game._Input(new InputEventKey { Keycode = Key.E, Pressed = true });
        game.ChooseDialogue(1);
        Check(game.Quest.Accepted, "accept branch");
        foreach (DungeonEnemy enemy in game.Enemies.Where(enemy => enemy.Kind != EnemyKind.Boss).Take(3).ToArray()) enemy.Hurt(9999, game.Player.Position);
        Check(game.Quest.Kills >= 3 && game.PlayerLevel >= 2, "kill progress and player curve");
        DungeonEnemy boss = game.Enemies.Single(enemy => enemy.Kind == EnemyKind.Boss);
        boss.Hurt(boss.Stats.Health / 2 + 1, game.Player.Position);
        Check(boss.BossPhase == 2, "boss phase");
        boss.Hurt(9999, game.Player.Position);
        Check(game.Quest.CanClaim, "boss quest progress");
        game._Input(new InputEventKey { Keycode = Key.E, Pressed = true });
        Check(game.Quest.RewardClaimed && !game.Quest.CanClaim, "reward once");
        game.Player.Position = game.Map.World(game.Map.Boss + Vector2I.Right);
        game._PhysicsProcess(0.016);
        Check(game.Won, "exit condition");
        int seed = game.Seed;
        game.StartDungeon(seed);
        Check(game.Seed == seed && game.Enemies.Count >= 6, "restart");
    }
}
