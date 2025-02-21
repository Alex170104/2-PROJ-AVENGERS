using System;
using System.Collections;
using System.Collections.Generic;
using Imports.Scripts;
using Imports.Scripts.PRODUCTION_Buildings;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;


public class MapManager : MonoBehaviour
{

    [SerializeField] public Tilemap grid;

    private Building building;
    private Building selectedBuildingData;
    private BuildingManager buildingManager;
    private BuildingInstance buildingInstance;
    [SerializeField] private RessourceManager ressourceManager;
    
    private bool editMod; 
    [SerializeField] private informationsTiles informationFromTiles;
    
    public GameObject buildingPrefab;
    
    [SerializeField] private Building woodCutterData;
    [SerializeField] private Building stoneQuarryData;
    [SerializeField] private Building inventoryData;
    [SerializeField] private Building houseData;
    
    private int buildingCounter = 0;

    //Permet de créer le GO qui va contenir les buildings 
    private void Start()
    {
        InitializeResources();
    }
    private void InitializeResources()
    {
        if (buildingManager == null)
        {
            buildingManager = gameObject.AddComponent<BuildingManager>();
        }
        buildingManager.StartGeneratingResources();
    }

    
    //Premièrement récupére une touche du clavier pour choisir le type de bâtiment à placer
    // Ensuite lorsque l'utilisateur clique sur la map, on récupère la position de la souris et on place le bâtiment
    private void Update() {
        informationFromTiles.displayRessources(ressourceManager.getTotalWood(), ressourceManager.getTotalStone(), ressourceManager.getTotalWoodStorage(), ressourceManager.getTotalStoneStore());

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedBuildingData = woodCutterData;
            editMod = true;
            Debug.Log("🔨 Mode placement: WoodCutter");
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedBuildingData = stoneQuarryData;
            editMod = true;
            Debug.Log("🪨 Mode placement: StoneQuarry");
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectedBuildingData = inventoryData;
            editMod = true;
            Debug.Log("📦 Mode placement: Inventory");
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            selectedBuildingData = houseData;
            editMod = true;
            Debug.Log("🏠 Mode placement: House");
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            editMod = false;
            Debug.Log("🚫 Mode Information");
        }

        if (!editMod && Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = grid.WorldToCell(mousePos);

            BuildingInstance buildingInstance = GetBuildingInstanceAtPosition(gridPos);
            if (buildingInstance != null)
            {
                informationFromTiles.displayInformations(buildingInstance.name, buildingInstance.building.description, buildingInstance.building.woodPerSecond, buildingInstance.stoneStorage, buildingInstance.building.Type.ToString());
            }
            else
            {
                Debug.Log("Aucun bâtiment sélectionné !");
            }
        }

        if (editMod && Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = grid.WorldToCell(mousePos);
            
            if (selectedBuildingData.Type == BuildingType.Inventory || ressourceManager.getNbInventory() > 0)
            {
                PlaceBuilding(gridPos, selectedBuildingData);
            }else { Debug.Log("Vous devriez placé d'abord un inventaire avant de placere un batiment"); }
            
        }
    }
    
    private BuildingInstance GetBuildingInstanceAtPosition(Vector3Int position)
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
    
    
    
    
    
    public void PlaceBuilding(Vector3Int gridPosition, Building buildingData)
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

    grid.SetTile(gridPosition, null);

    Vector2 worldPosition = grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
    GameObject newBuilding = Instantiate(buildingPrefab, worldPosition, Quaternion.identity);

    newBuilding.name = $"{GetBuildingIcon(buildingData.name)}{buildingData.name}_{buildingCounter++}";

    BuildingInstance instance = newBuilding.GetComponent<BuildingInstance>();
    if (instance != null)
    {
        Debug.Log("🏗️ Placement du bâtiment... with sprite: " + buildingData.houseSprite);
        instance.Init(buildingData, gridPosition);
        buildingManager.AddBuilding(instance);
        InitializeResources();

        // Ajoutez le GameObject à la liste dans RessourceManager
        switch (buildingData.Type)
        {
            case BuildingType.WoodCutter:
                if (ressourceManager != null)
                {
                    Array.Resize(ref ressourceManager.woodCutter, ressourceManager.woodCutter.Length + 1);
                    ressourceManager.woodCutter[ressourceManager.woodCutter.Length - 1] = newBuilding;
                }
                break;
            case BuildingType.StoneQuarry:
                if (ressourceManager != null)
                {
                    Array.Resize(ref ressourceManager.stoneQuarry, ressourceManager.stoneQuarry.Length + 1);
                    ressourceManager.stoneQuarry[ressourceManager.stoneQuarry.Length - 1] = newBuilding;
                }
                break;
            case BuildingType.Inventory:
                if (ressourceManager != null)
                {
                    Array.Resize(ref ressourceManager.inventory, ressourceManager.inventory.Length + 1);
                    ressourceManager.inventory[ressourceManager.inventory.Length - 1] = newBuilding;
                }
                break;
            case BuildingType.House:
                if (ressourceManager != null)
                {
                    Array.Resize(ref ressourceManager.house, ressourceManager.house.Length + 1);
                    ressourceManager.house[ressourceManager.house.Length - 1] = newBuilding;
                }
                break;
        }
        // Ajoute à la tilemap le sprite du bâtiment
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
        }
    }
    else
    {
        Debug.LogError("Le prefab n'a pas de composant BuildingInstance !");
    }
}
    
    private string GetBuildingIcon(string buildingName)
    {
        switch (buildingName)
        {
            case "WoodCutter":
                return "🔨 ";
            case "StoneQuarry":
                return "🪨 ";
            case "Inventory":
                return "📦 ";
            case "House":
                return "🏠 ";
            default:
                return string.Empty;
        }
    }

}