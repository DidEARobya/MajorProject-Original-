using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileOverlayLayer
{
    private readonly Tilemap _Tilemap;
    private readonly TilemapRenderer _Renderer;
    private readonly TileOverlayTileCache _TileCache;

    public string Id { get; private set; }

    // False for debug layers in release builds, where every write is ignored
    public bool IsEnabled { get; private set; }

    public TileOverlayLayer(TileOverlayLayerData data, Transform parent, TileOverlayTileCache tileCache, bool isEnabled)
    {
        Id = data.Id;
        IsEnabled = isEnabled;
        _TileCache = tileCache;

        GameObject obj = new GameObject("Overlay: " + data.Id);
        obj.transform.SetParent(parent, false);

        _Tilemap = obj.AddComponent<Tilemap>();

        // Cells start at their bottom-left corner, like the world's tiles
        _Tilemap.tileAnchor = Vector3.zero;

        _Renderer = obj.AddComponent<TilemapRenderer>();
        _Renderer.sortingLayerName = data.SortingLayer;
        _Renderer.sortingOrder = data.Order;

        obj.SetActive(isEnabled);
    }

    public void SetColour(int x, int y, Color colour)
    {
        SetSprite(x, y, null, colour);
    }

    public void SetSprite(int x, int y, Sprite sprite, Color colour)
    {
        if (IsEnabled == false)
        {
            return;
        }

        _Tilemap.SetTile(new Vector3Int(x, y, 0), _TileCache.GetTile(sprite, colour));
    }

    public void SetArea(RectInt area, Color colour)
    {
        if (IsEnabled == false || area.width <= 0 || area.height <= 0)
        {
            return;
        }

        TileBase tile = _TileCache.GetTile(null, colour);
        TileBase[] tiles = new TileBase[area.width * area.height];

        for (int i = 0; i < tiles.Length; i++)
        {
            tiles[i] = tile;
        }

        _Tilemap.SetTilesBlock(new BoundsInt(area.x, area.y, 0, area.width, area.height, 1), tiles);
    }

    public void SetCells(IReadOnlyList<Vector2Int> cells, Color colour)
    {
        if (IsEnabled == false || cells.Count == 0)
        {
            return;
        }

        TileBase tile = _TileCache.GetTile(null, colour);
        Vector3Int[] positions = new Vector3Int[cells.Count];
        TileBase[] tiles = new TileBase[cells.Count];

        for (int i = 0; i < cells.Count; i++)
        {
            positions[i] = new Vector3Int(cells[i].x, cells[i].y, 0);
            tiles[i] = tile;
        }

        _Tilemap.SetTiles(positions, tiles);
    }

    public void Clear(int x, int y)
    {
        if (IsEnabled == false)
        {
            return;
        }

        _Tilemap.SetTile(new Vector3Int(x, y, 0), null);
    }

    public void ClearAll()
    {
        if (IsEnabled == false)
        {
            return;
        }

        _Tilemap.ClearAllTiles();
    }

    public void SetVisible(bool isVisible)
    {
        _Renderer.enabled = isVisible;
    }
}
