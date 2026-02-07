using System.Collections.Generic;
using UnityEngine;

public class SliceComparer : IEqualityComparer<Slice>
{
    public bool Equals(Slice x, Slice y)
    {
        return x.Equals(y);
    }

    public int GetHashCode(Slice obj)
    {
        return obj.GetHashCode();
    }
}
