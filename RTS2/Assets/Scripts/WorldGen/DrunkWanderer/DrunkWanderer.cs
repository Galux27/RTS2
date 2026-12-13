using System.Collections.Generic;
using System.Runtime;
using Unity.VisualScripting;
using UnityEngine;
public static class DrunkWanderer 
{
   
    public static int Width()
    {
        return WorldChunkManager.ChunkBatchSize * 16;
    }
    public static int Height()
    {
        return WorldChunkManager.ChunkBatchSize * 16;
    }

    public static Vector2Int GetDirectionToTarget(Vector2Int curPos,Vector2Int target,float startingDist)
    {
        Vector2Int retVal = new Vector2Int();

        if (curPos.x < target.x)
        {
            retVal.x = 1;
        }else if(curPos.x > target.x)
        {
            retVal.x = -1;
        }
        if (curPos.y < target.y)
        {
            retVal.y = 1;
        }
        else if (curPos.y > target.y)
        {
            retVal.y = -1;
        }
        int r = Random.Range(0, 100);
        if (r < 25)
        {
            retVal.x = Random.Range(-1, 1);
        }else if (r < 50)
        {
            retVal.y = Random.Range(-1, 1);
        }
        Vector2Int pos = curPos + retVal;
        if (pos.x < 0|| pos.x >= Width())
        {
            retVal.x = 0;
        }
        if (pos.y < 0 || pos.y >= Width())
        {
            retVal.y = 0;
        }
        return retVal;
    }
}

public class DrunkWandererResult
{
    public List<List<Vector2Int>> OriginalPositions;
    public DrunkWandererResult(int width,int height,List< List<Vector2Int>> TargetPositions,Vector2Int bottomCorner)
    {
        OriginalPositions = TargetPositions;
        BottomCorner = bottomCorner;
        Width = width;
        Height = height;
        Data = new DrunkWandererTile[width, height];
        Vector2Int Overworld=new Vector2Int();
        for(int x = 0; x < width; x++)
        {
            for (int y = 0; y < width; y++)
            {
                Overworld.x = bottomCorner.x + x;
                Overworld.y=bottomCorner.y + y;
                Overworld.x /= WorldChunkManager.ChunkBatchSize;
                Overworld.y/= WorldChunkManager.ChunkBatchSize;
                Data[x, y] = new DrunkWandererTile(Overworld);
            }
        }
        Targets = new List<DrunkWandererTarget>();
        Debug.Log("River Gen: Generating with points " + TargetPositions.Count);
        for(int x = 0; x < TargetPositions.Count; x++)
        {
            Targets.Add(new DrunkWandererTarget(TargetPositions[x]));
        }
        CalculateStartPosition();
        UpdateWanderers();
    }
    int Width, Height;
    public Vector2Int BottomCorner;
    public DrunkWandererTile[,] Data;
    public List<DrunkWandererTarget> Targets;


    public void DrawPoints()
    {
        Color c = new Color(Random.value, Random.value, Random.value, 1f);
        Vector3 pos = new Vector3Int();
        for (int x = 0; x < Height; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (Data[x, y].HasWater)
                {
                    pos.x = BottomCorner.x + x;
                    pos.y=BottomCorner.y + y;
                    Debug.DrawLine(pos, pos + Vector3.up, c,900);
                }
            }
        }
    }


    public void AddAdditionalDrunkWanderer(List<Vector2Int> positions)
    {
        DrunkWandererInstance instance = new DrunkWandererInstance(new DrunkWandererTarget(positions));
        int count = 0;
        List<Vector2Int> newCoords = new List<Vector2Int>();
        while (count < 1000 && instance.ReachedTarget() == false)
        {
            newCoords.Add(instance.Update());
            count++;
        }

        int size = 0;
        Vector2Int curCoords = new Vector2Int();
        int width = DrunkWanderer.Width();
        int height = DrunkWanderer.Height();
        bool[,] expandedData = new bool[width, height];

        for (int q = 0; q < newCoords.Count; q++)
        {
            curCoords = newCoords[q];
            size = FeatureRiver.CalculateRiverWidth(OverworldGenerator.Instance.GetOverworldTile(Data[curCoords.x, curCoords.y].OverworldCoords).RiverPoint);
            for (int x1 = curCoords.x - size/2; x1 < curCoords.x + size/2; x1++)
            {
                for (int y1 = curCoords.y - size/2; y1 < curCoords.y + size/2; y1++)
                {
                    if (x1 >= 0 && y1 >= 0 && x1 < width - 1 && y1 < height - 1)
                    {
                        expandedData[x1, y1] = true;
                    }
                }
            }
        }
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (expandedData[x, y])
                {
                    Data[x, y].HasWater = true;
                }
            }
        }
    }


    void CalculateStartPosition()
    {
      
        for (int x = 0; x < Targets.Count; x++)
        {
            wanderers.Add(new DrunkWandererInstance( Targets[x]));  
        }
    }



    protected List<DrunkWandererInstance> wanderers = new List<DrunkWandererInstance>();
    public virtual void ExpandData()
    {
        int width = DrunkWanderer.Width();
        int height = DrunkWanderer.Height();
        int dataWidth = Data.GetLength(0);
        int dataHeight = Data.GetLength(1);
        bool[,] expandedData = new bool[width, height];
        int count = 0;
        int size = 0;
        for (int x = 0; x < dataWidth; x++)
        {
            for (int y = 0; y < dataHeight; y++)
            {
                if (Data[x, y].HasWater)
                {
                    Debug.Log("River Width: drunk wanderer coords " + Data[x, y].OverworldCoords + " width " + FeatureRiver.CalculateRiverWidth(OverworldGenerator.Instance.GetOverworldTile(Data[x, y].OverworldCoords).RiverPoint) + " data" +
                        OverworldGenerator.Instance.GetOverworldTile(Data[x, y].OverworldCoords).RiverPoint);
                    size = FeatureRiver.CalculateRiverWidth(OverworldGenerator.Instance.GetOverworldTile(Data[x, y].OverworldCoords).RiverPoint)/2;
                    for (int x1 = x - size; x1 < x + size; x1++)
                    {
                        for (int y1 = y - size; y1 < y + size; y1++)
                        {
                            if (x1 >= 0 && y1 >= 0 && x1 <= width - 1 && y1 <= height - 1)
                            {
                                expandedData[x1, y1] = true;
                                count++;
                            }
                        }
                    }
                }
            }
        }
        for (int x = 0; x < dataWidth; x++)
        {
            for (int y = 0; y < dataHeight; y++)
            {
                if (expandedData[x, y])
                {
                    Data[x, y].SetHasWater(-1,true);
                }
            }
        }
        Debug.Log("River Gen: Points expanded " +count);

    }
  



    public virtual void UpdateWanderers()
    {
        int updateCount = 0;
        bool hasWanderersToUpdate = true;
        Vector2Int pos = new Vector2Int();

        while (hasWanderersToUpdate && updateCount < 2000)
        {
            hasWanderersToUpdate = false;
            for (int x = 0; x < wanderers.Count; x++)
            {
                pos = wanderers[x].currentPosition;
                if (Data[pos.x, pos.y].HasWater && Data[pos.x, pos.y].ID != x)
                {

                }
                else if (!wanderers[x].ReachedTarget())
                {
                    pos = wanderers[x].Update();
                    Data[pos.x, pos.y].SetHasWater(x, true);
                    hasWanderersToUpdate = true;
                }
              
            }
            updateCount++;
        }
        ExpandData();
    }
}

public class CoastlineDrunkWandererResult:DrunkWandererResult
{

    public CoastlineDrunkWandererResult(int width, int height, List<List<Vector2Int>> TargetPositions, Vector2Int bottomCorner):base(width,height,TargetPositions,bottomCorner)
    {
       
    }

    public override void UpdateWanderers()
    {
        int updateCount = 0;
        bool hasWanderersToUpdate = true;
        Vector2Int pos = new Vector2Int();


        while (hasWanderersToUpdate && updateCount < 2000)
        {
            hasWanderersToUpdate = false;
            for (int x = 0; x < wanderers.Count; x++)
            {
                pos = wanderers[x].currentPosition;
              if (!wanderers[x].ReachedTarget())
                {
                    pos = wanderers[x].Update();
                    Data[pos.x, pos.y].SetHasWater(x, true);
                    hasWanderersToUpdate = true;
                }

            }
            updateCount++;
        }
        ExpandData();
    }

    public override void ExpandData()
    {
        int width = DrunkWanderer.Width();
        int height = DrunkWanderer.Height();
        int dataWidth = Data.GetLength(0);
        int dataHeight = Data.GetLength(1);
        bool[,] expandedData = new bool[width, height];
        int count = 0;
        int size = 0;
        for (int x = 0; x < dataWidth; x++)
        {
            for (int y = 0; y < dataHeight; y++)
            {
                if (Data[x, y].HasWater)
                {
                    size = 3;
                    for (int x1 = x - size; x1 < x + size; x1++)
                    {
                        for (int y1 = y - size; y1 < y + size; y1++)
                        {
                            if (x1 >= 0 && y1 >= 0 && x1 <= width - 1 && y1 <= height - 1)
                            {
                                expandedData[x1, y1] = true;
                                count++;
                            }
                        }
                    }
                }
            }
        }
        for (int x = 0; x < dataWidth; x++)
        {
            for (int y = 0; y < dataHeight; y++)
            {
                if (expandedData[x, y])
                {
                    Data[x, y].SetHasWater(-1, true);
                }
            }
        }
        Debug.Log("Coast Gen: Points expanded " + count);

    }
}

public class DrunkWandererTile
{
    public Vector2Int OverworldCoords;
    public bool HasWater;
    public int ID;
    public void SetHasWater(int index, bool value)
    {
        ID = index;
        HasWater=value;
    }

    public DrunkWandererTile(Vector2Int overworld)
    {
        OverworldCoords = overworld;
    }

}
public class DrunkWandererTarget
{
    public List<Vector2Int> positions;
    public bool reached;

    public DrunkWandererTarget(List<Vector2Int> positions)
    {
        this.positions = positions;
    }

    public Vector2Int Position(int index)
    {
        return positions[Mathf.Clamp( index,0,positions.Count-1)];
    }
}

public class DrunkWandererInstance
{
    public Vector2Int currentPosition;
    DrunkWandererTarget targetPosition;
    int currentIndex = 0;
    float startingDist = 0f;
    public DrunkWandererInstance( DrunkWandererTarget target)
    {
        currentPosition = target.Position(0);
        targetPosition = target;
        startingDist=Vector2Int.Distance(currentPosition, targetPosition.Position(currentIndex+1));
    }

    public bool ReachedTarget()
    {
        return targetPosition.reached ;
    }

    public Vector2Int Update()
    {
        currentPosition += DrunkWanderer.GetDirectionToTarget(currentPosition, targetPosition.Position(currentIndex+1), startingDist);
        if (currentPosition == targetPosition.Position(currentIndex+1))
        {
            if (currentIndex < targetPosition.positions.Count-1)
            {
                currentIndex++;
                startingDist = Vector2Int.Distance(targetPosition.Position(currentIndex), targetPosition.Position(currentIndex+1));

            }
            else
            {
                targetPosition.reached = true;

            }
        }
        return currentPosition;
    }
}
