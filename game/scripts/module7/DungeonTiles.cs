using Godot;

public static class DungeonTiles
{
    public const int FloorSource = 0;
    public const int EffectsSource = 1;
    public static readonly Vector2I FloorAtlas = new(0, 3);
    public static readonly Vector2I WallAtlas = new(1, 3);
    public static readonly Vector2I CornerAtlas = new(2, 3);
    public static readonly Vector2I DoorAtlas = new(3, 3);

    public static TileSet Create()
    {
        var tiles = new TileSet { TileSize = new Vector2I(16, 16) };
        tiles.AddCustomDataLayer();
        tiles.SetCustomDataLayerName(0, "move_cost");
        tiles.SetCustomDataLayerType(0, Variant.Type.Float);
        tiles.AddTerrainSet();
        tiles.SetTerrainSetMode(0, (TileSet.TerrainMode)0);
        tiles.AddTerrain(0);
        tiles.SetTerrainName(0, 0, "Zindan zemini");
        tiles.SetTerrainColor(0, 0, new Color("847879"));

        var atlas = new TileSetAtlasSource
        {
            Texture = GD.Load<Texture2D>("res://assets/module3/tiles/world_tileset.png"),
            TextureRegionSize = new Vector2I(16, 16)
        };
        tiles.AddSource(atlas, FloorSource);
        foreach (Vector2I cell in new[] { FloorAtlas, WallAtlas, CornerAtlas, DoorAtlas, new Vector2I(3, 1), new Vector2I(2, 0) }) atlas.CreateTile(cell);
        TileData floor = atlas.GetTileData(FloorAtlas, 0);
        floor.TerrainSet = 0;
        floor.Terrain = 0;
        foreach (TileSet.CellNeighbor side in new[] { TileSet.CellNeighbor.RightSide, TileSet.CellNeighbor.BottomSide, TileSet.CellNeighbor.LeftSide, TileSet.CellNeighbor.TopSide })
            floor.SetTerrainPeeringBit(side, 0);
        floor.SetCustomData("move_cost", 1f);
        atlas.GetTileData(WallAtlas, 0).SetCustomData("move_cost", 0f);
        int alt = atlas.CreateAlternativeTile(FloorAtlas);
        atlas.GetTileData(FloorAtlas, alt).Modulate = new Color("c8b8a6");
        atlas.GetTileData(FloorAtlas, alt).SetCustomData("move_cost", 1.1f);

        var effects = new TileSetAtlasSource
        {
            Texture = GD.Load<Texture2D>("res://assets/module3/effects/effects_sheet.png"),
            TextureRegionSize = new Vector2I(16, 16)
        };
        tiles.AddSource(effects, EffectsSource);
        effects.CreateTile(new Vector2I(0, 3));
        effects.SetTileAnimationColumns(new Vector2I(0, 3), 4);
        effects.SetTileAnimationFramesCount(new Vector2I(0, 3), 4);
        for (int i = 0; i < 4; i++) effects.SetTileAnimationFrameDuration(new Vector2I(0, 3), i, 0.13f);
        return tiles;
    }

    public static void Paint(DungeonMap map, TileMapLayer floor, TileMapLayer walls, TileMapLayer decor)
    {
        TileSet set = Create();
        floor.TileSet = set;
        walls.TileSet = set;
        decor.TileSet = set;
        floor.Clear(); walls.Clear(); decor.Clear();
        var terrainCells = new Godot.Collections.Array<Vector2I>();
        for (int y = 0; y < DungeonMap.Height; y++)
            for (int x = 0; x < DungeonMap.Width; x++)
            {
                var cell = new Vector2I(x, y);
                if (map.IsFloor(cell))
                {
                    terrainCells.Add(cell);
                    if ((x * 7 + y * 11 + map.Seed) % 13 == 0) floor.SetCell(cell, FloorSource, FloorAtlas, 1);
                    if ((x * 3 + y * 5 + map.Seed) % 47 == 0 && cell != map.Start && cell != map.Boss)
                        decor.SetCell(cell, EffectsSource, new Vector2I(0, 3));
                }
                else if (NearFloor(map, cell)) walls.SetCell(cell, FloorSource, WallAtlas);
            }
        // Terrain metadata and neighbor bits make adjacent ground tiles connect in the editor.
        floor.SetCellsTerrainConnect(terrainCells, 0, 0);
        // Restore a few alternate, worn tiles after the terrain brush has chosen its base tiles.
        foreach (Vector2I cell in terrainCells)
            if ((cell.X * 7 + cell.Y * 11 + map.Seed) % 13 == 0) floor.SetCell(cell, FloorSource, FloorAtlas, 1);
        walls.SetCell(map.Boss + Vector2I.Up * 2, FloorSource, DoorAtlas);
    }

    private static bool NearFloor(DungeonMap map, Vector2I cell)
    {
        for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) if (map.IsFloor(cell + new Vector2I(x, y))) return true;
        return false;
    }
}
