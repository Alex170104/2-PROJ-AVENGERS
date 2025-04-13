using UnityEngine;
using UnityEngine.Tilemaps;

public class tilesType : MonoBehaviour
{
    private MapManager mapManager;
    
    private void Awake()
    {
        mapManager = FindObjectOfType<MapManager>();
    }
    public TileBase GetWaterTile(Vector3Int position)
    {
        TileBase tile = mapManager.waterTilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
    
    public TileBase GetGroundTile(Vector3Int position)
    {
        TileBase tile = mapManager.groundTilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
    
    public TileBase GetSurfaceTile(Vector3Int position)
    {
        TileBase tile = mapManager.surfaceTilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
}