using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class StorageManager
{
    public static HashSet<Tile> storageTiles = new HashSet<Tile>();

    public static void AddTile(Tile tile)
    {
        if (storageTiles.Contains(tile))
        {
            return;
        }

        tile.inventory.isStored = true;
        storageTiles.Add(tile);
    }

    public static void RemoveTile(Tile tile)
    {
        if(storageTiles.Contains(tile) == false)
        {
            return;
        }

        tile.inventory.isStored = false;
        storageTiles.Remove(tile);
    }
}
