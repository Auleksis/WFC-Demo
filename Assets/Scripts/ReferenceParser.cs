using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ReferenceParser
{
    private Dictionary<TileBase, int> tileBaseToIndexMap;
    private Dictionary<int, TileBase> indexToTileBaseMap;

    public BoundsInt GetRealBounds(Tilemap tilemap)
    {
        Vector3Int min = new Vector3Int(int.MaxValue, int.MaxValue, 0);
        Vector3Int max = new Vector3Int(int.MinValue, int.MinValue, 0);

        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(pos))
            {
                min = Vector3Int.Min(min, pos);
                max = Vector3Int.Max(max, pos);
            }
        }

        if (min.x > max.x) 
            return new BoundsInt();

        return new BoundsInt(min, max - min + Vector3Int.one);
    }

    public int[,] Parse(Tilemap reference)
    {
        tileBaseToIndexMap = new Dictionary<TileBase, int>();
        indexToTileBaseMap = new Dictionary<int, TileBase>();

        int index = 1;
        var bounds = GetRealBounds(reference);
        int[,] referenceMatrix = new int[bounds.size.y, bounds.size.x];
        foreach (var pos in bounds.allPositionsWithin)
        {
            TileBase tile = reference.GetTile(pos);
            if (tile != null)
            {
                if (!tileBaseToIndexMap.TryGetValue(tile, out _))
                {
                    tileBaseToIndexMap[tile] = index;
                    indexToTileBaseMap[index] = tile;
                    index++;
                }

                referenceMatrix[pos.y - bounds.min.y, pos.x - bounds.min.x] = tileBaseToIndexMap[tile];
            }
        }

        return referenceMatrix;
    }

    public Dictionary<TileBase, int> TileBaseToIndexMap
    {
        get => tileBaseToIndexMap;
    }
    
    public Dictionary<int, TileBase> IndexToTileBaseMap
    {
        get => indexToTileBaseMap;
    }
}
