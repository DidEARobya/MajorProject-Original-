public class ZoneOverlayView
{
    private TileOverlayLayer _Layer;

    public void Init(TileOverlayRenderer overlays)
    {
        _Layer = overlays.GetLayer("Zones");

        if (_Layer == null)
        {
            return;
        }

        Zone.TileZoneChanged += OnTileZoneChanged;
    }

    private void OnTileZoneChanged(Tile tile)
    {
        if (tile.zone == null)
        {
            _Layer.Clear(tile.x, tile.y);
            return;
        }

        _Layer.SetColour(tile.x, tile.y, tile.zone.zoneColour);
    }
}
