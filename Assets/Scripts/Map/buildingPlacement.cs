using System;
using System.Collections;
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
    [SerializeField] private tilesType tilesType;
    [SerializeField] private icones _icones;
    [SerializeField] private WorkerJob workerJob;
    
    private int availableWood = 100;
    private int buildingCounter = 0;

    private void Start()
    {
        if (workerJob == null)
        {
            workerJob = FindObjectOfType<WorkerJob>();
        }
    }

    private void Awake()
    {
        _ressourceManager = FindObjectOfType<RessourceManager>();
        _icones = FindObjectOfType<icones>();
        buildingManager = FindObjectOfType<BuildingManager>();
        // InitializeResources();
    }
    //
    // private void InitializeResources()
    // {
    //     if (buildingManager == null)
    //     {
    //         buildingManager = gameObject.AddComponent<BuildingManager>();
    //     }
    //     buildingManager.StartGeneratingResources();
    // }
    
    public void PlaceBuilding(Vector3Int gridPosition, Building buildingData, Tilemap grid)
    {
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return;
        }
        
        if (IsBuildingAtPosition(gridPosition))
        {
            Debug.LogError("Un bâtiment existe déjà à cette position !");
            return;
        }
        
        // Check if the required resources are available
        if (!HasRequiredResources(buildingData))
        {
            Debug.LogError("❌ Pas assez de ressources pour placer ce bâtiment !");
            return;
        }

        // Check if there is enough population to place the building
        // var checkPopulation = buildingManager.CheckPopulation();
        grid.SetTile(gridPosition, null);
        Vector2 worldPosition = grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);

        newBuilding.name = $"{_icones.GetBuildingIcon(buildingData.name)}{buildingData.name}_{buildingCounter++}";

        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        if (instance != null)
        {
            instance.Init(buildingData, gridPosition);
            buildingManager.AddBuilding(instance);
            addGameObject(buildingData, newBuilding);
            addTilemap(buildingData, grid, gridPosition, instance);
            workerJob.AssignWorkersToBuilding(instance);
            
            // InitializeResources();
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
        }
    }

    private void addGameObject(Building buildingData, GameObject newBuilding)
    {
        switch (buildingData.Type)
        {
            case BuildingType.WoodCutter:
                if (_ressourceManager != null)
                {
                    Array.Resize(ref _ressourceManager.woodCuttersList, _ressourceManager.woodCuttersList.Length + 1);
                    _ressourceManager.woodCuttersList[_ressourceManager.woodCuttersList.Length - 1] = newBuilding;
                }

                break;
            case BuildingType.StoneQuarry:
                if (_ressourceManager != null)
                {
                    Array.Resize(ref _ressourceManager.stoneQuarriesList, _ressourceManager.stoneQuarriesList.Length + 1);
                    _ressourceManager.stoneQuarriesList[_ressourceManager.stoneQuarriesList.Length - 1] = newBuilding;
                }

                break;
            case BuildingType.Inventory:
                if (_ressourceManager != null)
                {
                    Array.Resize(ref _ressourceManager.inventoriesList, _ressourceManager.inventoriesList.Length + 1);
                    _ressourceManager.inventoriesList[_ressourceManager.inventoriesList.Length - 1] = newBuilding;
                }

                break;
            case BuildingType.House:
                if (_ressourceManager != null)
                {
                    Array.Resize(ref _ressourceManager.housesList, _ressourceManager.housesList.Length + 1);
                    _ressourceManager.housesList[_ressourceManager.housesList.Length - 1] = newBuilding;

                }
                break;
        }
    }

    private void addTilemap(Building buildingData, Tilemap grid, Vector3Int gridPosition, BuildingInstance instance)
        {
            
            switch (buildingData.Type)
            {
                case BuildingType.WoodCutter:
                    if (buildingData.woodCutterSprite != null && buildingData.woodCutterSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.woodCutterSprite[0]);
                    }
                    break;
                case BuildingType.StoneQuarry:
                    if (buildingData.stoneQuarrySprite != null && buildingData.stoneQuarrySprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.stoneQuarrySprite[0]);
                    }
                    break;
                case BuildingType.Inventory:
                    if (buildingData.inventorySprite != null && buildingData.inventorySprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.inventorySprite[0]);
                    }
                    break;
                case BuildingType.House:
                    if (buildingData.houseSprite != null && buildingData.houseSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.houseSprite[0]);
                    }
                    break;
                case BuildingType.FarmBerry:
                    if (buildingData.berryFarmSprite != null && buildingData.berryFarmSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.berryFarmSprite[0]);
                    }
                    break;
                case BuildingType.Campfire:
                    if (buildingData.campfireSprite != null && buildingData.campfireSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, buildingData.campfireSprite[0]);
                    }
                    break;
            }
            StartCoroutine(CompleteBuildingConstruction(instance));
        }


     private bool HasRequiredResources(Building buildingData)
    {
        // switch (buildingData.Type)
        // {
        //     case BuildingType.WoodCutter:
        //         return availableWood >= buildingData.requiredWood;
        //     case BuildingType.House:
        //         return availableWood >= buildingData.requiredWood;
        //     default:
                return true;
        // }
    }


    private IEnumerator CompleteBuildingConstruction(BuildingInstance instance)
    {
        yield return new WaitForSeconds(5f);
        instance.isUnderConstruction = false;
    }


    private bool IsBuildingAtPosition(Vector3Int position)
    {
        foreach (var building in buildingManager.buildings)
        {
            if (building.position == position)
            {
                return true;
            }
        }
        return false;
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
    
    
    
}
