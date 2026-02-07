using System;
using UnityEngine;

public class ReferenceWrapper
{
    private static int mod(int a, int b) {
        return ((a % b) + b) % b;
    }

    public int[,] Wrap(int[,] referenceMatrix, Vector2Int sliceSize)
    {
        int referenceMatrixSizeY = referenceMatrix.GetLength(0);
        int referenceMatrixSizeX = referenceMatrix.GetLength(1);

        if (referenceMatrixSizeX < sliceSize.x || referenceMatrixSizeY < sliceSize.y)
        {
            throw new ArgumentException("Slice size has to be less or equal to the reference size");
        }

        int wrappedSizeY = referenceMatrixSizeY + 2 * (sliceSize.y - 1);
        int wrappedSizeX = referenceMatrixSizeX + 2 * (sliceSize.x - 1);

        int[,] wrappedReference = new int[wrappedSizeY, wrappedSizeX];

        int referencePosY, referencePosX;

        for (int y = 0; y < wrappedSizeY; y++)
        {
            referencePosY = mod(y - sliceSize.y + 1, referenceMatrixSizeY);
            for (int x = 0; x < wrappedSizeX; x++)
            {
                referencePosX = mod(x - sliceSize.x + 1, referenceMatrixSizeX);
                wrappedReference[y, x] = referenceMatrix[referencePosY, referencePosX];
            }
        }

        return wrappedReference;
    }
}
