using UnityEngine;

// Tints floors that are marked to be removed
public class FloorDestroyOverlayView
{
    private static readonly Color _MarkColour = new Color(1f, 0f, 0f, 0.4f);

    private TileOverlayLayer _Layer;

    public void Init(TileOverlayRenderer overlays)
    {
        _Layer = overlays.GetLayer("Designations");

        if (_Layer == null)
        {
            return;
        }

        DestroyTask.FloorDestroyMarked += OnFloorDestroyMarked;
    }

    private void OnFloorDestroyMarked(Tile tile, bool isMarked)
    {
        if (isMarked == false)
        {
            _Layer.Clear(tile.x, tile.y);
            return;
        }

        _Layer.SetColour(tile.x, tile.y, _MarkColour);
    }
}
