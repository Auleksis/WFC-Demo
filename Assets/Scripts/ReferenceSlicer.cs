using UnityEngine;

public class ReferenceSlicer
{
    public Slice[] Slice(int[,] tileIndices, int sliceSizeX, int sliceSizeY)
    {
        int height = tileIndices.GetLength(0);
        int width = tileIndices.GetLength(1);

        Slice[] slices = new Slice[(width - sliceSizeX + 1) * (height - sliceSizeY + 1)];
        int counter = 0;

        for (int i = 0; i < height - sliceSizeY + 1; i++)
        {
            for (int j = 0; j < width - sliceSizeX + 1; j++, counter++)
            {
                slices[counter] = new Slice(sliceSizeX, sliceSizeY);
                for (int y = 0; y < sliceSizeY; y++)
                {
                    for (int x = 0; x < sliceSizeX; x++)
                    {
                        slices[counter].SetTileIndex(x, y, tileIndices[i + y, j + x]);
                    }
                }
            }
        }

        return slices;
    }
}
