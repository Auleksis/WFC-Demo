using System.Collections.Generic;
using UnityEngine;

public class RulesGenerator
{
    private Dictionary<Slice, AdjacencyRule> rules = new Dictionary<Slice, AdjacencyRule>();

    public void GenerateRules(HashSet<Slice> uniqueSlices)
    {
        foreach (var slice1 in uniqueSlices)
        {
            if (!rules.TryGetValue(slice1, out _))
            {
                rules[slice1] = new AdjacencyRule(slice1);
            }
            foreach (var slice2 in uniqueSlices)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (Compatible(slice1, slice2, (AdjacencyRule.Direction)i))
                    {
                        rules[slice1].AddRule((AdjacencyRule.Direction)i, slice2);
                    }
                }
            }
        }

        // foreach(var slice in uniqueSlices)
        // {
        //     var rules = this.rules[slice];
        //     for(int i = 0; i < 4; i++)
        //     {
        //         var directionalRules = rules.DirectionalRules[(AdjacencyRule.Direction)i];
        //         foreach(var slice2 in directionalRules)
        //         {
        //             Debug.Log($"{slice.Id} {slice2.Id} {i}");
        //         }
        //     }
        // }
    }

    private bool CompatibleUp(Slice slice1, Slice slice2)
    {
        int sliceSizeY = slice2.TileIndices.GetLength(0);
        int sliceSizeX = slice1.TileIndices.GetLength(1);
        for (int i = 0; i < sliceSizeY - 1; i++)
        {
            for (int j = 0; j < sliceSizeX; j++)
            {
                if (slice1.TileIndices[i, j] != slice2.TileIndices[1 + i, j])
                {
                    return false;
                }
            }
        }

        return true;
    }
    
    private bool CompatibleLeft(Slice slice1, Slice slice2)
    {
        int sliceSizeY = slice2.TileIndices.GetLength(0);
        int sliceSizeX = slice1.TileIndices.GetLength(1);
        for (int i = 0; i < sliceSizeY; i++)
        {
            for (int j = 0; j < sliceSizeX - 1; j++)
            {
                if (slice1.TileIndices[i, j] != slice2.TileIndices[i, 1 + j])
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool Compatible(Slice slice1, Slice slice2, AdjacencyRule.Direction direction)
    {
        if (slice1.TileIndices.GetLength(0) != slice2.TileIndices.GetLength(0) ||
            slice1.TileIndices.GetLength(1) != slice2.TileIndices.GetLength(1))
        {
            return false;
        }

        switch (direction)
        {
            case AdjacencyRule.Direction.UP:
                return CompatibleUp(slice1, slice2);
            case AdjacencyRule.Direction.DOWN:
                return CompatibleUp(slice2, slice1);
            case AdjacencyRule.Direction.LEFT:
                return CompatibleLeft(slice1, slice2);
            case AdjacencyRule.Direction.RIGHT:
                return CompatibleLeft(slice2, slice1);
            default:
                return false;
        }
    }
    
    public Dictionary<Slice, AdjacencyRule> Rules
    {
        get => rules;
    }
}
