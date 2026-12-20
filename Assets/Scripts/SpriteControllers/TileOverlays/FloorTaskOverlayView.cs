using UnityEngine;

// Shows a placeholder floor on tiles with a pending floor build task
public class FloorTaskOverlayView
{
    private TileOverlayLayer _Layer;
    private Sprite _PreviewSprite;

    public void Init(TileOverlayRenderer overlays, Sprite previewSprite)
    {
        _Layer = overlays.GetLayer("TaskPreview");
        _PreviewSprite = previewSprite;

        if (_Layer == null)
        {
            return;
        }

        if (_PreviewSprite == null)
        {
            Debug.LogWarning("No floor task preview sprite, so a plain tile will be shown instead");
        }

        RequirementTask.FloorPreviewChanged += OnFloorPreviewChanged;
    }

    private void OnFloorPreviewChanged(Tile tile, bool isShown)
    {
        if (isShown == false)
        {
            _Layer.Clear(tile.x, tile.y);
            return;
        }

        _Layer.SetSprite(tile.x, tile.y, _PreviewSprite, Color.white);
    }
}
