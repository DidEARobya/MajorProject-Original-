using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface INodeData
{
    public Accessibility IsAccessible();
    public int GetCost(bool isPlayer);
    public Tile GetTile();
}