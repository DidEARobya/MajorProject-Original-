using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Shares one tile asset per sprite and colour pair across every overlay layer
public class TileOverlayTileCache
{
    private readonly Dictionary<(Sprite, Color), TileBase> _Tiles = new Dictionary<(Sprite, Color), TileBase>();

    public Sprite DefaultSprite { get; private set; }

    public TileOverlayTileCache()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.filterMode = FilterMode.Point;
        texture.Apply();

        // Bottom-left pivot, matching the world's tile sprites
        DefaultSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), Vector2.zero, 1);
    }

    public TileBase GetTile(Sprite sprite, Color colour)
    {
        if (sprite == null)
        {
            sprite = DefaultSprite;
        }

        if (_Tiles.TryGetValue((sprite, colour), out TileBase cached) == true)
        {
            return cached;
        }

        UnityEngine.Tilemaps.Tile tile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();
        tile.sprite = sprite;
        tile.color = colour;
        tile.colliderType = UnityEngine.Tilemaps.Tile.ColliderType.None;

        _Tiles.Add((sprite, colour), tile);

        return tile;
    }
}
