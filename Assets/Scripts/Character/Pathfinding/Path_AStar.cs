using Priority_Queue;
using System.Collections.Generic;
using UnityEngine;

public class Path_AStar
{
    Queue<Tile> path = new Queue<Tile>();

    public Tile destination;

    public bool TilePathfind(Path_TileGraph graph, Tile start, Tile end, bool acceptNeighbours)
    {
        int startIndex = graph.GetIndex(start.x, start.y);
        int endIndex = graph.GetIndex(end.x, end.y);

        // Search state is kept per path so the graph can be shared
        float[] gCosts = new float[graph.TileCount];
        int[] cameFrom = new int[graph.TileCount];
        bool[] isClosed = new bool[graph.TileCount];
        List<int> neighbours = new List<int>(8);

        SimplePriorityQueue<int> openSet = new SimplePriorityQueue<int>();
        openSet.Enqueue(startIndex, 0);

        while (openSet.Count > 0)
        {
            int current = openSet.Dequeue();
            isClosed[current] = true;

            if (IsDestination(graph, current, endIndex, acceptNeighbours) == true)
            {
                RetraceTilePath(graph, startIndex, current, cameFrom);
                return true;
            }

            graph.GetNeighbours(current, neighbours);

            foreach (int neighbour in neighbours)
            {
                if (isClosed[neighbour] == true)
                {
                    continue;
                }

                float tentativeGScore = gCosts[current] + DistanceBetween(graph, current, neighbour);
                bool isOpen = openSet.Contains(neighbour);

                if (isOpen == true && tentativeGScore >= gCosts[neighbour])
                {
                    continue;
                }

                gCosts[neighbour] = tentativeGScore;
                cameFrom[neighbour] = current;

                float fCost = tentativeGScore + DistanceBetween(graph, neighbour, endIndex);

                if (isOpen == true)
                {
                    openSet.UpdatePriority(neighbour, fCost);
                }
                else
                {
                    openSet.Enqueue(neighbour, fCost);
                }
            }
        }

        return false;
    }
    public bool IsRegionPathable(RegionGraph regions, Tile start, Tile end)
    {
        HashSet<RegionNode> endNodes = new HashSet<RegionNode>(regions.GetEntryNodes(end));

        if (endNodes.Count == 0)
        {
            return false;
        }

        List<RegionNode> startNodes = regions.GetEntryNodes(start);
        Queue<RegionNode> openSet = new Queue<RegionNode>(startNodes);
        HashSet<RegionNode> beenChecked = new HashSet<RegionNode>(startNodes);

        while (openSet.Count > 0)
        {
            RegionNode current = openSet.Dequeue();

            if (endNodes.Contains(current) == true)
            {
                return true;
            }

            foreach (RegionNode neighbour in current.Neighbours)
            {
                if (beenChecked.Add(neighbour) == true)
                {
                    openSet.Enqueue(neighbour);
                }
            }
        }

        return false;
    }
    bool IsDestination(Path_TileGraph graph, int current, int end, bool acceptNeighbours)
    {
        if (acceptNeighbours == false)
        {
            return current == end;
        }

        int distX = Mathf.Abs(current / graph.Size - end / graph.Size);
        int distY = Mathf.Abs(current % graph.Size - end % graph.Size);

        return Mathf.Max(distX, distY) == 1;
    }
    void RetraceTilePath(Path_TileGraph graph, int start, int end, int[] cameFrom)
    {
        destination = graph.GetTile(end);

        List<Tile> tiles = new List<Tile>();
        int current = end;

        while (current != start)
        {
            tiles.Add(graph.GetTile(current));
            current = cameFrom[current];
        }

        tiles.Reverse();
        path = new Queue<Tile>(tiles);
    }

    float DistanceBetween(Path_TileGraph graph, int start, int goal)
    {
        int distX = Mathf.Abs(start / graph.Size - goal / graph.Size);
        int distY = Mathf.Abs(start % graph.Size - goal % graph.Size);

        float val = 0;

        if(distX > distY)
        {
            val += 14 * distY + 10 * (distX -  distY);
        }
        else
        {
            val += 14 * distX + 10 * (distY - distX);
        }

        return val * graph.GetCost(goal);
    }
    public Tile DequeueNextTile()
    {
        if(path.Count == 0)
        {
            return null;
        }

        return path.Dequeue();
    }
    public int Length()
    {
        return path.Count;
    }
}
