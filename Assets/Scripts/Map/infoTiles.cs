using Scripts;
using UnityEngine;
using UnityEngine.Tilemaps;

public class infoTiles : MonoBehaviour
{
    private MapManager mapManager;
    private BuildingManager buildingManager;
    private NaturalElementManager naturalElementManager;
    
    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        if (buildingManager == null)
        {
            Debug.LogError("BuildingManager not found in the scene.");
        }
        if (naturalElementManager == null)
        {
            Debug.LogError("NaturalElementManager not found in the scene.");
        }
    }
    
    private void Awake()
    {
        mapManager = FindObjectOfType<MapManager>();
        buildingManager = FindObjectOfType<BuildingManager>();
        naturalElementManager = FindObjectOfType<NaturalElementManager>();

        if (buildingManager == null)
            Debug.LogError("BuildingManager not found in the scene.");
        if (naturalElementManager == null)
            Debug.LogError("NaturalElementManager not found in the scene.");
        if (mapManager == null)
            Debug.LogError("MapManager not found in the scene.");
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
    
    public TileBase GetFalaiseTile(Vector3Int position)
    {
        TileBase tile = mapManager.falaiseTilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
    
    public TileBase GetInterditeTile(Vector3Int position)
    {
        TileBase tile = mapManager.interditeTilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
    
    public TileBase GetInterditeHauteur2Tile(Vector3Int position)
    {
        TileBase tile = mapManager.interditeHauteur2Tilemap.GetTile(position);
        if (tile != null)
        {
            return tile;
        }
        return null;
    }
    
    public bool AvailableZone(Vector3Int position, bool verifNaturalElement = true)
    {
        // Doit être sur du sol acceptable
        if (GetWaterTile(position) != null) return false;
        if (GetInterditeTile(position) != null) return false;
        if (GetInterditeHauteur2Tile(position) != null) return false;
        if (GetBuildingInstanceAtPosition(position)) return false;
        if (verifNaturalElement && GetNaturalElementAtPosition(position)) return false;
    
        // Et doit avoir une tile de sol sous lui
        if (GetGroundTile(position) == null) return false;

        return true;
    }
    
    
    public BuildingInstance GetBuildingInstanceAtPosition(Vector3Int position)
    {
        foreach (var building in buildingManager.buildings)
        {
            if (building.positions.Contains(position))
            {
                return building;
            }
        }
        return null;
    }
    
    
    
    public NaturalElementInstance GetNaturalElementAtPosition(Vector3Int position)
    {
        foreach (var element in naturalElementManager.naturalElements)
        {
            if (element.positions.Contains(position))
            {
                return element;
            }
        }
        return null;
    }
}