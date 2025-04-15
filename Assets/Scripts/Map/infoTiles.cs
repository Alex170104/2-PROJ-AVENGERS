using Scripts;
using UnityEngine;
using UnityEngine.Tilemaps;

public class infoTiles : MonoBehaviour
{
    private MapManager mapManager;
    private BuildingManager buildingManager;
    //private NaturalElementManager naturalElementManager;
    
    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
        // naturalElementManager = FindObjectOfType<NaturalElementManager>();
        // if (buildingManager == null)
        // {
        //     Debug.LogError("BuildingManager not found in the scene.");
        // }
        // if (naturalElementManager == null)
        // {
        //     Debug.LogError("NaturalElementManager not found in the scene.");
        // }
    }
    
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
    
    
    public BuildingInstance GetBuildingInstanceAtPosition(Vector3Int position)
    {
        foreach (var building in buildingManager.buildings)
        {
            if (building.position == position)
            {
                return building;
            }
        }
        return null;
    }
    
    public NaturalElementInstance GetNaturalElementAtPosition(Vector3Int position)
    {
        // foreach (var element in naturalElementManager.naturalElements)
        // {
        //     if (element.position == position)
        //     {
        //         return element;
        //     }
        // }
        return null;
    }
}