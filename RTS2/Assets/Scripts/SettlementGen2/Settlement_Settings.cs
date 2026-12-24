using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
public class Settlement_Settings
{



    public int StartingHighwayCount,StartingAvenueCount,StartingRoadCount;
    public float DistBetweenHighways,DistBetweenAvenues,DistBetweenRoads,MinAvenueLengthForRoad;
    public bool GenerateHighwayStarts;
    public Vector2 Center, Size;
    public float HighwayDirOffsetScale,RiverBendScale;
    public int MaxAvenuePasses,MaxRoadPasses;
    public float HighwayLength, AvenueLength,RoadLength;

    public int RiverPoints, RiverWidth,RiverSectionLength;

    public List<Vector2Int> ManualHighwayPoints=new List<Vector2Int>(),
        ManualAvenuePoints = new List<Vector2Int>(),
        ManualRoadPoints = new List<Vector2Int>(),
        ManualRiverPoints = new List<Vector2Int>();
}
