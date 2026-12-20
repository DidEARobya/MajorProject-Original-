using System;
using System.Collections.Generic;
using UnityEngine;

public static class BFS_Search
{
    // Finds the closest valid candidate within the nearest region that contains one
    public static Tile GetClosestTile<T>(RegionGraph regions, Tile start, Dictionary<Tile, T> candidates, Func<T, bool> isValid)
    {
        if (candidates.Count == 0)
        {
            return null;
        }

        List<RegionNode> entryNodes = regions.GetEntryNodes(start);
        Queue<RegionNode> openSet = new Queue<RegionNode>(entryNodes);
        HashSet<RegionNode> beenChecked = new HashSet<RegionNode>(entryNodes);

        while (openSet.Count > 0)
        {
            RegionNode current = openSet.Dequeue();
            Tile closest = GetClosestTileInRegion(current, start, candidates, isValid);

            if (closest != null)
            {
                return closest;
            }

            foreach (RegionNode neighbour in current.Neighbours)
            {
                if (beenChecked.Add(neighbour) == true)
                {
                    openSet.Enqueue(neighbour);
                }
            }
        }

        return null;
    }
    private static Tile GetClosestTileInRegion<T>(RegionNode region, Tile start, Dictionary<Tile, T> candidates, Func<T, bool> isValid)
    {
        int lowestDist = int.MaxValue;
        Tile closest = null;

        foreach (Tile tile in region.SearchTiles)
        {
            if (candidates.TryGetValue(tile, out T candidate) == false || isValid(candidate) == false)
            {
                continue;
            }

            int dist = Mathf.Abs(start.x - tile.x) + Mathf.Abs(start.y - tile.y);

            if (dist < lowestDist)
            {
                closest = tile;
                lowestDist = dist;
            }
        }

        return closest;
    }
}
