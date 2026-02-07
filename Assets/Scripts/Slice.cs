using System;
using Unity.Mathematics;
using UnityEngine;

public class Slice
{
    public enum RotationAngle : int
    {
        Degrees_360 = 0,
        Degrees_90 = 1,
        Degrees_180 = 2,
        Degrees_270 = 3,
    }

    public enum Reflection
    {
        AXIS_X = 0,
        AXIS_Y = 1,
    }

    private int[,] tileIndices;

    private int id = -1;

    public Slice(int sizeX, int sizeY)
    {
        tileIndices = new int[sizeY, sizeX];
    }

    public void SetTileIndex(int x, int y, int index)
    {
        tileIndices[y, x] = index;
    }

    public int GetTileIndex()
    {
        return tileIndices[0, 0];
    }

    public int Id
    {
        get => id;
        set => id = value;
    }

    public int[,] TileIndices
    {
        get => tileIndices;
    }

    public Slice RotateCounterClockwise(RotationAngle rotationAngle)
    {
        int[,] result = tileIndices;
        for (int i = 0; i < (int)rotationAngle; i++)
        {
            result = MathUtils.ReflectX(MathUtils.Transpose(result));
        }

        Slice rotatedSlice = new Slice(result.GetLength(1), result.GetLength(0));
        rotatedSlice.tileIndices = result;
        return rotatedSlice;
    }

    public Slice Reflect(Reflection reflection)
    {
        int[,] result = reflection == Reflection.AXIS_X ?
            MathUtils.ReflectX(tileIndices) :
            MathUtils.ReflectY(tileIndices);

        Slice reflectedSlice = new Slice(result.GetLength(1), result.GetLength(0));
        reflectedSlice.tileIndices = result;
        return reflectedSlice;
    }

    public override bool Equals(object obj)
    {
        if (obj == null)
        {
            return false;
        }
        else if (ReferenceEquals(obj, this))
        {
            return true;
        }
        if (obj.GetType() != GetType())
        {
            return false;
        }

        Slice anotherSlice = obj as Slice;
        if (tileIndices.GetLength(0) != anotherSlice.tileIndices.GetLength(0) ||
            tileIndices.GetLength(1) != anotherSlice.tileIndices.GetLength(1))
        {
            return false;
        }

        for (int i = 0; i < tileIndices.GetLength(0); i++)
        {
            for (int j = 0; j < tileIndices.GetLength(1); j++)
            {
                if (tileIndices[i, j] != anotherSlice.tileIndices[i, j])
                {
                    return false;
                }
            }
        }
        return true;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            foreach (var v in tileIndices)
            {
                hash = hash * 31 + v;
            }
            return hash;
        }
    }

    public static bool operator ==(Slice x, Slice y)
    {
        return Equals(x, y);
    }

    public static bool operator !=(Slice x, Slice y)
    {
        return !Equals(x, y);
    }
}
