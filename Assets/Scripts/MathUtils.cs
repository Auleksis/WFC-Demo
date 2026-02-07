using UnityEngine;

public static class MathUtils
{
    public static int[,] ReflectX(int [,] tileIndices)
    {
        int height = tileIndices.GetLength(0);
        int width = tileIndices.GetLength(1);
        int[,] result = new int[height, width];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                result[height - 1 - i, j] = tileIndices[i, j];
            }
        }

        return result;
    }
    
    public static int[,] ReflectY(int [,] tileIndices)
    {
        int height = tileIndices.GetLength(0);
        int width = tileIndices.GetLength(1);
        int[,] result = new int[height, width];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                result[i, width - 1 - j] = tileIndices[i, j];
            }
        }

        return result;
    }

    public static int[,] Transpose(int[,] tileIndices)
    {
        int old_height = tileIndices.GetLength(0);
        int old_width = tileIndices.GetLength(1);
        int[,] result = new int[old_width, old_height];

        for (int i = 0; i < old_height; i++)
        {
            for (int j = 0; j < old_width; j++)
            {
                result[j, i] = tileIndices[i, j];
            }
        }

        return result;
    }
}
