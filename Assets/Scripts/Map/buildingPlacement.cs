using System;
using System.Collections;
using System.Collections.Generic;
using System.Resources;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using Worker;

public class buildingPlacement : MonoBehaviour
{
    [SerializeField] private GameObject buildingPrefab;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private RessourceManager _ressourceManager;
    [SerializeField] private icones _icones;
    [SerializeField] private WorkerJob workerJob;
    [SerializeField] private Tilemap surfaceBelow;
    [SerializeField] private Tilemap surface;
    [SerializeField] private Tilemap surfaceTop;
    [SerializeField] private Tilemap surfaceTop2;
    
    private infoTiles infoTiles;
    private int availableWood = 100;
    private int buildingCounter = 0;
    
    private Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>> buildingTypeActions;

    private void Start()
    {
        workerJob = FindObjectOfType<WorkerJob>();
        infoTiles = FindObjectOfType<infoTiles>();
        
        if (workerJob == null)
        {
            Debug.LogError("WorkerJob not found in the scene.");
        }
        if (infoTiles == null)
        {
            Debug.LogError("infoTiles not found in the scene.");
        }
        
        InvokeRepeating(nameof(CheckAndAssignWorkers), 0f, 1f);
    }

    private void Awake()
    {
        _ressourceManager = FindObjectOfType<RessourceManager>();
        _icones = FindObjectOfType<icones>();
        buildingManager = FindObjectOfType<BuildingManager>();
        buildingTypeActions = new Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>>
        
        
        {
            {
                BuildingType.MarketPlace,
                (grid, gridPosition, buildingData) => PlaceMarketPlace(gridPosition, buildingData.marketPlaceSprite)
            },
            {
                BuildingType.House,
                (grid, gridPosition, buildingData) => PlaceHouse(gridPosition, buildingData.houseSprite)
            },
            {
                BuildingType.WoodCutter,
                (grid, gridPosition, buildingData) => PlaceWoodCutter(gridPosition, buildingData.woodCutterSprite)
            },
            {
                BuildingType.FarmBerry,
                (grid, gridPosition, buildingData) => PlaceFarmBerry(gridPosition, buildingData.berryFarmSprite)
            },
            {
                BuildingType.StoneQuarry,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.stoneQuarrySprite)
            },
            {
                BuildingType.Inventory,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.inventorySprite)
            }
        };
    }
    
    
    private void addGameObject(Building buildingData, Tilemap grid, Vector3Int gridPosition)
    {
        if (buildingTypeActions.TryGetValue(buildingData.type, out var action))
        {
            action.Invoke(grid, gridPosition, buildingData);
        }
        else
        {
            Debug.LogError($"Building type '{buildingData.type}' is not supported!");
        }
    }
    
    
    public void PlaceBuilding(Vector3Int gridPosition, Building buildingData, Tilemap grid)
    {
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return;
        }
        
        for (int i = 0; i < buildingData.height; i++)
        {
            for (int j = 0; j < buildingData.width; j++)
            {
                Vector3Int positionTest = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
                if (!infoTiles.zoneAvaible(positionTest))
                {
                    Debug.LogError("Un élément occupe déjà cette zone !");
                    return;
                }
            }
        }
        
        grid.SetTile(gridPosition, null);
        Vector2 worldPosition = grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);

        newBuilding.name = $"{_icones.GetBuildingIcon(buildingData.name)}{buildingData.name}_{buildingCounter++}";

        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        if (instance != null)
        {
            instance.Init(buildingData, gridPosition);
            buildingManager.AddBuilding(instance);

            addGameObject(buildingData, grid, gridPosition);
            addTilemap(buildingData, grid, gridPosition, instance);
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
        }
    }
    
    private void CheckAndAssignWorkers()
    {
        foreach (var building in buildingManager.buildings)
        {
            if (building.building.type != BuildingType.House && building.building.type != BuildingType.Inventory)
            {
                int maxWorkers = workerJob.requiredWorker(building);
                if (building.assignedWorkers.Count < maxWorkers)
                {
                    workerJob.AssignWorkersToBuilding(building);
                }
            }
        }
    }

    private void addTilemap(Building buildingData, Tilemap grid, Vector3Int gridPosition, BuildingInstance instance)
    {
        if (buildingTypeActions.TryGetValue(buildingData.type, out var action))
        {
            action.Invoke(grid, gridPosition, buildingData); // Exécute l'action associée au type de bâtiment
            StartCoroutine(CompleteBuildingConstruction(instance));
        }
        else
        {
            Debug.LogError($"Building type '{buildingData.type}' is not supported!");
        }
    }
    
    
    private void PlaceMarketPlace(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length == 57)
        {
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 7, sprites[1]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[2]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[4]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[5]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[6]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 5, sprites[7]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 6, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 7, sprites[9]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[10]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[11]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[12]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[13]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[14]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 5, sprites[15]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 6, sprites[16]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 7, sprites[17]);
            
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[18]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[19]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[20]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[21]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[22]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 5, sprites[23]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 6, sprites[24]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 7, sprites[25]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[26]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[27]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[28]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[29]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 5, sprites[30]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 6, sprites[31]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 7, sprites[32]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[33]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[34]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[35]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[36]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[37]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 5, sprites[38]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 6, sprites[39]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[40]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[41]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[42]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 5, sprites[43]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 6, sprites[44]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 7, sprites[45]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[46]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[47]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 5, sprites[48]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 6, sprites[49]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 7, sprites[50]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[51]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[52]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[53]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[54]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 5, sprites[55]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 6, sprites[56]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO MarketPlace est différent de 57 !");
        }
    }
    

    private void PlaceHouse(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length == 19)
        {
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[1]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[2]);

            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[3]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[4]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[5]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[6]);

            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[7]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[8]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[9]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[10]);

            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[11]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[12]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[13]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[14]);

            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[16]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[17]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[18]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO House est différent de 19 !");
        }
    }
    
    
    private void PlaceWoodCutter(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length == 34)
        {
            surfaceTop2.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[1]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[2]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[4]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[5]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[6]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[7]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[9]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[10]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[11]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[12]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[13]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[14]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[15]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[16]);
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[17]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[18]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[19]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[20]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[21]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[22]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[23]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[24]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[25]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[26]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[27]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[28]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[29]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[30]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[31]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[32]);
            
            surfaceTop.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[33]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO Woodcutter est différent de 34 !");
        }
    }

    private void PlaceFarmBerry(Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length >= 0)
        {
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[0]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[1]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[2]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[3]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[4]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 2, sprites[5]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[6]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[7]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[8]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[9]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 2, sprites[10]);
            surfaceBelow.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[11]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 0, sprites[12]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 1, sprites[13]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 2, sprites[14]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 3, sprites[15]);
            surface.SetTile(gridPosition + Vector3Int.up * 4 + Vector3Int.right * 4, sprites[16]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 0, sprites[17]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 1, sprites[18]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 2, sprites[19]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 3, sprites[20]);
            surface.SetTile(gridPosition + Vector3Int.up * 3 + Vector3Int.right * 4, sprites[21]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 0, sprites[22]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 1, sprites[23]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 2, sprites[24]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 3, sprites[25]);
            surface.SetTile(gridPosition + Vector3Int.up * 2 + Vector3Int.right * 4, sprites[26]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 0, sprites[27]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 1, sprites[28]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 3, sprites[29]);
            surface.SetTile(gridPosition + Vector3Int.up * 1 + Vector3Int.right * 4, sprites[30]);
            
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 0, sprites[31]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 1, sprites[32]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 3, sprites[33]);
            surface.SetTile(gridPosition + Vector3Int.up * 0 + Vector3Int.right * 4, sprites[34]);
        }
        else {
            Debug.LogError("Le nombre de sprites du SO Woodcutter est différent de  !");
        }
    }
    
    
    private void AddTile(Tilemap grid, Vector3Int gridPosition, TileBase[] sprites)
    {
        if (sprites != null && sprites.Length > 0)
        {
            grid.SetTile(gridPosition, sprites[0]);
        }
    }
    

    private IEnumerator CompleteBuildingConstruction(BuildingInstance instance)
    {
        yield return new WaitForSeconds(5f);
        instance.isUnderConstruction = false;
    }
}
