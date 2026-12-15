using System.Collections.Generic;
using UnityEngine;

// Read-only copy of tile costs and accessibility, safe to use on worker threads
public class Path_TileGraph
{
    public readonly int Size;
    public int TileCount => _Tiles.Length;

    private readonly Tile[] _Tiles;
    private readonly int[] _Costs;
    private readonly bool[] _IsImpassable;

    // Main thread only
    public Path_TileGraph(WorldGrid grid)
    {
        Size = grid.mapSize;

        _Tiles = new Tile[Size * Size];
        _Costs = new int[Size * Size];
        _IsImpassable = new bool[Size * Size];

        for (int x = 0; x < Size; x++)
        {
            for (int y = 0; y < Size; y++)
            {
                Tile tile = grid.GetTile(x, y);
                int index = GetIndex(x, y);

                _Tiles[index] = tile;
                _Costs[index] = tile.GetCost(true);

                // Read directly, IsAccessible() opens doors
                _IsImpassable[index] = tile.accessibility == Accessibility.IMPASSABLE;
            }
        }
    }
    public int GetIndex(int x, int y)
    {
        return x * Size + y;
    }
    public Tile GetTile(int index)
    {
        return _Tiles[index];
    }
    public int GetCost(int index)
    {
        return _Costs[index];
    }
    public void GetNeighbours(int index, List<int> neighbours)
    {
        neighbours.Clear();

        int currentX = index / Size;
        int currentY = index % Size;

        for (int x = Mathf.Max(0, currentX - 1); x <= Mathf.Min(Size - 1, currentX + 1); x++)
        {
            for (int y = Mathf.Max(0, currentY - 1); y <= Mathf.Min(Size - 1, currentY + 1); y++)
            {
                int neighbour = GetIndex(x, y);

                if (neighbour == index || _IsImpassable[neighbour] == true)
                {
                    continue;
                }

                if (IsClippingCorner(currentX, currentY, x, y) == true)
                {
                    continue;
                }

                neighbours.Add(neighbour);
            }
        }
    }
    private bool IsClippingCorner(int currentX, int currentY, int neighbourX, int neighbourY)
    {
        if (currentX == neighbourX || currentY == neighbourY)
        {
            return false;
        }

        return _IsImpassable[GetIndex(neighbourX, currentY)] == true || _IsImpassable[GetIndex(currentX, neighbourY)] == true;
    }
}
