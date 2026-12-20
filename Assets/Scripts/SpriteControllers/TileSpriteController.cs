using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Draws world terrain and floors as two Tilemaps, floors above terrain
public class TileSpriteController : MonoBehaviour
{
    private SpriteAtlasCache _TerrainSprites;
    private SpriteAtlasCache _FloorSprites;

    private readonly Dictionary<TerrainType, TileBase> _TerrainTiles = new Dictionary<TerrainType, TileBase>();
    private readonly Dictionary<FloorType, TileBase> _FloorTiles = new Dictionary<FloorType, TileBase>();

    private Tilemap _TerrainTilemap;
    private Tilemap _FloorTilemap;

    public void AssignAtlas()
    {
        _TerrainSprites = new SpriteAtlasCache(GameManager.instance.terrainAtlas);
        _FloorSprites = new SpriteAtlasCache(GameManager.instance.floorAtlas);
    }

    public void DrawWorld(WorldGrid grid)
    {
        GameObject root = new GameObject("WorldTilemaps");
        root.AddComponent<Grid>();

        _TerrainTilemap = CreateTilemap(root.transform, "Terrain", 0);
        _FloorTilemap = CreateTilemap(root.transform, "Floors", 1);

        int size = grid.mapSize;
        TileBase[] terrainTiles = new TileBase[size * size];
        TileBase[] floorTiles = new TileBase[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Tile tile = grid.GetTile(x, y);
                int index = x + (y * size);

                terrainTiles[index] = GetTerrainTile(tile.terrainType);
                floorTiles[index] = GetFloorTile(tile.floorType);
            }
        }

        BoundsInt bounds = new BoundsInt(0, 0, 0, size, size, 1);
        _TerrainTilemap.SetTilesBlock(bounds, terrainTiles);
        _FloorTilemap.SetTilesBlock(bounds, floorTiles);

        grid.TileChanged += OnTileChanged;
    }

    public Sprite GetFloorSprite(FloorType type)
    {
        return _FloorSprites.GetSprite(type.ToString());
    }

    private void OnTileChanged(Tile tile)
    {
        Vector3Int position = new Vector3Int(tile.x, tile.y, 0);

        _TerrainTilemap.SetTile(position, GetTerrainTile(tile.terrainType));
        _FloorTilemap.SetTile(position, GetFloorTile(tile.floorType));
    }

    private Tilemap CreateTilemap(Transform parent, string name, int sortingOrder)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        Tilemap tilemap = obj.AddComponent<Tilemap>();

        // Sprites are placed by their pivot at the cell's corner, as the old per-tile objects were
        tilemap.tileAnchor = Vector3.zero;

        TilemapRenderer renderer = obj.AddComponent<TilemapRenderer>();
        renderer.sortingLayerName = "Background";
        renderer.sortingOrder = sortingOrder;

        return tilemap;
    }

    private TileBase GetTerrainTile(TerrainType type)
    {
        if (_TerrainTiles.TryGetValue(type, out TileBase cached) == true)
        {
            return cached;
        }

        TileBase tile = CreateTile(_TerrainSprites.GetSprite(type.ToString()), type.ToString());
        _TerrainTiles.Add(type, tile);

        return tile;
    }

    private TileBase GetFloorTile(FloorType type)
    {
        if (type == FloorType.NONE)
        {
            return null;
        }

        if (_FloorTiles.TryGetValue(type, out TileBase cached) == true)
        {
            return cached;
        }

        TileBase tile = CreateTile(_FloorSprites.GetSprite(type.ToString()), type.ToString());
        _FloorTiles.Add(type, tile);

        return tile;
    }

    private TileBase CreateTile(Sprite sprite, string name)
    {
        if (sprite == null)
        {
            Debug.LogWarning("Missing tile sprite: " + name);
        }

        UnityEngine.Tilemaps.Tile tile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
        tile.name = name;
        tile.sprite = sprite;
        tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;

        return tile;
    }
}
