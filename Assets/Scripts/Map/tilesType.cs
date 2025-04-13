using UnityEngine;
using UnityEngine.Tilemaps;

public class tilesType : MonoBehaviour
{
    private MapManager mapManager;
    public TileBase getWaterTile(Vector3Int position)
    {
        TileBase tile = mapManager.waterTilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
    
    public TileBase getGroundTile(Vector3Int position)
    {
        TileBase tile = mapManager.groundTilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
}