using System.Collections.Generic;
using UnityEngine;

public class WFCCellComparer : IComparer<WFCCell>
{
    public int Compare(WFCCell x, WFCCell y)
    {
        if(ReferenceEquals(x, y))
        {
            return 0;
        }
        if (x.Entropy < y.Entropy)
            return -1;
        if (x.Entropy > y.Entropy)
            return 1;
        return x.x == y.x ? x.y - y.y : x.x - y.x;
    }
}
