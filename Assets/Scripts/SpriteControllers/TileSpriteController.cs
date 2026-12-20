using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.U2D;
using UnityEngine.WSA;

public class TileSpriteController : MonoBehaviour
{
    SpriteAtlas terrainSprites;
    SpriteAtlas floorSprites;

    WorldController worldController;
    public void AssignAtlas()
    {
        terrainSprites = GameManager.instance.terrainAtlas;
        floorSprites = GameManager.instance.floorAtlas;
    }
    public void Init()
    {
        worldController = GameManager.GetWorldController();
    }
    public void SetTileSprite(GameObject tile, TerrainType type, FloorType floor)
    {
        SpriteRenderer renderer = tile.GetComponent<SpriteRenderer>();

        if (floor == FloorType.NONE)
        {
            renderer.sprite = terrainSprites.GetSprite(type.ToString());

            return;
        }

        renderer.sprite = floorSprites.GetSprite(floor.ToString());
    }

    public void OnTileTypeChange(Tile tileData, GameObject tileObj)
    {
        TerrainType type = tileData.terrainType;
        FloorType floor = tileData.floorType;

        SpriteRenderer renderer = tileObj.GetComponent<SpriteRenderer>();

        if (floor == FloorType.NONE)
        {
            renderer.sprite = terrainSprites.GetSprite(type.ToString());
        }
        else
        {
            worldController.worldGrid.InvalidatePathGraph();
            renderer.sprite = floorSprites.GetSprite(floor.ToString());
        }
    }

    public Sprite GetFloorSprite(FloorType type)
    {
        return floorSprites.GetSprite(type.ToString());
    }
}
