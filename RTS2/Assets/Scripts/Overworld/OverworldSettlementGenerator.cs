using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
[CreateAssetMenu(fileName = "Overworld Settlement Generator", menuName = "Overworld/Settlement Generator", order = 1)]
public class OverworldSettlementGenerator : OverworldFeatureGenerator
{
    public int SettlementPopulationMinimum,SettlementPopulationMaximum;
    public int NumberOfSettlements,ExpandChance;
    public int MinSettlementElemevation,MaxSettlementElemevation;
    int width, height;

    public override void GenerateFeature(OverworldTile[,] world)
    {
        OverworldSettlement[] settlements=new OverworldSettlement[NumberOfSettlements];
        Vector2Int coords = new Vector2Int();
        width = world.GetLength(0);
        height = world.GetLength(1);
        coords.x = Random.Range(0, width);
        coords.y = Random.Range(0, height);
   
        List<Vector2Int> coordsUsed = new List<Vector2Int>();
        for (int x = 0; x < NumberOfSettlements; x++)
        {
            while (!validCoords(coords, world,coordsUsed) && coordsUsed.Contains(coords)==false)
            {
                coords.x = Random.Range(0, width);
                coords.y = Random.Range(0, height);
            }
            settlements[x] = new OverworldSettlement(Random.Range(SettlementPopulationMinimum, SettlementPopulationMaximum));
            settlements[x].AddTile(coords,ref world);
            Neighbours(coords, world);
            for(int q = 0; q < neighbourCache.Count; q++)
            {
                settlements[x].AddToWaitingRoom(neighbourCache[q]);
            }
            coordsUsed.Add(coords);
            coords.x = Random.Range(0, width);
            coords.y = Random.Range(0, height);
        }

        bool CanContinue = true;
        while (CanContinue)
        {
            bool hitAnything = false;
            for(int x = 0; x < NumberOfSettlements; x++)
            {
                if (settlements[x].CanExpand())
                {
                    hitAnything = true;
                    ExpandSettlement(settlements[x], ref world);
                }
            }
            
            CanContinue = hitAnything;
            
        }
        OverworldGenerator.Instance.Settlements = settlements;
    }

    void ExpandSettlement(OverworldSettlement toExpand,ref OverworldTile[,] world)
    {
        List<Vector2Int> coordsToAdd = new List<Vector2Int>();

        while (toExpand.waitingRoom.Count > 0)
        {
            int x = Random.Range(0, toExpand.waitingRoom.Count);
            Neighbours(toExpand.waitingRoom[x], world);
            toExpand.AddTile(toExpand.waitingRoom[x], ref world);
            if (!toExpand.CanExpand())
            {
                return;
            }
            for (int q = 0; q < neighbourCache.Count; q++)
            {
                if (coordsToAdd.Contains(neighbourCache[q]) == false
                    && toExpand.pointsInSettlement.Contains(neighbourCache[q]) == false
                    && toExpand.waitingRoom.Contains(neighbourCache[q]) == false)
                {
                    coordsToAdd.Add(neighbourCache[q]);
                }
            }
            toExpand.waitingRoom.RemoveAt(x);
        }
       
        toExpand.waitingRoom = coordsToAdd;
    }

    List<Vector2Int> neighbourCache;
    void Neighbours(Vector2Int coords, OverworldTile[,] world)
    {
        neighbourCache = new List<Vector2Int>();
        if (validCoords(coords.x + 1, coords.y,world) && Random.Range(0, 100) < ExpandChance)
        {
            neighbourCache.Add(coords + new Vector2Int(1, 0));
        }
        if (validCoords(coords.x - 1, coords.y, world) && Random.Range(0, 100) < ExpandChance)
        {
            neighbourCache.Add(coords + new Vector2Int(-1, 0));
        }
        if (validCoords(coords.x, coords.y + 1, world) && Random.Range(0, 100) < ExpandChance)
        {
            neighbourCache.Add(coords + new Vector2Int(0, 1));
        }
        if (validCoords(coords.x, coords.y - 1, world) && Random.Range(0,100)< ExpandChance)
        {
            neighbourCache.Add(coords + new Vector2Int(0, -1));
        }
    }
    bool validCoords(int x, int y, OverworldTile[,] world)
    {
        if (x < 0 || y < 0 || y >= height || x >= width)
        {
            return false;
        }
        if (world[x, y].Elevation >= MinSettlementElemevation && world[x, y].Elevation <= MaxSettlementElemevation)
        {
            return true;
        }

     
        return false;
    }
    bool validCoords(Vector2Int coords, OverworldTile[,] world,List<Vector2Int> existing = null)
    {
        if (coords.x < 0 || coords.y < 0 || coords.y >= height || coords.x >= width)
        {
            return false;
        }
        //for (int q = 0; q < existing.Count; q++)
        //{
        //    if (Vector2Int.Distance(coords, existing[q]) < 100)
        //    {
        //        return false;
        //    }
        //}


        if (world[coords.x, coords.y].Elevation >= MinSettlementElemevation && world[coords.x, coords.y].Elevation <= MaxSettlementElemevation)
        {
            return true;
        }
       
        

        return false;
    }
    bool validCoords(Vector2Int coords, int width, int height, OverworldTile[,] world)
    {
        if (coords.x < 0 || coords.y < 0 || coords.y >= height || coords.x >= width)
        {
            return false;
        }


        if (world[coords.x,coords.y].Elevation >=MinSettlementElemevation
            && world[coords.x, coords.y].Elevation <= MaxSettlementElemevation)
        {
            return true;
        }

        
        return false;
    }
}

public class OverworldSettlement
{
    static int BaseSettlmentID = 0;
    public int Id;
    public List<Vector2Int> pointsInSettlement,waitingRoom;
    public int RemainingPopulationToDistribute,TotalPopulation;
    public Color DebugColour;
    public GeneratedSettlement GeneratedInstance;


    public OverworldSettlement(int pop)
    {
        Id=BaseSettlmentID;
        BaseSettlmentID++;
        waitingRoom = new List<Vector2Int>();
        RemainingPopulationToDistribute = pop;
        TotalPopulation = pop;
        pointsInSettlement = new List<Vector2Int>();
        DebugColour = new Color(Random.value, Random.value, Random.value);
    }

    public void AddToWaitingRoom(Vector2Int tiles)
    {
        if (!pointsInSettlement.Contains(tiles) && !waitingRoom.Contains(tiles))
        {
            waitingRoom.Add(tiles);
        }
    }


    public void AddTile(Vector2Int coords,ref OverworldTile[,] world)
    {
        int toAdd = Random.Range(50, 200);
        toAdd=Mathf.Min(RemainingPopulationToDistribute, toAdd);
        world[coords.x, coords.y].AddFeatureToTile(OverworldFeature.Settlement);
        world[coords.x, coords.y].SetPopulation(this, toAdd);
        RemainingPopulationToDistribute -= toAdd;
        pointsInSettlement.Add(coords);
    }

    public bool CanExpand()
    {
        return RemainingPopulationToDistribute > 0&&waitingRoom.Count>0;
    }
    

    public void GenerateSettlement()
    {
        Settlement_Settings settings = GetSettingsForSettlement();
        GeneratedInstance = new GeneratedSettlement();
        GeneratedInstance.GenerateSettlementAreas(settings,WorldChunkManager.ChunkBatchSize);
        SettlementGenerator.GenerateSettlement(GeneratedInstance, settings);
        Debug.LogError("Generated settlement ID " + Id + "," + settings.Center + "," + settings.Size+","+GeneratedInstance.highways.Count+","+GeneratedInstance.avenues.Count+","+GeneratedInstance.roads.Count);
        //need to add something to split areas that are intersected by the original roads so they don't have buildings placed ontop of them
        //also need to add a bugfix so that the edges of chunks will be connected by these roads
        GeneratedInstance.PopulateAreas(settings, WorldChunkManager.ChunkBatchSize);

        SettlementTileArea area = new SettlementTileArea(GeneratedInstance, settings);
        GeneratedInstance.AssignBuildingsToArea(area, 64,settings);
        GeneratedInstance.PostGenPopulateAreas();

        SettlementGenerator.DebugDrawSettlementRoads(GeneratedInstance, 100f);

#if UNITY_EDITOR
        DebugCheats.Instance.LastSettlement = GeneratedInstance;
        DebugCheats.Instance.LastArea = area;
        DebugCheats.Instance.LastSettings = settings;
#endif

    }

    Vector2Int GetIndexesForRoadInSegment(DrunkWandererFinalRoad road,Vector2Int bottomLeft)
    {
        Vector2Int topRight = bottomLeft;
        topRight.x += WorldChunkManager.ChunkBatchSize;
        topRight.y += WorldChunkManager.ChunkBatchSize;

        Vector2Int retVal = new Vector2Int(-1,-1);

        for(int x = 0; x < road.path.Count; x++)
        {
            if (retVal.x == -1)
            {
                if (PointBetween(road.path[x], bottomLeft, topRight))
                {
                    retVal.x = x;
                }
            }
            else
            {
                if (PointBetween(road.path[x], bottomLeft, topRight))
                {
                    retVal.y = x;
                }
            }
        }


        return retVal;
    }

    bool PointBetween(Vector2Int point,Vector2Int min,Vector2Int max)
    {
        return ValBetween(point.x, min.x, max.x) && ValBetween(point.y, min.y, max.y);
    }

    bool ValBetween(int val,int min,int max)
    {
        return val >= min && val <= max;
    }

    public Settlement_Settings GetSettingsForSettlement()
    {
        Settlement_Settings settings = SettlementGeneratorSettingsController.Instance.BaseSettings;

        Vector2Int Min = new Vector2Int(9999999, 999999), Max = new Vector2Int(-9999999, -9999999);
        Vector2Int cp = pointsInSettlement[0];
        Vector2Int worldPosition = cp* WorldChunkManager.ChunkBatchSize;
        Vector2Int worldPositionTop = worldPosition + new Vector2Int(WorldChunkManager.ChunkBatchSize, WorldChunkManager.ChunkBatchSize);
        Vector2Int overworldOffset = OverworldGenerator.Instance.GetOverworldStartingCoords() * WorldChunkManager.ChunkBatchSize;
        OverworldTile curTile = null;
        DrunkWandererRoadData data = null;
        for (int x = 0; x < pointsInSettlement.Count; x++)
        {
            cp = pointsInSettlement[x];
            worldPosition = cp * WorldChunkManager.ChunkBatchSize;
            if (worldPosition.x < Min.x)
            {
                Min.x = worldPosition.x;
            }
            if (worldPosition.x > Max.x)
            {
                Max.x = worldPosition.x;
            }

            if (worldPosition.y < Min.y)
            {
                Min.y = worldPosition.y;
            }
            if (worldPosition.y > Max.y)
            {
                Max.y = worldPosition.y;
            }

        }
        for (int x = 0; x < pointsInSettlement.Count; x++)
        {
            cp = pointsInSettlement[x];
            worldPosition = cp * WorldChunkManager.ChunkBatchSize;
            data = DrunkWandererRoadController.Instance.GetRoadData(cp, worldPosition);

            if (data != null && data.RoadsGenerated.Count>0)
            {
                for(int q = 0; q < data.RoadsGenerated.Count; q++)
                {
                    Vector2Int pointsInRange = GetIndexesForRoadInSegment(data.RoadsGenerated[q], worldPosition);
                    if (pointsInRange.x > -1 && pointsInRange.y > -1)
                    {
                        if (data.RoadsGenerated[q].Feature == OverworldFeature.MajorRoad)
                        {
                            settings.ManualHighwayPoints.Add(data.RoadsGenerated[q].path[pointsInRange.x]);
                            settings.ManualHighwayPoints.Add(data.RoadsGenerated[q].path[pointsInRange.y]);


                        }
                        else if (data.RoadsGenerated[q].Feature == OverworldFeature.MinorRoad)
                        {
                            settings.ManualAvenuePoints.Add(data.RoadsGenerated[q].path[pointsInRange.x]);
                            settings.ManualAvenuePoints.Add(data.RoadsGenerated[q].path[pointsInRange.y]);

                        }
                        else if (data.RoadsGenerated[q].Feature == OverworldFeature.Backroad)
                        {
                            settings.ManualRoadPoints.Add(data.RoadsGenerated[q].path[pointsInRange.x]);
                            settings.ManualRoadPoints.Add(data.RoadsGenerated[q].path[pointsInRange.y]);


                        }
                    }
                }
                curTile = OverworldGenerator.Instance.OverworldTiles[cp.x, cp.y];
               
                if (curTile.Features.Contains(OverworldFeature.River))
                {
                    settings.ManualRiverPoints.Add(worldPosition);
                }
            }
            Debug.LogError("Settlement: existing points " + settings.ManualRoadPoints.Count + "," + settings.ManualAvenuePoints.Count + "," + settings.ManualHighwayPoints.Count + " total " + data.RoadsGenerated.Count+" pos "+ worldPosition);

        }



        settings.GenerateHighwayStarts = true;
        //settings.StartingHighwayCount = 5;
       
        settings.RiverPoints = 0;
        settings.Center = Vector2.Lerp(Min, Max, .5f);
        settings.Size = Max - Min;
        Debug.LogError("Settlement Settings " + settings.Center + "," + settings.Size);
        settings.DistBetweenAvenues = 45;
        settings.DistBetweenRoads = 10;
        settings.MaxAvenuePasses = 22;
        settings.MaxRoadPasses = 22;
        settings.AvenueLength = 50;
        settings.RoadLength = 25;
        settings.HighwayLength = 75;
        settings.GenerateHighwayStarts = false;
        settings.RiverWidth = 7;
        settings.RiverSectionLength = 11;
        
        return settings;
    }

}
