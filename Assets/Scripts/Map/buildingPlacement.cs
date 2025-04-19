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
                BuildingType.Campfire,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.campfireSprite)
            },
            {
                BuildingType.MarketPlace,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.marketPlaceSprite)
            },
            {
                BuildingType.WoodCutter,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.woodCutterSprite)
            },
            {
                BuildingType.StoneQuarry,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.stoneQuarrySprite)
            },
            {
                BuildingType.Inventory,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.inventorySprite)
            },
            {
                BuildingType.House,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.houseSprite)
            },
            {
                BuildingType.FarmBerry,
                (grid, gridPosition, buildingData) => AddTile(grid, gridPosition, buildingData.berryFarmSprite)
            }
        };
    }
    
    
    private void addGameObject(Building buildingData, Tilemap grid, Vector3Int gridPosition)
    {
        if (buildingTypeActions.TryGetValue(buildingData.Type, out var action))
        {
            action.Invoke(grid, gridPosition, buildingData);
        }
        else
        {
            Debug.LogError($"Building type '{buildingData.Type}' is not supported!");
        }
    }
    
    
    public void PlaceBuilding(Vector3Int gridPosition, Building buildingData, Tilemap grid)
    {
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return;
        }
        if (infoTiles.GetBuildingInstanceAtPosition(gridPosition))
        {
            Debug.LogError("Un bâtiment existe déjà à cette position !");
            return;
        }
        if (infoTiles.GetNaturalElementAtPosition(gridPosition))
        {
            Debug.LogError("Un élément naturel existe déjà à cette position !");
            return;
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
            if (building.building.Type != BuildingType.House && building.building.Type != BuildingType.Inventory)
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
        if (buildingTypeActions.TryGetValue(buildingData.Type, out var action))
        {
            action.Invoke(grid, gridPosition, buildingData); // Exécute l'action associée au type de bâtiment
            StartCoroutine(CompleteBuildingConstruction(instance));
        }
        else
        {
            Debug.LogError($"Building type '{buildingData.Type}' is not supported!");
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
