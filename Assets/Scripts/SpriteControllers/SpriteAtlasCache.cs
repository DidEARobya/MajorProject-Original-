using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

// SpriteAtlas.GetSprite returns a new clone on every call, so each sprite is fetched once and reused
public class SpriteAtlasCache
{
    private readonly SpriteAtlas _Atlas;
    private readonly Dictionary<string, Sprite> _Sprites = new Dictionary<string, Sprite>();

    public SpriteAtlasCache(SpriteAtlas atlas)
    {
        _Atlas = atlas;

        if (_Atlas == null)
        {
            Debug.LogError("SpriteAtlasCache was given no atlas, so every sprite will be missing");
        }
    }

    public Sprite GetSprite(string name)
    {
        if (_Sprites.TryGetValue(name, out Sprite sprite) == true)
        {
            return sprite;
        }

        if (_Atlas != null)
        {
            sprite = _Atlas.GetSprite(name);
        }

        if (sprite == null && _Atlas != null)
        {
            Debug.LogWarning("Sprite '" + name + "' isn't in atlas '" + _Atlas.name + "', which holds " + _Atlas.spriteCount + " sprites: " + GetSpriteNames());
        }

        // Misses are cached too, so a missing sprite isn't looked up again
        _Sprites.Add(name, sprite);

        return sprite;
    }

    private string GetSpriteNames()
    {
        Sprite[] sprites = new Sprite[_Atlas.spriteCount];
        _Atlas.GetSprites(sprites);

        List<string> names = new List<string>(sprites.Length);

        foreach (Sprite sprite in sprites)
        {
            if (sprite == null)
            {
                continue;
            }

            names.Add(sprite.name);

            // GetSprites returns clones, which would otherwise leak
            Object.Destroy(sprite);
        }

        return string.Join(", ", names);
    }
}
