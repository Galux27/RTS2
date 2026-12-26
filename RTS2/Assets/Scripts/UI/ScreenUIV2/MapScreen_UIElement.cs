using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapScreen_UIElement : BaseUIElement
{
    static MapScreen_UIElement instance;
    public static MapScreen_UIElement Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<MapScreen_UIElement>(true); 
            }
            return instance;
        }
    }

    Vector2 MinWorld, MaxWorld;
    private void Start()
    {
        MinWorld = Vector2.zero;
        MaxWorld = new Vector2(OverworldGenerator.Instance.OverworldWidth * WorldChunkManager.ChunkBatchSize + WorldChunkManager.ChunkBatchSize, OverworldGenerator.Instance.OverworldHeight * WorldChunkManager.ChunkBatchSize + WorldChunkManager.ChunkBatchSize);
    }

    public RawImage MapImage;
    public Image PositionIcon;

    public void SetMapImage(Texture2D mapImage)
    {
        MapImage.texture= mapImage;
    }
    Vector2 mousePos;
    Vector2Int overworldCoords = new Vector2Int();
    public OverworldTile TileHoveringOver;
    private void Update()
    {
        CalculateZoomChange();
        CalculateMapPosition();
        CalculateTileHoveringOver();
        CheckForChangePosition();
        SetIconScale();
        DrawCurrentCameraPosition();
    }

    void CalculateTileHoveringOver()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(MapImage.rectTransform, Input.mousePosition, null, out mousePos);
        mousePos += MapImage.rectTransform.sizeDelta / 2;
        overworldCoords.x = Mathf.FloorToInt(Mathf.Clamp( Mathf.Lerp(0, OverworldGenerator.Instance.OverworldWidth-1, Mathf.InverseLerp(0, MapImage.rectTransform.sizeDelta.x, mousePos.x)),0,OverworldGenerator.Instance.OverworldWidth));
        overworldCoords.y = Mathf.FloorToInt(Mathf.Clamp(Mathf.Lerp(0, OverworldGenerator.Instance.OverworldHeight-1, Mathf.InverseLerp(0, MapImage.rectTransform.sizeDelta.y, mousePos.y)), 0, OverworldGenerator.Instance.OverworldHeight));


        TileHoveringOver = OverworldGenerator.Instance.OverworldTiles[ overworldCoords.x, overworldCoords.y];
    }
    const float MinZoomVal = 1f, MaxZoomVal = 10f, ZoomSpeed = 5f;
   [SerializeField] float CurZoomVal = 1f;
    Vector3 curScale=new Vector3();
    void CalculateZoomChange()
    {
        CurZoomVal += Input.mouseScrollDelta.y * DeltaTimeWrapper.CameraDelta*ZoomSpeed;
        CurZoomVal = Mathf.Clamp(CurZoomVal, MinZoomVal, MaxZoomVal);
        curScale.x = CurZoomVal;
        curScale.y = CurZoomVal;
        MapImage.rectTransform.localScale = curScale;
    }
    Vector2 MinPosition = new Vector2();
    Vector2 MaxPosition = new Vector2();
    Vector2 CurrentPosition = new Vector2();
    float ImageSize,MapScrollSpeed=1000f;
    void CalculateMapPosition()
    {
        ImageSize = MapImage.rectTransform.sizeDelta.x;
        MaxPosition.x = ((ImageSize * CurZoomVal) - ImageSize) / 2;
        MaxPosition.y = MaxPosition.x;
        MinPosition.x = MaxPosition.x * -1;
        MinPosition.y = MaxPosition.y * -1;

        if (Input.GetMouseButton(2))
        {
            Vector2 MouseMoveDelta = Input.mousePositionDelta.normalized;
            CurrentPosition += (MouseMoveDelta * MapScrollSpeed * DeltaTimeWrapper.CameraDelta);

        }
        CurrentPosition.x = Mathf.Clamp(CurrentPosition.x, MinPosition.x, MaxPosition.x);
        CurrentPosition.y = Mathf.Clamp(CurrentPosition.y, MinPosition.y, MaxPosition.y);
        MapImage.rectTransform.SetLocalPositionAndRotation(CurrentPosition, Quaternion.identity);
    }
    public void CheckForChangePosition()
    {
        if (Input.GetMouseButtonUp(0))
        {
            Vector2Int pos = OverworldGenerator.Instance.ConvertOverworldCoordsToWorldCoordsTo(overworldCoords);
            CameraController.Instance.SetCameraPosition(pos);
        }
    }
    Vector2Int Overworld=new Vector2Int();
    Vector2 Lerp = new Vector2();
    Vector2 ConvertWorldCoordToWorldmapCoord(Vector2 pos)
    {
        Lerp.x = Mathf.InverseLerp(MinWorld.x, MaxWorld.x, pos.x);
        Lerp.y = Mathf.InverseLerp(MinWorld.y, MaxWorld.y, pos.y);
        Overworld.x =(int) Mathf.Lerp(0, OverworldGenerator.Instance.OverworldWidth, Lerp.x);
        Overworld.y = (int)Mathf.Lerp(0, OverworldGenerator.Instance.OverworldHeight, Lerp.y);
        return Lerp;

    }

    const float MinIconScale = .2f, MaxIconScale = .75f;
    Vector3 IconScale ;
    public void SetIconScale()
    {
        IconScale = Vector3.one * Mathf.Lerp(MinIconScale, MaxIconScale, Mathf.InverseLerp(MaxZoomVal, MinZoomVal, CurZoomVal));
    }


    public void DrawCurrentCameraPosition()
    {
        Vector2 pos =ConvertWorldCoordToWorldmapCoord( CameraController.Instance.transform.position);
        Vector3 finalPos = new Vector3((pos.x*MapImage.rectTransform.sizeDelta.x)-(MapImage.rectTransform.sizeDelta.x/2), (pos.y * MapImage.rectTransform.sizeDelta.y) - (MapImage.rectTransform.sizeDelta.y / 2));
        PositionIcon.rectTransform.SetLocalPositionAndRotation(finalPos, Quaternion.identity);
        PositionIcon.rectTransform.localScale =  IconScale;
    }
}
