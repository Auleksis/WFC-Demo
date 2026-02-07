using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WFCCell
{
    private HashSet<Slice> possibleSlices;
    private Dictionary<Slice, int> frequencies;
    private int weightSum;
    private float weightLogWeights;
    private float entropy;
    private Slice collapsed = null;
    public readonly int x, y;

    public WFCCell(int x, int y, HashSet<Slice> possibleSlices, Dictionary<Slice, int> frequencies)
    {
        this.x = x;
        this.y = y;
        this.possibleSlices = possibleSlices;
        if (possibleSlices.Any(s => s == null))
        {
            Debug.LogError("EMPTY ON START!");
        }
        this.frequencies = frequencies;

        foreach (Slice slice in possibleSlices)
        {
            if (frequencies[slice] == 0)
            {
                Debug.LogError($"slice {slice.Id} frequency = 0");
            }
            weightSum += frequencies[slice];
            weightLogWeights += frequencies[slice] * (float)Math.Log(frequencies[slice]);
        }

        entropy = (float)Math.Log(weightSum) - weightLogWeights / weightSum;

        Debug.Log($"{x} {y} start entropy = {entropy}, weightSum = {weightSum}, weightLogWeights = {weightLogWeights}");
    }

    public WFCCell(int x, int y, Slice collapsed)
    {
        this.x = x;
        this.y = y;
        this.collapsed = collapsed;
        possibleSlices = new HashSet<Slice> { collapsed };
    }

    public bool RemoveOptions(Predicate<Slice> match)
    {
        var removed = possibleSlices.Where(slice => match(slice)).ToList();
        if (removed.Count() == 0)
        {
            return false;
        }

        Debug.Log($"Need to remove {removed.Count()}");

        possibleSlices.RemoveWhere(match);

        foreach (Slice slice in removed)
        {
            Debug.Log($"Remove slice frequency {slice} {frequencies[slice]}");
            weightSum -= frequencies[slice];
            weightLogWeights -= frequencies[slice] * (float)Math.Log(frequencies[slice]);
        }

        Debug.Log($"After removal for {x} {y} weightSum = {weightSum}");

        entropy = (float)Math.Log(weightSum) - weightLogWeights / weightSum;

        return true;
    }

    public void Collapse()
    {
        Debug.Log($"Collapse of cell {x} {y}, count {possibleSlices.Count}");
        if (possibleSlices.Count == 0)
        {
            Debug.LogError($"Empty set of possible slices for cell {x} {y}");
            return;
        }

        if (collapsed != null)
        {
            return;
        }

        Debug.Log($"WEIGHT SUM = {weightSum}");

        Unity.Mathematics.Random random = new Unity.Mathematics.Random((uint)DateTime.Now.Ticks);
        int rnd = random.NextInt(1, weightSum);

        int currentWeight = 0;

        foreach (Slice slice in possibleSlices)
        {
            if (slice == null)
            {
                Debug.Log($"EMPTY {possibleSlices.Count}");
            }
            if (rnd < currentWeight + frequencies[slice])
            {
                collapsed = slice;
                break;
            }

            currentWeight += frequencies[slice];
        }

        possibleSlices = new HashSet<Slice> { collapsed };
    }

    public Slice Collapsed
    {
        get => collapsed;
    }

    public float Entropy
    {
        get => entropy;
    }

    public HashSet<Slice> PossibleSlices
    {
        get => possibleSlices;
    }
}
