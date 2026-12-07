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

    public RawImage MapImage;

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
    }

    void CalculateTileHoveringOver()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(MapImage.rectTransform, Input.mousePosition, null, out mousePos);
        mousePos += MapImage.rectTransform.sizeDelta / 2;
        overworldCoords.x = Mathf.FloorToInt(Mathf.Clamp( Mathf.Lerp(0, OverworldGenerator.Instance.OverworldWidth, Mathf.InverseLerp(0, MapImage.rectTransform.sizeDelta.x, mousePos.x)),0,OverworldGenerator.Instance.OverworldWidth));
        overworldCoords.y = Mathf.FloorToInt(Mathf.Clamp(Mathf.Lerp(0, OverworldGenerator.Instance.OverworldHeight, Mathf.InverseLerp(0, MapImage.rectTransform.sizeDelta.y, mousePos.y)), 0, OverworldGenerator.Instance.OverworldHeight));

        Debug.Log("Mouse Position over map " + mousePos + "/" + MapImage.rectTransform.sizeDelta+"<"+overworldCoords);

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
        MaxPosition.x = ((ImageSize * CurZoomVal) - ImageSize)/2;
        MaxPosition.y = MaxPosition.x;
        MinPosition.x = MaxPosition.x * -1;
        MinPosition.y = MaxPosition.y * -1;

        if (Input.GetMouseButton(2))
        {
            Vector2 MouseMoveDelta = Input.mousePositionDelta.normalized;
            CurrentPosition += (MouseMoveDelta * MapScrollSpeed*DeltaTimeWrapper.CameraDelta);
           
        }
        CurrentPosition.x = Mathf.Clamp(CurrentPosition.x, MinPosition.x, MaxPosition.x);
        CurrentPosition.y = Mathf.Clamp(CurrentPosition.y, MinPosition.y, MaxPosition.y);
        MapImage.rectTransform.SetLocalPositionAndRotation(CurrentPosition, Quaternion.identity);

        Debug.Log("map move pos " +MinPosition+"<"+MaxPosition+" cur " +CurrentPosition);


    }

}
