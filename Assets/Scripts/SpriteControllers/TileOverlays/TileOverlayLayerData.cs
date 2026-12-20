using System;

[Serializable]
public class TileOverlayLayerData
{
    public string Id;
    public string SortingLayer;
    public int Order;

    // Debug layers are only drawn in the editor and development builds
    public bool IsDebug;
}
