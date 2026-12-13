using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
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

    Dictionary<Vector2Int, DrunkWandererResult> RiverData = new Dictionary<Vector2Int, DrunkWandererResult>(),CoastlineData=new Dictionary<Vector2Int, DrunkWandererResult>();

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

    public DrunkWandererResult GetCoastlineData(WorldChunkBatch batch)
    {
        Vector2Int overworldCoords = batch.OverworldCoords;
        Vector2Int batchChunkIsIn = ConvertWorldCoordsToDrunkCoords(batch.coords);
        //work out the overworld coords of the start point of the drunk wander dataset
        Vector2Int overworldCoordsOfBatchStart = new Vector2Int(batchChunkIsIn.x / WorldChunkManager.ChunkBatchSize, batchChunkIsIn.y / WorldChunkManager.ChunkBatchSize);
        Debug.Log("Coast Gen: looking for river at " + overworldCoords + " from " + batch.coords + " is in " + batchChunkIsIn + " overworld coords of corner " + overworldCoordsOfBatchStart);
        //Create data for the rivers of the overworld tiles that it covers
        //call the drunk wander generate method
        if (!CoastlineData.ContainsKey(overworldCoordsOfBatchStart))
        {
            GenerateCoastlineData(overworldCoordsOfBatchStart, batchChunkIsIn);
        }

        return CoastlineData[overworldCoordsOfBatchStart];
    }

    public DrunkWandererResult GetCoastlineData(Vector2Int OverworldCoords, Vector2Int batchCoords)
    {
        Vector2Int overworldCoords = OverworldCoords;
        Vector2Int batchChunkIsIn = ConvertWorldCoordsToDrunkCoords(batchCoords);
        //work out the overworld coords of the start point of the drunk wander dataset
        Vector2Int overworldCoordsOfBatchStart = new Vector2Int(batchChunkIsIn.x / WorldChunkManager.ChunkBatchSize, batchChunkIsIn.y / WorldChunkManager.ChunkBatchSize);
        //Create data for the rivers of the overworld tiles that it covers
        //call the drunk wander generate method
        if (!CoastlineData.ContainsKey(overworldCoordsOfBatchStart))
        {
            GenerateCoastlineData(overworldCoordsOfBatchStart, batchChunkIsIn);
        }

        return CoastlineData[overworldCoordsOfBatchStart];
    }

    public DrunkWandererResult GetRiverData(Vector2Int OverworldCoords,Vector2Int batchCoords)
    {
        Vector2Int overworldCoords = OverworldCoords;
        Vector2Int batchChunkIsIn = ConvertWorldCoordsToDrunkCoords(batchCoords);
        //work out the overworld coords of the start point of the drunk wander dataset
        Vector2Int overworldCoordsOfBatchStart = new Vector2Int(batchChunkIsIn.x / WorldChunkManager.ChunkBatchSize, batchChunkIsIn.y / WorldChunkManager.ChunkBatchSize);
        //Create data for the rivers of the overworld tiles that it covers
        //call the drunk wander generate method
        if (!RiverData.ContainsKey(overworldCoordsOfBatchStart))
        {
            GenerateRiverData(overworldCoordsOfBatchStart, batchChunkIsIn);
        }

        return RiverData[overworldCoordsOfBatchStart];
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

    void GenerateCoastlineData(Vector2Int overworldStartCorner, Vector2Int cornerAsBatchCoords)
    {
        int width = DrunkWanderer.Width() / WorldChunkManager.ChunkBatchSize;
        int height = DrunkWanderer.Height() / WorldChunkManager.ChunkBatchSize;
        Vector2Int pos = new Vector2Int();
        Vector2Int halfChunk = new Vector2Int(WorldChunkManager.ChunkBatchSize / 2, WorldChunkManager.ChunkBatchSize / 2);
        List<List<Vector2Int>> Positions = new List<List<Vector2Int>>();
        Vector2Int p1 = new Vector2Int();
        Vector2Int p2 = new Vector2Int();
        OverworldTile tile = null;
        List<OverworldTile> TileNeighbours = new List<OverworldTile>();
        int neighbours = 0;
        Vector2Int overworldCoords = new Vector2Int();
        for (int x = overworldStartCorner.x; x < overworldStartCorner.x + width; x++)
        {
            for (int y = overworldStartCorner.y; y < overworldStartCorner.y + height; y++)
            {
                p2.x = x;
                p2.y = y;
                overworldCoords = p2;
                pos.x = x - overworldStartCorner.x ;
                pos.y = y - overworldStartCorner.y;
                tile = OverworldGenerator.Instance.GetOverworldTile(p2);
                p1.x = tile.X;
                p1.y = tile.Y;
                if (!tile.Features.Contains(OverworldFeature.LargeWaterBody))
                {
                    Debug.Log("Coast Gen: skipping " + overworldCoords + " as its got no water body tile "+p1);
                }
                else
                {

                    TileNeighbours = OverworldGenerator.Instance.GetNeighbours(overworldCoords);
                    Debug.Log("Coast Gen: generating for " + overworldCoords + " tile coords " + p1+" neighbours found " +TileNeighbours.Count);

                    p2 = (p2 * WorldChunkManager.ChunkBatchSize) - cornerAsBatchCoords;

                    for (int q = 0; q < TileNeighbours.Count; q++)
                    {
                        if (TileNeighbours[q].Features.Contains(OverworldFeature.LargeWaterBody)==false)
                        {

                      

                            List<Vector2Int> curPositions = new List<Vector2Int>();
                            if (TileNeighbours[q].X < tile.X)
                            {
                                int x1 = 0;
                                for (int y1 = 0; y1 < WorldChunkManager.ChunkBatchSize; y1++)
                                {
                                    x1 += Random.Range(-1, 1);
                                    x1 = (int)Mathf.Clamp(x1, 0, 5);
                                    curPositions.Add(new Vector2Int(x1, y1) + p2);
                                }

                            }

                            if (TileNeighbours[q].X > tile.X)
                            {
                                int x1 = 0;
                                for (int y1 = 0; y1 < WorldChunkManager.ChunkBatchSize; y1++)
                                {
                                    x1 += Random.Range(-1, 1);
                                    x1 = (int)Mathf.Clamp(x1, 0, 5);
                                    curPositions.Add(new Vector2Int(WorldChunkManager.ChunkBatchSize - x1 - 1, y1) + p2);
                                }
                            }

                            if (TileNeighbours[q].Y < tile.Y)
                            {
                                int x1 = 0;
                                for (int y1 = 0; y1 < WorldChunkManager.ChunkBatchSize; y1++)
                                {
                                    x1 += Random.Range(-1, 1);
                                    x1 = (int)Mathf.Clamp(x1, 0, 5);
                                    curPositions.Add(new Vector2Int(y1, x1) + p2);
                                }
                            }
                        
                            if (TileNeighbours[q].Y > tile.Y)
                            {
                                int x1 = 0;
                                for (int y1 = 0; y1 < WorldChunkManager.ChunkBatchSize; y1++)
                                {
                                    x1 += Random.Range(-1, 1);
                                    x1 = (int)Mathf.Clamp(x1, 0, 5);
                                    curPositions.Add(new Vector2Int(y1, WorldChunkManager.ChunkBatchSize - x1 - 1) + p2);
                                }
                            }
                           
                            neighbours += curPositions.Count;
                            if (curPositions.Count > 0)
                            {
                                Debug.Log("Coast Gen: Generating for neighbour " + overworldCoords + "," + TileNeighbours[q].X + "," + TileNeighbours[q].Y + " as its got a water body " + " total changed " +
                                                               curPositions.Count + " " + curPositions[0] + "," + curPositions[curPositions.Count - 1]);
                            }
                            Positions.Add(curPositions);

                        }
                    } 
                }

            }
        }
        //todo add code to add river points to world chunk batch so it can be used in city generation to not spawn over it
        Debug.Log("Coast Gen: generating wanderer at " + cornerAsBatchCoords + " count " + Positions.Count+","+neighbours);
        Vector2Int pos2 = new Vector2Int();


        int resultWidth = DrunkWanderer.Width();
        int resultHeight = DrunkWanderer.Height();
        CoastlineDrunkWandererResult result = new CoastlineDrunkWandererResult(resultWidth, resultHeight, Positions, cornerAsBatchCoords);
        result.DrawPoints();

        CoastlineData.Add(overworldStartCorner, result);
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
                        if (curPositions.Count > 0)
                        {
                            Debug.Log("Coast Gen: adding riv position " + curPositions[0]);
                        }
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
                        if (curPositions.Count > 0)
                        {
                            Debug.Log("Coast Gen: adding riv position " + curPositions[0]);
                        }
                        Positions.Add(curPositions);

                    }
                }
               
            }
        }
        //todo add code to add river points to world chunk batch so it can be used in city generation to not spawn over it
        
        Vector2Int pos2 = new Vector2Int();

       
        int resultWidth = DrunkWanderer.Width();
        int resultHeight = DrunkWanderer.Height();
        DrunkWandererResult result = new DrunkWandererResult(resultWidth, resultHeight, Positions, cornerAsBatchCoords);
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
