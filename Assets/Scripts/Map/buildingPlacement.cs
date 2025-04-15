using System;
using System.Collections;
using System.Collections.Generic;
using System.Resources;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

public class buildingPlacement : MonoBehaviour
{
    [SerializeField] private GameObject buildingPrefab;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private RessourceManager _ressourceManager;
    [SerializeField] private tilesType tilesType;
    [SerializeField] private placementNaturalElement placementNaturalElement;
    [SerializeField] private icones _icones;
    private infoTiles infoTiles;
    
    private Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>> buildingTypeActions;

    private int availableWood = 100;
    private int buildingCounter = 0;


    private void Awake()
    {

        _ressourceManager = FindObjectOfType<RessourceManager>();
        _icones = FindObjectOfType<icones>();
        buildingManager = FindObjectOfType<BuildingManager>();
        InitializeResources();
        buildingTypeActions = new Dictionary<BuildingType, Action<Tilemap, Vector3Int, Building>>
        {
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

    private void InitializeResources()
    {
        if (buildingManager == null)
        {
            buildingManager = gameObject.AddComponent<BuildingManager>();
        }

        buildingManager.StartGeneratingResources();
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
        
        // Check if the required resources are available
        if (!HasRequiredResources(buildingData))
        {
            Debug.LogError("❌ Pas assez de ressources pour placer ce bâtiment !");
            return;
        }
        
        grid.SetTile(gridPosition, null);
        Vector2 worldPosition = grid.CellToWorld(gridPosition);
        GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);

        newBuilding.name = $"{_icones.GetBuildingIcon(buildingData.name)}{buildingData.name}_{buildingCounter++}";

        BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
        if (instance != null)
        {
            instance.Init(buildingData, gridPosition);
            buildingManager.AddBuilding(instance);

            addGameObject(buildingData, grid, gridPosition);
            addTilemap(buildingData, grid, gridPosition, instance);

            InitializeResources();
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
        }
    }



    public bool isPlacable(Vector3Int gridPosition, Building buildingData, Tilemap grid)
    {
        if (buildingPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'buildingPrefab' !");
            return false;
        }
        if (IsBuildingAtPosition(gridPosition))
        {
            Debug.LogError("Un bâtiment existe déjà à cette position !");
            return false;
        }
        if (!HasRequiredResources(buildingData))
        {
            Debug.LogError("❌ Pas assez de ressources pour placer ce bâtiment !");
            return false;
        }

        return true;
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
