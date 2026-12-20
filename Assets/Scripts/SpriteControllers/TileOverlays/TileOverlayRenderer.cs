using System.Collections.Generic;
using UnityEngine;

// Draws per-tile overlays (selection, zones, debug views) as one Tilemap per layer
public class TileOverlayRenderer
{
    private readonly Dictionary<string, TileOverlayLayer> _Layers = new Dictionary<string, TileOverlayLayer>();
    private readonly TileOverlayTileCache _TileCache = new TileOverlayTileCache();

    private GameObject _Root;

    public void Init(List<TileOverlayLayerData> layerData)
    {
        _Root = new GameObject("TileOverlays");
        _Root.AddComponent<Grid>();

        if (layerData == null || layerData.Count == 0)
        {
            Debug.LogError("No tile overlay layers were loaded, so no overlays will be drawn");
            return;
        }

        foreach (TileOverlayLayerData data in layerData)
        {
            if (string.IsNullOrEmpty(data.Id) == true)
            {
                Debug.LogWarning("Skipped a tile overlay layer with no Id");
                continue;
            }

            if (_Layers.ContainsKey(data.Id) == true)
            {
                Debug.LogWarning("Skipped duplicate tile overlay layer: " + data.Id);
                continue;
            }

            bool isEnabled = data.IsDebug == false || Debug.isDebugBuild == true;

            _Layers.Add(data.Id, new TileOverlayLayer(data, _Root.transform, _TileCache, isEnabled));
        }
    }

    public TileOverlayLayer GetLayer(string id)
    {
        if (_Layers.TryGetValue(id, out TileOverlayLayer layer) == true)
        {
            return layer;
        }

        Debug.LogError("Tile overlay layer isn't defined in the layer data: " + id);

        return null;
    }
}
