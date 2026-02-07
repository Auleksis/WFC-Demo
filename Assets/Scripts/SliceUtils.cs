using System.Collections.Generic;
using UnityEngine;

public static class SliceUtils
{
    public static Slice[] Variate(Slice[] slices)
    {
        Slice[] allVariants = new Slice[slices.Length * 6];
        for (int i = 0; i < slices.Length; i++)
        {
            for (int r = 0; r < 4; r++)
            {
                allVariants[i * 6 + r] = slices[i].RotateCounterClockwise((Slice.RotationAngle)r);
            }
            allVariants[i * 6 + 4] = slices[i].Reflect(Slice.Reflection.AXIS_X);
            allVariants[i * 6 + 5] = slices[i].Reflect(Slice.Reflection.AXIS_Y);
        }

        return allVariants;
    }

    public static (HashSet<Slice>, Dictionary<Slice, int>) GetStats(Slice[] slices)
    {
        HashSet<Slice> uniqueSlices = new HashSet<Slice>(new SliceComparer());
        Dictionary<Slice, int> frequencies = new Dictionary<Slice, int>();

        int counter = 0;

        foreach (Slice slice in slices)
        {
            if (uniqueSlices.Contains(slice))
            {
                frequencies[slice]++;
            }
            else
            {
                slice.Id = counter++;
                uniqueSlices.Add(slice);
                frequencies[slice] = 1;
            }
        }

        // Debug.Log($"LAST ID = {counter - 1}");
        // foreach(Slice slice in uniqueSlices)
        // {
        //     Debug.Log($"Frequency of sliceId = {frequencies[slice]}");
        // }

        return (uniqueSlices, frequencies);
    }
}
