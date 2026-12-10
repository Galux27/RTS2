using System.Text.RegularExpressions;
using UnityEngine;

public class LargeWaterBody : OverworldFeatureToWorldConverter
{
    public OverworldFeature myFeature;
    public string Key;
    public int width;
    public LargeWaterBody(OverworldFeature toapply, string key, int width)
    {
        myFeature = toapply;
        Key = key;
        this.width = width;
    }
    public override void GenerateFeature(WorldChunkBatch toGenerateIn)
    {
        DrunkWandererResult result = DrunkWandererController.Instance.GetCoastlineData(toGenerateIn);
        Vector2Int offset = toGenerateIn.coords - result.BottomCorner;
        Vector3 pos = new Vector3();
        int tileUpdateCount = 0;
        uint CachedTiled = WorldRenderer.Instance.WorldTilesManager.GetTileID("Tiled");
        string coastTile = "Tiled";
        for (int x = 0; x < WorldChunkManager.ChunkBatchSize; x++)
        {
            for (int y = 0; y < WorldChunkManager.ChunkBatchSize; y++)
            {
                pos.x = x + toGenerateIn.coords.x;
                pos.y = y + toGenerateIn.coords.y;
                if (result.Data[x + offset.x, y + offset.y].HasWater)
                {
                    tileUpdateCount += SetTileHasCoast(pos, coastTile, CachedTiled);


                }
                else
                {

                    SetTileHasWater(pos);
                }
            }

        }
        Debug.Log("Coast Gen: tiles updated in " + toGenerateIn.coords + " " + tileUpdateCount);

        toGenerateIn.RefreshGroundTiles();

    }

    public override OverworldFeature GetFeatureIGenerate()
    {
        return OverworldFeature.LargeWaterBody;
    }
    Vector2Int batch, chunk, tile;

    int SetTileHasWater(Vector3 pos)
    {
        try
        {
            WorldChunkManager.Instance.ConvertPositionToChunkAndLocalCoords(pos.x, pos.y, out batch, out chunk, out tile);
            WorldChunkManager.Instance.ChunkBatches[batch].Chunks[chunk.x, chunk.y].ChunkTiles[tile.x, tile.y].UpdateWaterLevel(10);
            return 1;

        }
        catch
        {
            Debug.LogError("River Gen: error setting tile at " + pos + " result " + batch + "," + chunk + "," + tile);
            return 0;
        }
    }

    int SetTileHasCoast(Vector3 pos,string tileType,uint ID)
    {

        try
        {
            WorldChunkManager.Instance.ConvertPositionToChunkAndLocalCoords(pos.x, pos.y, out batch, out chunk, out tile);
            WorldChunkManager.Instance.ChunkBatches[batch].Chunks[chunk.x, chunk.y].ChunkTiles[tile.x, tile.y].UpdateTileType(tileType,ID);
            return 1;

        }
        catch
        {
            Debug.LogError("River Gen: error setting tile at " + pos + " result " + batch + "," + chunk + "," + tile);
            return 0;
        }
    }
}
