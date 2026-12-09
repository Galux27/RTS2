using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;


//fix neighbouring connections not being made


public class DrunkWandererController : MonoBehaviour
{
    
    static DrunkWandererController instance;
    public static DrunkWandererController Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<DrunkWandererController>(true);
            }
            return instance;
        }
    }

    Dictionary<Vector2Int, DrunkWandererResult> RiverData = new Dictionary<Vector2Int, DrunkWandererResult>();

    public Vector2Int ConvertWorldCoordsToDrunkCoords(Vector2Int position)
    {
        Vector2Int retVal = new Vector2Int(RoundToMultiple(position.x, DrunkWanderer.Width()), RoundToMultiple(position.y, DrunkWanderer.Height()));
        if (retVal.x > position.x)
        {
            retVal.x -= DrunkWanderer.Width();
        }

        if (retVal.y > position.y)
        {
            retVal.y-=DrunkWanderer.Height();
        }

        return retVal;
    }
    int RoundToMultiple(int value, int roundTo)
    {
        return (value / roundTo) * roundTo;
    }

    public DrunkWandererResult GetRiverData(WorldChunkBatch batch)
    {
        //convert the world coords to overworld coords
        Vector2Int overworldCoords = batch.OverworldCoords;
        Vector2Int batchChunkIsIn = ConvertWorldCoordsToDrunkCoords(batch.coords);
        //work out the overworld coords of the start point of the drunk wander dataset
        Vector2Int overworldCoordsOfBatchStart = new Vector2Int(batchChunkIsIn.x / WorldChunkManager.ChunkBatchSize, batchChunkIsIn.y / WorldChunkManager.ChunkBatchSize);
        Debug.Log("River Gen: looking for river at " + overworldCoords + " from " + batch.coords + " is in " + batchChunkIsIn + " overworld coords of corner " + overworldCoordsOfBatchStart);
        //Create data for the rivers of the overworld tiles that it covers
        //call the drunk wander generate method
        if (!RiverData.ContainsKey(overworldCoordsOfBatchStart))
        {
            GenerateRiverData(overworldCoordsOfBatchStart, batchChunkIsIn);
        }

        return RiverData[overworldCoordsOfBatchStart];
        //write something to convert batch,chunk,tile into coords that can sample the drunk wander
        //should just be drunk wander start - batch + ((chunk-1)*chunksize) + tile

    }

  

    void GenerateRiverData(Vector2Int overworldStartCorner,Vector2Int cornerAsBatchCoords)
    {
        int width = DrunkWanderer.Width()/WorldChunkManager.ChunkBatchSize;
        int height = DrunkWanderer.Height()/WorldChunkManager.ChunkBatchSize;
        Vector2Int pos = new Vector2Int();
        Vector2Int halfChunk = new Vector2Int(WorldChunkManager.ChunkBatchSize / 2, WorldChunkManager.ChunkBatchSize / 2);
        List<List<Vector2Int>> Positions = new List<List<Vector2Int>>();
        Vector2Int p1 = new Vector2Int();
        Vector2Int p2 = new Vector2Int();
        OverworldTile tile = null;
        for (int x = overworldStartCorner.x; x < overworldStartCorner.x + width; x++) 
        {
            for (int y = overworldStartCorner.y; y < overworldStartCorner.y + height; y++)
            {
                pos.x = x;
                pos.y = y;
                tile = OverworldGenerator.Instance.GetOverworldTile(pos);
                if (!tile.Features.Contains(OverworldFeature.River))
                {
                    continue;
                }
                else
                {
                    p2 = (pos * WorldChunkManager.ChunkBatchSize) + halfChunk + new Vector2Int(Random.Range(-10, 10), Random.Range(-10, 10))-cornerAsBatchCoords;
                    for (int q = 0; q < tile.RiverData.RiverInputs.Count; q++)
                    {
                        List<Vector2Int> curPositions = new List<Vector2Int>();
                        p1 = tile.RiverData.RiverInputs[q];
                        p1 *= WorldChunkManager.ChunkBatchSize;
                        p1 += halfChunk;
                        p1 -= cornerAsBatchCoords;
                        curPositions.Add(ClampToArea( p1));
                        curPositions.Add(ClampToArea(p2));
                        Positions.Add(curPositions);

                    }

                    for (int q = 0; q < tile.RiverData.RiverOutputs.Count; q++)
                    {
                        List<Vector2Int> curPositions = new List<Vector2Int>();
                        p1 = tile.RiverData.RiverOutputs[q];
                        p1 *= WorldChunkManager.ChunkBatchSize;
                        p1 += halfChunk;
                        p1 -= cornerAsBatchCoords;

                        curPositions.Add(ClampToArea(p2));
                        curPositions.Add(ClampToArea(p1));
                        Positions.Add(curPositions);

                    }
                }
               
            }
        }
        Vector2Int pos2 = new Vector2Int();

       
        int resultWidth = DrunkWanderer.Width();
        int resultHeight = DrunkWanderer.Height();
        DrunkWandererResult result = new DrunkWandererResult(resultWidth, resultHeight, Positions, cornerAsBatchCoords);

        DrunkWandererResult neighbour = GetNeighbourIfExists(Vector2Int.up, overworldStartCorner);      
        result.DrawPoints();
        RiverData.Add(overworldStartCorner, result);
    }

    Vector2Int ClampToArea(Vector2Int val)
    {
        val.x = Mathf.Clamp(val.x, 0, DrunkWanderer.Width()-1);
        val.y = Mathf.Clamp(val.y, 0, DrunkWanderer.Height()-1);
        return val;
    }

    DrunkWandererResult GetNeighbourIfExists(Vector2Int direction,Vector2Int coords)
    {
        Vector2Int pos = coords + new Vector2Int(direction.x * DrunkWanderer.Width(), direction.y * DrunkWanderer.Height());
        if (RiverData.ContainsKey(pos))
        {
            return RiverData[pos];
        }
        return null;
    }

    
}
