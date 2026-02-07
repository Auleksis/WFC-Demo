using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WFCCore
{
    int sizeX, sizeY;
    private Dictionary<Slice, AdjacencyRule> sliceRules;
    private HashSet<Slice> uniqueSlices;
    private Dictionary<Slice, int> frequencies;
    public readonly WFCCell[,] chunk;
    private SortedSet<WFCCell> undefinedCells;

    public WFCCore(
        int chunkSizeX,
        int chunkSizeY,
        HashSet<Slice> uniqueSlices,
        Dictionary<Slice, AdjacencyRule> sliceRules,
        Dictionary<Slice, int> frequencies
    )
    {
        chunk = new WFCCell[chunkSizeY, chunkSizeX];
        undefinedCells = new SortedSet<WFCCell>(new WFCCellComparer());
        sizeX = chunkSizeX;
        sizeY = chunkSizeY;

        this.sliceRules = sliceRules;
        this.frequencies = frequencies;
        this.uniqueSlices = uniqueSlices;
    }

    public void SetSlice(int x, int y, Slice slice)
    {
        if (x < 0 || x >= sizeX || y < 0 || y >= sizeY)
        {
            throw new ArgumentOutOfRangeException("Coordinates were out of range");
        }
        chunk[y, x] = new WFCCell(x, y, slice);
        SpecifyNeighbours(x, y, new HashSet<WFCCell> { chunk[y, x] });
        undefinedCells.Remove(chunk[y, x]);
    }

    public void Prepare()
    {
        for (int i = 0; i < sizeY; i++)
        {
            for (int j = 0; j < sizeX; j++)
            {
                chunk[i, j] = new WFCCell(j, i, new HashSet<Slice>(uniqueSlices), frequencies);
                undefinedCells.Add(chunk[i, j]);
            }
        }
    }

    private void SpecifyNeighbours(int x, int y, HashSet<WFCCell> visited)
    {
        SpecifyCell(x - 1, y, AdjacencyRule.Direction.LEFT, chunk[y, x].PossibleSlices, visited);
        SpecifyCell(x + 1, y, AdjacencyRule.Direction.RIGHT, chunk[y, x].PossibleSlices, visited);
        SpecifyCell(x, y - 1, AdjacencyRule.Direction.DOWN, chunk[y, x].PossibleSlices, visited);
        SpecifyCell(x, y + 1, AdjacencyRule.Direction.UP, chunk[y, x].PossibleSlices, visited);
    }

    private void SpecifyCell(int x, int y, AdjacencyRule.Direction fromTo, HashSet<Slice> fromPossibleSlices, HashSet<WFCCell> visited)
    {
        if (x < 0 || x >= sizeX || y < 0 || y >= sizeY || chunk[y, x].Collapsed != null || visited.Contains(chunk[y, x]))
        {
            return;
        }

        visited.Add(chunk[y, x]);

        Debug.Log($"Cell {x} {y} start options count = {chunk[y, x].PossibleSlices.Count}. From possible options count = {fromPossibleSlices.Count}");

        bool removed = chunk[y, x].RemoveOptions(s => fromPossibleSlices.All(slice => !sliceRules[slice].DirectionalRules[fromTo].Contains(s)));

        Debug.Log($"Cell {x} {y} remaining options count = {chunk[y, x].PossibleSlices.Count}. From possible options count = {fromPossibleSlices.Count}");

        if (removed)
        {
            SpecifyNeighbours(x, y, visited);
        }
    }

    private WFCCell NextCellToCollapse()
    {
        float minEntropy = float.PositiveInfinity;
        WFCCell nextCell = null;
        for (int i = 0; i < sizeY; i++)
        {
            for (int j = 0; j < sizeX; j++)
            {
                Debug.Log($"Cell {j} {i}: collapsed {chunk[i, j].Collapsed}, entropy: {chunk[i, j].Entropy}");
                if (chunk[i, j].Collapsed == null && chunk[i, j].Entropy < minEntropy)
                {
                    nextCell = chunk[i, j];
                }
            }
        }

        Debug.Log($"Next cell is {nextCell} with entropy {minEntropy}");

        return nextCell;
    }

    public void GenerateChunk()
    {
        int tryCount = 0;
        WFCCell undefined;
        while ((undefined = NextCellToCollapse()) != null)
        {
            try
            {
                undefined.Collapse();
                SpecifyNeighbours(undefined.x, undefined.y, new HashSet<WFCCell> { undefined });
            } catch(Exception e)
            {
                Debug.LogError(e);
                tryCount++;
                Debug.Log($"Error for cell {undefined.x} {undefined.y}. Retry to generate for {tryCount} time");

                if (tryCount > 10)
                {
                    return;
                }

                Prepare();
            }
        }
    }
}
