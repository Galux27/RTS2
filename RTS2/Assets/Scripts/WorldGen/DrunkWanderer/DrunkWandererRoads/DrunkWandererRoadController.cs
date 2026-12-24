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
        List<Vector2Int> RoadConnections = new List<Vector2Int>();
        int width = DrunkWanderer.Width() / WorldChunkManager.ChunkBatchSize;
        int height = DrunkWanderer.Height() / WorldChunkManager.ChunkBatchSize;
        Vector2Int pos = new Vector2Int();
        OverworldTile tile = null;
        OverworldFeature checkingFor = OverworldFeature.MinorRoad;
        DrunkWandererRoadData data = new DrunkWandererRoadData(DrunkWanderer.Width(), DrunkWanderer.Height(), overworldStartCorner);
        Vector2Int[,] RoadPoints = new Vector2Int[width,height];
        for (int x = overworldStartCorner.x; x < overworldStartCorner.x + width; x++)
        {
            for (int y = overworldStartCorner.y; y < overworldStartCorner.y + height; y++)
            {
                pos.x = x;
                pos.y = y;
                tile = OverworldGenerator.Instance.GetOverworldTile(pos);
                if (!tile.Features.Contains(checkingFor))
                {
                    RoadPoints[x - overworldStartCorner.x, y - overworldStartCorner.y] = new Vector2Int(-1, -1);

                }
                else
                {
                    RoadPoints[x - overworldStartCorner.x, y - overworldStartCorner.y] = data.GetNearestPassibleCoords((pos - overworldStartCorner) * WorldChunkManager.ChunkBatchSize);
                }

            }
        }

        List<Vector2Int> neighbours = new List<Vector2Int>();
        for(int x = 0; x < width; x++)
        {
            for(int y=0;y<height;y++)
            {
                if (RoadPoints[x, y].x >= 0)
                {
                    AssignNeighboursToList(ref neighbours, x, y, RoadPoints);
                    for(int q = 0; q < neighbours.Count; q++)
                    {
                        RoadConnections.Add(RoadPoints[x, y]);
                        RoadConnections.Add(neighbours[q]);

                    }
                }
            }
        }

        data.GenerateRoads(RoadConnections,checkingFor,batch);
        data.DebugDrawRoads();
        RoadData.Add(overworldStartCorner, data);
    }

    void AssignNeighboursToList(ref List<Vector2Int> positions,int x,int y, Vector2Int[,] roadPoints)
    {
        positions.Clear();
        //if (x > 0)
        //{
        //    if (roadPoints[x - 1, y].x >= 0) 
        //    {
        //        positions.Add(roadPoints[x - 1, y]);
        //    }
        //}

        if (x < roadPoints.GetLength(0)-1)
        {
            if (roadPoints[x + 1, y].x >= 0)
            {
                positions.Add(roadPoints[x + 1, y]);
            }
        }

        //if (y > 0)
        //{
        //    if (roadPoints[x, y - 1].x >= 0)
        //    {
        //        positions.Add(roadPoints[x , y - 1]);
        //    }
        //}

        if (y < roadPoints.GetLength(1) - 1)
        {
            if (roadPoints[x , y + 1].y >= 0)
            {
                positions.Add(roadPoints[x , y + 1]);
            }
        }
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
        for(int x = startPoint.x; x < startPoint.x + WorldChunkManager.ChunkBatchSize; x++)
        {
            for (int y = startPoint.y; y< startPoint.y + WorldChunkManager.ChunkBatchSize; y++)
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

    public void DebugDrawRoads()
    {
        Vector3 p1 = new Vector3();
        Vector3 p2 = new Vector3();
        for(int x = 0; x < RoadsGenerated.Count; x++)
        {
            for(int y = 0; y < RoadsGenerated[x].path.Count-1; y++)
            {
                p1.x = RoadsGenerated[x].path[y].x;
                p1.y= RoadsGenerated[x].path[y].y;
                p2.x = RoadsGenerated[x].path[y + 1].x;
                p2.y = RoadsGenerated[x].path[y + 1].y;
                Debug.DrawLine(p1, p2, Color.red, 999f); 
            }
        }
    }

    public void GenerateRoads(List<Vector2Int> PointsToLink, OverworldFeature feature,Vector2Int worldOffset)
    {
        List<DrunkWandererRoadNode> Path = new List<DrunkWandererRoadNode>();
        Vector2Int curPos = new Vector2Int();
        Vector2Int nextPos = new Vector2Int();
        Vector2 dirToNextPos =new Vector2();
        Vector2 dirToLastPos = new Vector2();
        for(int x = 0; x < PointsToLink.Count; x+=2)
        {
            Path = FindPath(PointsToLink[x], PointsToLink[x + 1]);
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
