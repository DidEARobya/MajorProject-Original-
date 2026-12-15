using System.Collections.Generic;

public class RegionNode
{
    public Tile[] SearchTiles;
    public List<RegionNode> Neighbours = new List<RegionNode>();
}

// Read-only copy of the regions, safe to use on worker threads
public class RegionGraph
{
    private readonly RegionNode[,] _NodeAtTile;

    // Main thread only
    public RegionGraph(List<Region> regions, int mapSize)
    {
        _NodeAtTile = new RegionNode[mapSize, mapSize];

        Dictionary<Region, RegionNode> nodes = new Dictionary<Region, RegionNode>();

        foreach (Region region in regions)
        {
            RegionNode node = new RegionNode();

            node.SearchTiles = new Tile[region.searchTiles.Count];
            region.searchTiles.CopyTo(node.SearchTiles);

            foreach (Tile tile in region.tiles)
            {
                _NodeAtTile[tile.x, tile.y] = node;
            }

            nodes.Add(region, node);
        }

        foreach (KeyValuePair<Region, RegionNode> pair in nodes)
        {
            foreach (Region neighbour in pair.Key.GetNeighbours())
            {
                if (nodes.TryGetValue(neighbour, out RegionNode node) == true)
                {
                    pair.Value.Neighbours.Add(node);
                }
            }
        }
    }
    // Impassable tiles have no region, so they are entered from the adjacent ones
    public List<RegionNode> GetEntryNodes(Tile tile)
    {
        List<RegionNode> entryNodes = new List<RegionNode>();
        RegionNode node = _NodeAtTile[tile.x, tile.y];

        if (node != null)
        {
            entryNodes.Add(node);
            return entryNodes;
        }

        foreach (Tile adjacent in tile.GetAdjacentNeigbours())
        {
            node = _NodeAtTile[adjacent.x, adjacent.y];

            if (node != null && entryNodes.Contains(node) == false)
            {
                entryNodes.Add(node);
            }
        }

        return entryNodes;
    }
}
