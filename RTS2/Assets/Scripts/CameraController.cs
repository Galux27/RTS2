using System.Collections;
using System.Collections.Generic;
using System.Timers;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    static CameraController instance;
    public static CameraController Instance
    {
        get
        {
            if (instance == null)
            {
                instance=FindObjectOfType<CameraController>(true);
            }
            return instance;
        }
    }
    public float HorizontalMoveSpeed = 5f, VerticalMoveSpeed = 5f, ZoomSpeed = 5f,AutoMoveSpeed=20f;

    const float ZoomInLimit = 5f, ZoomOutLimit = 15f;
    Camera GameCamera;


    public Camera GetCamera()
    {
        return GameCamera;
    }

    private void Awake()
    {
        GameCamera = GetComponent<Camera>();
    }

    public void SetCameraPosition(Vector2 position)
    {
        this.transform.position = new Vector3(position.x, position.y, -10);
    }

    public Vector2Int Batch, Chunk, Tile;

    void GetCoords()
    {
        WorldChunkManager.Instance.ConvertPositionToChunkAndLocalCoords(this.transform.position.x, this.transform.position.y, out Batch, out Chunk, out Tile);
    }
    public Vector2Int Coords=new Vector2Int();
    void Update()
    {
        GetCoords();
        if (isAutoMoving)
        {
            Vector3 dir = (autoMoveTarget - this.transform.position).normalized * AutoMoveSpeed * DeltaTimeWrapper.CameraDelta;
            dir.z = 0;

            if (Vector2.Distance(new Vector2(this.transform.position.x, this.transform.position.y), new Vector2(autoMoveTarget.x, autoMoveTarget.y)) < 1f)
            {
                isAutoMoving = false;
            }

           this.transform.position+=dir;
        }
        else
        {
            this.transform.position += new Vector3(GetHorizontalMovement() * HorizontalMoveSpeed * DeltaTimeWrapper.CameraDelta, GetVerticalMovement() * VerticalMoveSpeed * DeltaTimeWrapper.CameraDelta);
        }

        GameCamera.orthographicSize += GetScrollAdjustment();

        GameCamera.orthographicSize = Mathf.Clamp(GameCamera.orthographicSize, ZoomInLimit, ZoomOutLimit);

      
        this.transform.position = RoundPosition(this.transform.position);
        Coords.x = Mathf.RoundToInt(this.transform.position.x);
        Coords.y = Mathf.RoundToInt(this.transform.position.y);

    }

    const float increment = 1f / 64;
    Vector3 RoundPosition(Vector3 pos)
    {
        pos.x = (pos.x * increment) / increment;
        pos.y = (pos.y * increment) / increment;
        pos.z = (pos.z * increment) / increment;

        return pos;
    }
    public float GetCameraZoom()
    {
        return GameCamera.orthographicSize;
    }

    public void SetCameraZoom(float val)
    {
        GameCamera.orthographicSize= val;
    }

    float GetScrollAdjustment()
    {
        return Input.mouseScrollDelta.y * -ZoomSpeed * DeltaTimeWrapper.CameraDelta;
    }

    bool isAutoMoving = false;
    public Vector3 autoMoveTarget= Vector3.zero;
    public void SetToAutoMove(Vector3 target)
    {
        autoMoveTarget = target;
        isAutoMoving = true;
    }

    float GetVerticalMovement()
    {
        float retVal = 0f;
        if (InputController.Instance.IsHoldingUp())
        {
            retVal += 1f;
            isAutoMoving = false;
        }

        if (InputController.Instance.IsHoldingDown())
        {
            retVal -= 1f;
            isAutoMoving = false;

        }

        

        return retVal;
    }

    float GetHorizontalMovement()
    {
        float retVal = 0f;
        if (InputController.Instance.IsHoldingRight())
        {
            retVal += 1f;
            isAutoMoving = false;

        }

        if (InputController.Instance.IsHoldingLeft())
        {
            retVal -= 1f;
            isAutoMoving = false;

        }
       
        return retVal;
    }
}
