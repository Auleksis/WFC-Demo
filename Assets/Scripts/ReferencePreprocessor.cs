using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ReferencePreprocessor
{
    private Vector2Int tileSize;
    private Tilemap reference;
    private Dictionary<TileBase, int> tileBaseToIndexMap;
    private Dictionary<int, TileBase> indexToTileBaseMap;

    // private List<>

    private Dictionary<int, TileBase> tileIndexMap;
}
