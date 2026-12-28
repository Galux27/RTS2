using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
public class DrunkWandererRoadController : MonoBehaviour
{

    static DrunkWandererRoadController instance;
    public static DrunkWandererRoadController Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<DrunkWandererRoadController>(true);
            }
            return instance;
        }
    }

    public Dictionary<Vector2Int, DrunkWandererRoadData> RoadData= new Dictionary<Vector2Int, DrunkWandererRoadData>();

    public bool DoesDataExist(Vector2Int batchCoords)
    {
        Vector2Int batchChunkIsIn = DrunkWandererController.Instance.ConvertWorldCoordsToDrunkCoords(batchCoords);
        //work out the overworld coords of the start point of the drunk wander dataset
        Vector2Int overworldCoordsOfBatchStart = new Vector2Int(batchChunkIsIn.x / WorldChunkManager.ChunkBatchSize, batchChunkIsIn.y / WorldChunkManager.ChunkBatchSize);
        //Create data for the rivers of the overworld tiles that it covers
        //call the drunk wander generate method
        return RoadData.ContainsKey(overworldCoordsOfBatchStart);
       
    }

    public DrunkWandererRoadData GetRoadData(Vector2Int OverworldCoords, Vector2Int batchCoords)
    {
        Vector2Int overworldCoords = OverworldCoords;
        Vector2Int batchChunkIsIn = DrunkWandererController.Instance.ConvertWorldCoordsToDrunkCoords(batchCoords);
        //work out the overworld coords of the start point of the drunk wander dataset
        Vector2Int overworldCoordsOfBatchStart = new Vector2Int(batchChunkIsIn.x / WorldChunkManager.ChunkBatchSize, batchChunkIsIn.y / WorldChunkManager.ChunkBatchSize);
        //Create data for the rivers of the overworld tiles that it covers
        //call the drunk wander generate method
        if (!RoadData.ContainsKey(overworldCoordsOfBatchStart))
        {
            GenerateRoadData(overworldCoordsOfBatchStart, batchChunkIsIn);
        }

        return RoadData[overworldCoordsOfBatchStart];
    }

    void GenerateRoadData(Vector2Int overworldStartCorner,Vector2Int batch)
    {
        List<Vector2Int> RoadConnections = new List<Vector2Int>(),
            Above=new List<Vector2Int>(),
            Below=new List<Vector2Int>(),
            Left=new List<Vector2Int>(),
            Right=new List<Vector2Int>();
        
        int width = DrunkWanderer.Width() / WorldChunkManager.ChunkBatchSize;
        int height = DrunkWanderer.Height() / WorldChunkManager.ChunkBatchSize;
        Vector2Int pos = new Vector2Int();
        OverworldTile tile = null;
        OverworldFeature checkingFor = OverworldFeature.MinorRoad;
        DrunkWandererRoadData data = new DrunkWandererRoadData(DrunkWanderer.Width(), DrunkWanderer.Height(), overworldStartCorner);
        Vector2Int[,] RoadPoints = new Vector2Int[width,height];
        Vector2Int lowGridPos = new Vector2Int();
        Vector2Int highGridPos = new Vector2Int(DrunkWanderer.Width(),DrunkWanderer.Height());
        float xLerp = 0f;
        float yLerp = 0f;
        float xIncrement = 1f / width;
        float yIncrement = 1f / height;
        Vector3 offset = new Vector3(overworldStartCorner.x*WorldChunkManager.ChunkBatchSize,overworldStartCorner.y*WorldChunkManager.ChunkBatchSize);

        Debug.DrawLine(new Vector3(lowGridPos.x, lowGridPos.y) + offset, new Vector3(lowGridPos.x, highGridPos.y) + offset, Color.red, 999f);
        Debug.DrawLine(new Vector3(lowGridPos.x, lowGridPos.y) + offset, new Vector3(highGridPos.x, lowGridPos.y) + offset, Color.red, 999f);
        Debug.DrawLine(new Vector3(highGridPos.x, lowGridPos.y) + offset, new Vector3(highGridPos.x, highGridPos.y) + offset, Color.red, 999f);
        Debug.DrawLine(new Vector3(lowGridPos.x, highGridPos.y) + offset, new Vector3(highGridPos.x, highGridPos.y) + offset, Color.red, 999f);


        for (int x = 0; x < width; x++)
        {
            xLerp = Mathf.InverseLerp(0, width, x);
            for(int y = 0; y < height; y++)
            {
                yLerp = Mathf.InverseLerp(0, height, y);

                pos.x = x;
                pos.y = y;
                pos += overworldStartCorner;
                tile = OverworldGenerator.Instance.GetOverworldTile(pos);

                if (tile.Features.Contains(checkingFor))
                {
                    lowGridPos.x = (int)Mathf.Lerp(0, DrunkWanderer.Width(), xLerp);
                    highGridPos.x = (int)Mathf.Lerp(0, DrunkWanderer.Width(), xLerp + xIncrement);
                    lowGridPos.y = (int)Mathf.Lerp(0, DrunkWanderer.Height(), yLerp);
                    highGridPos.y = (int)Mathf.Lerp(0, DrunkWanderer.Height(), yLerp + yIncrement);
                    //Debug.DrawLine(new Vector3(lowGridPos.x, lowGridPos.y) + offset, new Vector3(lowGridPos.x, highGridPos.y) + offset, Color.blue, 999f);
                    //Debug.DrawLine(new Vector3(lowGridPos.x, lowGridPos.y) + offset, new Vector3(highGridPos.x, lowGridPos.y) + offset, Color.blue, 999f);
                    //Debug.DrawLine(new Vector3(highGridPos.x, lowGridPos.y) + offset, new Vector3(highGridPos.x, highGridPos.y) + offset, Color.blue, 999f);
                    //Debug.DrawLine(new Vector3(lowGridPos.x, highGridPos.y) + offset, new Vector3(highGridPos.x, highGridPos.y) + offset, Color.blue, 999f);

                    RoadPoints[x, y] = data.GetNearestPassibleCoords((pos - overworldStartCorner) * WorldChunkManager.ChunkBatchSize);
                    for(int x1 = x - 1; x1 <= x + 1; x1++)
                    {
                        for(int y1= y - 1; y1 <= y + 1; y1++)
                        {
                            if (x1 == x || y1 == y)
                            {
                                Vector2Int pos2 = new Vector2Int(x1, y1) + overworldStartCorner;
                                OverworldTile tile2 = OverworldGenerator.Instance.GetOverworldTile(pos2);
                                if (tile2.Features.Contains(checkingFor))
                                {
                                    if (x1 < x)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(lowGridPos.x, RoadPoints[x, y].y));
                                        if (x == 0)
                                        {
                                            Left.Add(RoadPoints[x, y]);
                                            Left.Add(new Vector2Int(lowGridPos.x, RoadPoints[x, y].y));
                                        }
                                    }

                                    if (x1 > x)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(highGridPos.x-1, RoadPoints[x, y].y));
                                        if (x == width - 1)
                                        {
                                            Right.Add(RoadPoints[x, y]);
                                            Right.Add(new Vector2Int(highGridPos.x - 1, RoadPoints[x, y].y));
                                        }
                                    }

                                    if (y1 < y)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(RoadPoints[x, y].x, lowGridPos .y));
                                        if (y == 0)
                                        {
                                            Below.Add(RoadPoints[x, y]);
                                            Below.Add(new Vector2Int(RoadPoints[x, y].x, lowGridPos.y));
                                        }
                                    }

                                    if (y1 > y)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(RoadPoints[x, y].x, highGridPos.y-1));
                                        if (y == height - 1)
                                        {
                                            Above.Add(RoadPoints[x, y]);
                                            Above.Add(new Vector2Int(RoadPoints[x, y].x, highGridPos.y - 1));
                                        }
                                    }
                                }

                            }
                            else
                            {
                                Vector2Int pos2 = new Vector2Int(x1, y1) + overworldStartCorner;
                                OverworldTile tile2 = OverworldGenerator.Instance.GetOverworldTile(pos2);
                                if (tile2.Features.Contains(checkingFor))
                                {
                                    if (x1 < x && y1<y)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(lowGridPos.x, lowGridPos.y));
                                        if (y == 0)
                                        {
                                            Below.Add(RoadPoints[x, y]);
                                            Below.Add(new Vector2Int(RoadPoints[x, y].x, lowGridPos.y));
                                        }
                                        if (x == 0)
                                        {
                                            Left.Add(RoadPoints[x, y]);
                                            Left.Add(new Vector2Int(lowGridPos.x, RoadPoints[x, y].y));
                                        }
                                    }

                                    if (x1 > x && y1>y)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(highGridPos.x - 1, highGridPos.y - 1));
                                        if (y == height - 1)
                                        {
                                            Above.Add(RoadPoints[x, y]);
                                            Above.Add(new Vector2Int(RoadPoints[x, y].x, highGridPos.y - 1));
                                        }

                                        if (x == width - 1)
                                        {
                                            Right.Add(RoadPoints[x, y]);
                                            Right.Add(new Vector2Int(highGridPos.x - 1, RoadPoints[x, y].y));
                                        }
                                    }

                                    if (x1 < x && y1 > y)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(lowGridPos.x, highGridPos.y - 1));
                                        if (y == height - 1)
                                        {
                                            Above.Add(RoadPoints[x, y]);
                                            Above.Add(new Vector2Int(RoadPoints[x, y].x, highGridPos.y - 1));
                                        }
                                        if (x == 0)
                                        {
                                            Left.Add(RoadPoints[x, y]);
                                            Left.Add(new Vector2Int(lowGridPos.x, RoadPoints[x, y].y));
                                        }
                                    }

                                    if (x1 > x && y1 < y)
                                    {
                                        RoadConnections.Add(RoadPoints[x, y]);
                                        RoadConnections.Add(new Vector2Int(highGridPos.x - 1, lowGridPos.y));
                                        if (y == 0)
                                        {
                                            Below.Add(RoadPoints[x, y]);
                                            Below.Add(new Vector2Int(RoadPoints[x, y].x, lowGridPos.y));
                                        }

                                        if (x == width - 1)
                                        {
                                            Right.Add(RoadPoints[x, y]);
                                            Right.Add(new Vector2Int(highGridPos.x - 1, RoadPoints[x, y].y));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                
            }
        }
       
        Vector2Int[,] NeighbourRoadPoints = new Vector2Int[width, height];
        Vector2Int batchCoords = Vector2Int.zero;
        DrunkWandererRoadData neighbourData = null;
        int edgeCount = 0, RoadEdge = 0 ;

        for(int y = 0; y < height; y++)
        {
            int x = width - 1;
            pos.x = x + overworldStartCorner.x;
            pos.y = y + overworldStartCorner.y;
            tile = OverworldGenerator.Instance.GetOverworldTile(pos);
            if (RoadPoints[x, y].x >= 0)
            {
                if (!tile.Features.Contains(checkingFor))
                {
                    NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);
                }
                else
                {
                    NeighbourRoadPoints[x, y] = RoadPoints[x, y];
                    NeighbourRoadPoints[x, y].x = DrunkWanderer.Width() - 1;
                    RoadConnections.Add(NeighbourRoadPoints[x, y]);
                    RoadConnections.Add(RoadPoints[x, y]);

                    edgeCount++;
                }
            }
            else
            {
                NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);

            }
            x = 0;
            if (RoadPoints[x, y].x >= 0)
            {
                pos.x = x + overworldStartCorner.x;
                pos.y = overworldStartCorner.y - 1;
                tile = OverworldGenerator.Instance.GetOverworldTile(pos);
                if (!tile.Features.Contains(checkingFor))
                {
                    NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);
                }
                else
                {
                    NeighbourRoadPoints[x, y] = RoadPoints[x, y];
                    NeighbourRoadPoints[x, y].x = 0;

                    RoadEdge++;
                }
            }
            else
            {
                NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);

            }
        }


        for (int x = 0; x < width; x++)
        {
            int y = height - 1;
            pos.x = x + overworldStartCorner.x;
            pos.y = y + overworldStartCorner.y;
            tile = OverworldGenerator.Instance.GetOverworldTile(pos);
            if (RoadPoints[x, y].x >= 0)
            {
                if (!tile.Features.Contains(checkingFor))
                {
                    NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);
                }
                else
                {
                    NeighbourRoadPoints[x, y] = RoadPoints[x, y];
                    NeighbourRoadPoints[x, y].y = DrunkWanderer.Height() - 1;
                    RoadConnections.Add(NeighbourRoadPoints[x, y]);
                    RoadConnections.Add(RoadPoints[x, y]);

                    edgeCount++;
                }
            }
            else
            {
                NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);

            }
            y = 0;
            if (RoadPoints[x, y].x >= 0)
            {
                pos.x = x + overworldStartCorner.x;
                pos.y = overworldStartCorner.y - 1;
                tile = OverworldGenerator.Instance.GetOverworldTile(pos);
                if (!tile.Features.Contains(checkingFor))
                {
                    NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);
                }
                else
                {
                    NeighbourRoadPoints[x, y] = RoadPoints[x, y];
                    NeighbourRoadPoints[x, y].y = 0;

                    RoadEdge++;
                }
            }
            else
            {
                NeighbourRoadPoints[x, y] = new Vector2Int(-1, -1);

            }
        }

        Vector2Int neighbourPoint = new Vector2Int(overworldStartCorner.x * WorldChunkManager.ChunkBatchSize,
          (overworldStartCorner.y * WorldChunkManager.ChunkBatchSize) + height * WorldChunkManager.ChunkBatchSize + 1);
        if (DrunkWandererRoadController.instance.DoesDataExist(neighbourPoint))
        {
            RoadConnections.AddRange(DrunkWandererRoadController.Instance.GetRoadData(overworldStartCorner, neighbourPoint).Below);
        }

        neighbourPoint = new Vector2Int(overworldStartCorner.x * WorldChunkManager.ChunkBatchSize,
          (overworldStartCorner.y * WorldChunkManager.ChunkBatchSize) - height * WorldChunkManager.ChunkBatchSize );
        if (DrunkWandererRoadController.instance.DoesDataExist(neighbourPoint))
        {
            RoadConnections.AddRange(DrunkWandererRoadController.Instance.GetRoadData(overworldStartCorner, neighbourPoint).Above);
        }

        neighbourPoint = new Vector2Int((overworldStartCorner.x * WorldChunkManager.ChunkBatchSize) + width*WorldChunkManager.ChunkBatchSize+1,
         (overworldStartCorner.y * WorldChunkManager.ChunkBatchSize));
        if (DrunkWandererRoadController.instance.DoesDataExist(neighbourPoint))
        {
            RoadConnections.AddRange(DrunkWandererRoadController.Instance.GetRoadData(overworldStartCorner, neighbourPoint).Left);
        }
        neighbourPoint = new Vector2Int((overworldStartCorner.x * WorldChunkManager.ChunkBatchSize) - width * WorldChunkManager.ChunkBatchSize,
       (overworldStartCorner.y * WorldChunkManager.ChunkBatchSize));
        if (DrunkWandererRoadController.instance.DoesDataExist(neighbourPoint))
        {
            RoadConnections.AddRange(DrunkWandererRoadController.Instance.GetRoadData(overworldStartCorner, neighbourPoint).Right);
        }
        data.GenerateRoads(RoadConnections,checkingFor,batch);
        data.DebugDrawRoads();
        data.SetRoadsOnEdge(Above, Below, Left, Right);
        RoadData.Add(overworldStartCorner, data);
    }

    //add something to get diagonal neighbours to fix issue with missing chunks
    void AssignNeighboursToList(ref List<Vector2Int> positions,int x,int y, Vector2Int[,] roadPoints)
    {
        positions.Clear();
        int horizontalCount = 0;
        if (x > 0)
        {
            if (roadPoints[x - 1, y].x >= 0)
            {
                positions.Add(roadPoints[x - 1, y]);
                horizontalCount++;
            }
            
        }

        if (x < roadPoints.GetLength(0)-1)
        {
            if (roadPoints[x + 1, y].x >= 0)
            {
                positions.Add(roadPoints[x + 1, y]);
                horizontalCount++;
            }
        }

      
        int verticalCount = 0;
        if (y > 0)
        {
            if (roadPoints[x, y - 1].x >= 0)
            {
                positions.Add(roadPoints[x, y - 1]);
                verticalCount++;
            }
        }

        if (y < roadPoints.GetLength(1) - 1)
        {
            if (roadPoints[x , y + 1].x >= 0)
            {
                positions.Add(roadPoints[x , y + 1]);
                verticalCount++;
            }
        }

        //if (positions.Count <= 1)
        //{
        //    if (x > 0)
        //    {
        //        if (y > 0)
        //        {
        //            if (roadPoints[x - 1, y - 1].x >= 0)
        //            {
        //                positions.Add(roadPoints[x - 1, y - 1]);
        //            }
        //        }

        //        if (y < roadPoints.GetLength(1) - 1)
        //        {
        //            if (roadPoints[x - 1, y + 1].x >= 0)
        //            {
        //                positions.Add(roadPoints[x - 1, y + 1]);
        //            }
        //        }

        //    }

        //    if (x < roadPoints.GetLength(0) - 1)
        //    {
        //        if (y < roadPoints.GetLength(1) - 1)
        //        {
        //            if (roadPoints[x + 1, y + 1].x >= 0)
        //            {
        //                positions.Add(roadPoints[x + 1, y + 1]);
        //            }
        //        }

        //        if (y > 0)
        //        {
        //            if (roadPoints[x + 1, y - 1].x >= 0)
        //            {
        //                positions.Add(roadPoints[x + 1, y - 1]);
        //            }
        //        }
        //    }
        //}
    }
}

public class DrunkWandererRoadData
{
    const int MaxNodesCanCheck = 3000;

    public DrunkWandererRoadNode[,] RoadNodes;
    bool DoesOverworldHaveSettlement(Vector2Int coords)
    {
        return OverworldGenerator.Instance.GetOverworldTile(coords.x, coords.y).Features.Contains(OverworldFeature.Settlement);
    }

    public DrunkWandererRoadData(int width, int height, Vector2Int bottomLeft)
    {
        RoadNodes = new DrunkWandererRoadNode[width, height];
        Vector2Int worldPos = new Vector2Int(0, 0);
        Vector2Int cornerWorld = OverworldGenerator.Instance.ConvertOverworldCoordsToWorldCoordsTo(bottomLeft);
        Vector2Int overworld = new Vector2Int();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                worldPos = cornerWorld;
                worldPos.x += x;
                worldPos.y += y;
                overworld = WorldChunkManager.Instance.ConvertWorldCoordsToOverworldCoords(worldPos);
                RoadNodes[x, y] = new DrunkWandererRoadNode(x, y,!DoesOverworldHaveSettlement(overworld));
            }
        }

      DrunkWandererResult data = DrunkWandererController.Instance.GetRiverData(bottomLeft,DrunkWandererController.Instance.ConvertWorldCoordsToDrunkCoords(bottomLeft));
        if (data != null)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (data.Data[x, y].HasWater)
                    {
                        RoadNodes[x, y].Weight += 1000;
                    }
                }
            }
        }

        data = DrunkWandererController.Instance.GetCoastlineData(bottomLeft, DrunkWandererController.Instance.ConvertWorldCoordsToDrunkCoords(bottomLeft));
        if (data != null)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (data.Data[x, y].HasWater)
                    {
                        RoadNodes[x, y].Weight += 100000;
                    }
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                AssignNeighboursNode(x, y);
            }
        }
    }

    void AssignNeighboursNode( int x, int y)
    {
        if (x > 0)
        {

            RoadNodes[x,y].neighbours.Add(RoadNodes[x - 1, y]);
            
        }

        if (x < RoadNodes.GetLength(0) - 1)
        {

            RoadNodes[x, y].neighbours.Add(RoadNodes[x + 1, y]);
            
        }

        if (y > 0)
        {

            RoadNodes[x, y].neighbours.Add(RoadNodes[x, y - 1]);
            
        }

        if (y < RoadNodes.GetLength(1) - 1)
        {

            RoadNodes[x, y].neighbours.Add(RoadNodes[x, y + 1]);
            
        }
    }


    public Vector2Int GetNearestPassibleCoords(Vector2Int startPoint)
    {
        int width = Mathf.Min(RoadNodes.GetLength(0) - 1, startPoint.x + WorldChunkManager.ChunkBatchSize);
        int height = Mathf.Min(RoadNodes.GetLength(1) - 1, startPoint.y + WorldChunkManager.ChunkBatchSize);
        int startX = Mathf.Clamp(startPoint.x,0, width);
        int startY = Mathf.Clamp(startPoint.y,0, height);
        for (int x = startX; x < width; x++)
        {
            for (int y = startY; y < height; y++)
            {
                if (RoadNodes[x, y].Weight <= 100)
                {
                    return new Vector2Int(x, y);
                }
            }
        }
        return new Vector2Int(startPoint.x + WorldChunkManager.ChunkBatchSize / 2, startPoint.y + WorldChunkManager.ChunkBatchSize / 2);
    }
    public List<DrunkWandererFinalRoad> RoadsGenerated = new List<DrunkWandererFinalRoad>();
    Color DebugCol;
    public void DebugDrawRoads()
    {
       
        Vector3 p1 = new Vector3();
        Vector3 p2 = new Vector3();
        for(int x = 0; x < RoadsGenerated.Count; x++)
        {
            for(int y = 0; y < RoadsGenerated[x].path.Count-1; y++)
            {
                DebugCol = new Color(Random.value, Random.value, Random.value, 1f);
                p1.x = RoadsGenerated[x].path[y].x;
                p1.y= RoadsGenerated[x].path[y].y;
                p2.x = RoadsGenerated[x].path[y + 1].x;
                p2.y = RoadsGenerated[x].path[y + 1].y;
                Debug.DrawLine(p1, p2, DebugCol, 999f); 
            }
        }
    }

    public List<Vector2Int> Above, Below, Left, Right;
    public void SetRoadsOnEdge(List<Vector2Int> above, List<Vector2Int> below, List<Vector2Int> left, List<Vector2Int> right)
    {
        Above = above;
        Below = below;
        Left = left;
        Right = right;
    }

    public void GenerateRoads(List<Vector2Int> PointsToLink, OverworldFeature feature,Vector2Int worldOffset)
    {
        //seems to have an issue with getting neighbours and ones in the same area but in a diagonal direction?
        List<DrunkWandererRoadNode> Path = new List<DrunkWandererRoadNode>();
        Vector2Int curPos = new Vector2Int();
        Vector2Int nextPos = new Vector2Int();
        Vector2 dirToNextPos =new Vector2();
        Vector2 dirToLastPos = new Vector2();
        for(int x = 0; x < PointsToLink.Count; x+=2)
        {
            try
            {
                Path = FindPath(PointsToLink[x], PointsToLink[x + 1]);
            }catch(System.Exception e)
            {
                Debug.LogError("error getting path between "+ PointsToLink[x]+" and " + PointsToLink[x+1]+" errir "+e.ToSafeString());
                continue;
            }
            if (Path != null)
            {
                List<Vector2Int> Road = new List<Vector2Int>();
                Road.Add(PointsToLink[x]+worldOffset);
                for(int q = 0; q < Path.Count-1; q++)
                {
                    nextPos.x = Path[q + 1].X;
                    nextPos.y = Path[q + 1].Y;
                    curPos.x = Path[q].X;
                    curPos.y = Path[q].Y;
                    dirToNextPos = nextPos - curPos;
                    dirToNextPos=dirToNextPos.normalized;
                    if (q == 0)
                    {
                        dirToLastPos = dirToNextPos;
                    }
                    else if (dirToNextPos != dirToLastPos )
                    {
                        Road.Add(curPos+worldOffset);
                        dirToLastPos = dirToNextPos;
                    }
                }
                Road.Add(PointsToLink[x+1] + worldOffset);
                RoadsGenerated.Add(new DrunkWandererFinalRoad(feature,Road));
            }
            else
            {
                Debug.LogError("Road Edge: error getting path between " + PointsToLink[x] + " and " + PointsToLink[x + 1] + " was null");

            }
        }
    }



    public List<DrunkWandererRoadNode> FindPath(Vector2Int startPos, Vector2Int targetPos)
    {
        HashSet<DrunkWandererRoadNode> closedSet = new HashSet<DrunkWandererRoadNode>();
        List<DrunkWandererRoadNode> openSet = new List<DrunkWandererRoadNode>();
        //get player and target position in grid coords
        DrunkWandererRoadNode seekerNode = RoadNodes[startPos.x,startPos.y];
        DrunkWandererRoadNode targetNode = RoadNodes[targetPos.x, targetPos.y];
       
        //  Debug.Log("Starting path from " + startPos + " to " + targetPos + " start null " + (seekerNode == null) + "," + (targetNode == null));
        int count = 0;
        openSet.Clear();
        closedSet.Clear();

        openSet.Add(seekerNode);

        //calculates path for pathfinding
        while (openSet.Count > 0 && count < MaxNodesCanCheck)
        {
            count++;
            //iterates through openSet and finds lowest FCost
            DrunkWandererRoadNode node = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].FCost <= node.FCost)
                {
                    if (openSet[i].hCost < node.hCost)
                        node = openSet[i];
                }
            }

            openSet.Remove(node);
            closedSet.Add(node);

            //If target found, retrace path
            if (node == targetNode)
            {
                // Debug.Log("Path Count " + count);
                return RetracePath(seekerNode, targetNode);

            }
            //adds neighbor nodes to openSet
            foreach (DrunkWandererRoadNode neighbour in node.neighbours)
            {
                if ( closedSet.Contains(neighbour))
                {
                    continue;
                }

                int newCostToNeighbour = node.gCost + GetDistance(node, neighbour) + neighbour.Weight;
                if (newCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.SetParent( node);// = node;

                    if (!openSet.Contains(neighbour))
                        openSet.Add(neighbour);
                }
            }
        }
        return null;
    }

    List<DrunkWandererRoadNode> RetracePath(DrunkWandererRoadNode startNode, DrunkWandererRoadNode endNode)
    {
        List<DrunkWandererRoadNode> path = new List<DrunkWandererRoadNode>();
        DrunkWandererRoadNode currentNode = endNode;
        try
        {
            while (currentNode != startNode)
            {
                if (path.Contains(currentNode))
                {
                    break;
                }
                path.Add(currentNode);
                currentNode = currentNode.Parent;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Path Length Found:  Error retracing path, path len" + path.Count + "," + e.ToSafeString());
        }
        path.Add(startNode);
        // Debug.Log("Path Length Found: " + path.Count);

        path.Reverse();

        return path;

    }

    static int GetDistance(DrunkWandererRoadNode nodeA, DrunkWandererRoadNode nodeB)
    {
        int dstX = Mathf.Abs(nodeA.X - nodeB.X);
        int dstY = Mathf.Abs(nodeA.Y - nodeB.Y);

        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }
}

public class DrunkWandererFinalRoad
{
    public List<Vector2Int> path = new List<Vector2Int>();
    public OverworldFeature Feature;

    public DrunkWandererFinalRoad(OverworldFeature feature,List<Vector2Int> path)
    {
        this.path = path;
        Feature = feature;
    }
}

public class DrunkWandererRoadNode
{
    public int X, Y;
    public int Weight;
    public int gCost;
    //The estimated cost from the current point to the end of the current traversal
    public int hCost;
    public List<DrunkWandererRoadNode> neighbours = new List<DrunkWandererRoadNode>();

    public OverworldFeature Feature=OverworldFeature.None;
    public int FCost
    {
        get
        {
            return gCost + hCost+Weight;
        }
    }

    public DrunkWandererRoadNode Parent;
    public DrunkWandererRoadNode(int x, int y, bool randomness = true)
    {
        X = x;
        Y = y;
        if (randomness)
        {
            Weight = Random.Range(0, 20);
        }
    }
    public void SetParent(DrunkWandererRoadNode node)
    {
        Parent = node;
    }
}
