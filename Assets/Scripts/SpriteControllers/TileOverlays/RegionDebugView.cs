using System.Collections.Generic;
using UnityEngine;

// Highlights the hovered tile's region in yellow and its neighbours in red
public class RegionDebugView
{
    private static readonly Color _RegionColour = new Color(1f, 0.92f, 0.016f, 0.1f);
    private static readonly Color _NeighbourColour = new Color(1f, 0f, 0f, 0.1f);

    private readonly List<Vector2Int> _Cells = new List<Vector2Int>();

    private TileOverlayLayer _Layer;
    private Region _ShownRegion;
    private bool _IsEnabled = false;
    private bool _IsDirty = false;

    public void Init(TileOverlayRenderer overlays)
    {
        _Layer = overlays.GetLayer("Regions");

        if (_Layer == null)
        {
            return;
        }

        Region.RegionDeleted += OnRegionDeleted;
    }

    public void SetEnabled(bool isEnabled)
    {
        _IsEnabled = isEnabled;

        if (_IsEnabled == true || _Layer == null)
        {
            return;
        }

        _Layer.ClearAll();
        _ShownRegion = null;
    }

    public void Update(Tile hoveredTile)
    {
        if (_IsEnabled == false || _Layer == null || hoveredTile == null)
        {
            return;
        }

        if (hoveredTile.region == _ShownRegion && _IsDirty == false)
        {
            return;
        }

        Show(hoveredTile.region);
    }

    private void Show(Region region)
    {
        _Layer.ClearAll();
        _ShownRegion = region;
        _IsDirty = false;

        if (region == null)
        {
            return;
        }

        foreach (Region neighbour in region.GetNeighbours())
        {
            DrawRegion(neighbour, _NeighbourColour);
        }

        // Drawn last so it wins over any overlap with a neighbour
        DrawRegion(region, _RegionColour);
    }

    private void DrawRegion(Region region, Color colour)
    {
        _Cells.Clear();

        foreach (Tile tile in region.tiles)
        {
            _Cells.Add(new Vector2Int(tile.x, tile.y));
        }

        _Layer.SetCells(_Cells, colour);
    }

    private void OnRegionDeleted(Region region)
    {
        // Any rebuild can change the shown region or its neighbours
        _IsDirty = true;
    }
}
