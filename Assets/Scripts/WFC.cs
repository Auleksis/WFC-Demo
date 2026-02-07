using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WFC : MonoBehaviour
{
    [SerializeField][Range(2, 4)] int sliceSizeX = 3;
    [SerializeField][Range(2, 4)] int sliceSizeY = 3;
    [SerializeField] int chunkSizeX = 15;
    [SerializeField] int chunkSizeY = 15;
    [SerializeField] Tilemap reference;
    [SerializeField] Tilemap output;
    private ReferenceParser referenceParser = new ReferenceParser();
    private ReferenceWrapper referenceWrapper = new ReferenceWrapper();
    private ReferenceSlicer referenceSlicer = new ReferenceSlicer();
    private RulesGenerator rulesGenerator = new RulesGenerator();
    private WFCCore wfcCore;

    void Start()
    {
        if (!reference || !output)
        {
            throw new ArgumentNullException("Both referene tilemap and output tilemap have to be defined");
        }

        Vector2Int sliceSize = new Vector2Int(sliceSizeX, sliceSizeY);

        var referenceMatrix = referenceParser.Parse(reference);
        var wrappedReferenceMatrix = referenceWrapper.Wrap(referenceMatrix, sliceSize);
        var slices = SliceUtils.Variate(referenceSlicer.Slice(wrappedReferenceMatrix, sliceSizeX, sliceSizeY));
        var (uniqueSlices, frequencies) = SliceUtils.GetStats(slices);
        rulesGenerator.GenerateRules(uniqueSlices);

        wfcCore = new WFCCore(chunkSizeX, chunkSizeY, uniqueSlices, rulesGenerator.Rules, frequencies);
        wfcCore.Prepare();
        wfcCore.GenerateChunk();

        int shift = 0;

        for (int i = 0; i < slices.GetLength(0); i++, shift++)
        {
            for (int y = 0; y < sliceSizeY; y++)
            {
                for (int x = 0; x < sliceSizeX; x++)
                {
                    output.SetTile(
                        new Vector3Int(sliceSizeX * i + shift + x, y, 0),
                        referenceParser.IndexToTileBaseMap[slices[i].TileIndices[y, x]]
                    );
                }
            }
        }

        int counter = 0;

        foreach(Slice slice in uniqueSlices)
        {
            Slice upNeighbour = rulesGenerator.Rules[slice].DirectionalRules[AdjacencyRule.Direction.UP].First();
            Slice rightNeighbour = rulesGenerator.Rules[slice].DirectionalRules[AdjacencyRule.Direction.RIGHT].First();
            Slice downNeighbour = rulesGenerator.Rules[slice].DirectionalRules[AdjacencyRule.Direction.DOWN].First();
            Slice leftNeighbour = rulesGenerator.Rules[slice].DirectionalRules[AdjacencyRule.Direction.LEFT].First();

            for (int y = 0; y < sliceSizeY; y++)
            {
                for (int x = 0; x < sliceSizeX; x++)
                {
                    output.SetTile(new Vector3Int(x + counter * 3 * sliceSizeX + counter, y - 30, 0), referenceParser.IndexToTileBaseMap[slice.TileIndices[y, x]]);
                }
            }

            if (leftNeighbour != null)
            {
                for (int y = 0; y < sliceSizeY; y++)
                {
                    for (int x = 0; x < sliceSizeX; x++)
                    {
                        output.SetTile(new Vector3Int(x + counter * 3 * sliceSizeX + counter - sliceSizeX, y - 30, 0), referenceParser.IndexToTileBaseMap[leftNeighbour.TileIndices[y, x]]);
                    }
                }
            }

            if (rightNeighbour != null)
            {
                for (int y = 0; y < sliceSizeY; y++)
                {
                    for (int x = 0; x < sliceSizeX; x++)
                    {
                        output.SetTile(new Vector3Int(x + counter * 3 * sliceSizeX + counter + sliceSizeX, y - 30, 0), referenceParser.IndexToTileBaseMap[rightNeighbour.TileIndices[y, x]]);
                    }
                }
            }

            if (upNeighbour != null)
            {
                for (int y = 0; y < sliceSizeY; y++)
                {
                    for (int x = 0; x < sliceSizeX; x++)
                    {
                        output.SetTile(new Vector3Int(x + counter * 3 * sliceSizeX + counter, y - 30 + sliceSizeY, 0), referenceParser.IndexToTileBaseMap[upNeighbour.TileIndices[y, x]]);
                    }
                }
            }

            if (downNeighbour != null)
            {
                for (int y = 0; y < sliceSizeY; y++)
                {
                    for (int x = 0; x < sliceSizeX; x++)
                    {
                        output.SetTile(new Vector3Int(x + counter * 3 * sliceSizeX + counter, y - 30 - sliceSizeY, 0), referenceParser.IndexToTileBaseMap[downNeighbour.TileIndices[y, x]]);
                    }
                }
            }

            counter++;
        }

        for (int y = 0; y < wrappedReferenceMatrix.GetLength(0); y++)
        {
            for (int x = 0; x < wrappedReferenceMatrix.GetLength(1); x++)
            {
                output.SetTile(new Vector3Int(x, 15 + y, 0), referenceParser.IndexToTileBaseMap[wrappedReferenceMatrix[y, x]]);
            }
        }

        for (int y = 0; y < chunkSizeY; y++)
        {
            for(int x = 0; x < chunkSizeX; x++)
            {
                if (wfcCore.chunk[y, x].Collapsed == null)
                {
                    Debug.LogError($"Error! {x} {y} tile is not collapsed");
                }
                output.SetTile(new Vector3Int(x, y - 20, 0), referenceParser.IndexToTileBaseMap[wfcCore.chunk[y, x].Collapsed.GetTileIndex()]);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
