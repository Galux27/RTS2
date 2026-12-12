using UnityEngine;

public static class Extensions
{
    public static Vector2Int Vector2ToInt(this Vector2 val) 
    {
        return new Vector2Int(Mathf.RoundToInt(val.x),Mathf.RoundToInt(val.y));
    }
}
