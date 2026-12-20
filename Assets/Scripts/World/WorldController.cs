using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class WorldController : MonoBehaviour
{
    [System.NonSerialized]
    public WorldGrid worldGrid;
    public MouseController mouseController;

    public Camera camera;
    public Unity.Cinemachine.CinemachineCamera vCamera;

    public GameObject cameraBounds;

    private void Awake()
    {
        camera = Camera.main;

        if (vCamera == null)
        {
            vCamera = FindAnyObjectByType<Unity.Cinemachine.CinemachineCamera>();
        }
    }
    public void Init(TileSpriteController tileSpriteController)
    {
        worldGrid = new WorldGrid();
        // Cinemachine drives the main camera, so centre the virtual camera instead
        if (vCamera == null)
        {
            Debug.LogError("WorldController: no CinemachineCamera found to centre on the map.");
        }
        else
        {
            vCamera.transform.position = new Vector3(worldGrid.mapSize / 2, worldGrid.mapSize / 2, -10);
        }

        cameraBounds.transform.position = new Vector3(worldGrid.mapSize / 2, (worldGrid.mapSize / 2) - 0.5f, 0);
        cameraBounds.transform.localScale = new Vector3(worldGrid.mapSize, worldGrid.mapSize + 1, 1);

        for (int x = 0; x < worldGrid.mapSize; x++)
        {
            for (int y = 0; y < worldGrid.mapSize; y++)
            {
                worldGrid.GetTile(x, y).SetNeighbours();
            }
        }

        tileSpriteController.DrawWorld(worldGrid);
    }
    public void GenerateTerrain()
    {
        int[,] caValues = worldGrid.cellularAutomataValues;

        for (int x = 0; x < worldGrid.mapSize; x++)
        {
            for (int y = 0; y < worldGrid.mapSize; y++)
            {
                int rand = Utility.GetRandomInt(0, 100);

                if (caValues[x, y] == 0)
                {
                    if(rand < 70)
                    {
                        ObjectManager.SpawnOre(OreType.STONE_ORE, worldGrid.GetTile(x, y));
                    }
                    else
                    {
                        ObjectManager.SpawnOre(OreType.IRON_ORE, worldGrid.GetTile(x, y));
                    }
                }
                else
                {
                    Tile tile = worldGrid.GetTile(x, y);

                    if(rand < ThingsDataHandler.GetTerrainData(tile.terrainType).randomPlantGrowthChance)
                    {
                        PlantState state = (PlantState)Utility.GetRandomInt(0, 4);
                        ObjectManager.SpawnPlant(PlantType.OAK_TREE, tile, state);
                    }
                }
            }
        }

        GameManager.GetRegionManager().UpdateMaps();
    }
    public Vector2 GetWorldToCell(Vector2 pos)
    {
        int x = Mathf.FloorToInt(pos.x);
        int y = Mathf.FloorToInt(pos.y);

        return new Vector2(x, y);
    }
    public Vector2 GetWorldToCellCentre(Vector2 pos)
    {
        int x = Mathf.FloorToInt(pos.x + 0.5f);
        int y = Mathf.FloorToInt(pos.y + 0.5f);

        return new Vector2(x, y);
    }
}
