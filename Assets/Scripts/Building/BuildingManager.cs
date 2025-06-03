using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.Population;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;
    
public class BuildingManager : MonoBehaviour
{
    private MapManager mapManager;
    public List<BuildingInstance> buildings = new List<BuildingInstance>();
    private BuildingInstance inventoryBuildingInstance;
    private Building building;
    public RessourceManager resourceManager;
    private PopulationManager populationManager;
    private infoTiles infoTiles;
    private Preview preview;
    public bool isInDeplacementMode = false;
    [NonSerialized] public BuildingInstance deplacementBuildingData;
    private Tilemap surface;
    
    private Worker.WorkerManager workerManager;
    [SerializeField] private buildingPlacement buildingsPlacement;
    public List<Building> allBuildings; // À remplir dans l'inspecteur ou dynamiquement
    
    public gestionPopUpLevelUP popUpLevelUpManager; 
	public gestionPopUpLevelUP popUpBatimentDoublons; // à assigner dans l’inspecteur
    private void Start()
    {
        populationManager = GetComponent<PopulationManager>();
        preview = GameObject.Find("Preview").GetComponent<Preview>();
        surface = GameObject.Find("Surface").GetComponent<Tilemap>();
        popUpLevelUpManager.ClosePopUp();
    }
    
    public void AddBuilding(BuildingInstance buildingInstance)
    {
        buildings.Add(buildingInstance);
    }
    
    public void TakeResources(BuildingInstance instance)
    {
        foreach (var b in buildings)
        {
            if (b.building.type == BuildingType.Inventory) continue;
            if (b.building.type == BuildingType.MarketPlace) continue;
            // Collecter les clés à modifier
            var keysToModify = new List<ResourceType>(b.InventoryStorage.Keys);

            foreach (var resourceKey in keysToModify)
            {
                int resourceValue = b.InventoryStorage[resourceKey];
                if (resourceValue > 0)
                {
                    b.InventoryStorage[resourceKey] -= resourceValue;
                    instance.InventoryStorage[resourceKey] += resourceValue;
                }
            }
        }
    }
    
    public void DetectReplaceBuilding(BuildingInstance buildingInstance)
    {
        if (buildingInstance == null)
        {
            Debug.LogError("Aucun bâtiment fourni pour le remplacement !");
            return;
        }
        isInDeplacementMode = true;
        deplacementBuildingData = buildingInstance;
        preview.SetPreviewSprite(buildingInstance.building.screenBuilding);
    }
    
    // À placer dans BuildingManager.cs

    
    
public void DestroyBuilding(BuildingInstance buildingInstance)
{
    if (buildingInstance == null)
    {
        Debug.LogError("Aucun batiment fourni pour la destruction !");
        return;
    }
    buildings.Remove(buildingInstance);
    ResetTile(buildingInstance);

    if (resourceManager != null)
    {
        var go = buildingInstance.gameObject;
        var allLists = new List<GameObject[]>
        {
            resourceManager.marketPlace,
            resourceManager.woodCuttersList,
            resourceManager.stoneQuarriesList,
            resourceManager.inventoriesList,
            resourceManager.housesList,
            resourceManager.berryFarmsList,
            resourceManager.fisheriesList,
            resourceManager.forgesList,
            resourceManager.MineralQuarry,
            resourceManager.windMillsList,
            resourceManager.henHousesList,
            resourceManager.cowPensList,
            resourceManager.pigPensList,
            resourceManager.laddersList,
            resourceManager.wellList,
            resourceManager.pathsList,
            resourceManager.wheatFarmsList
        };

        // Mets à null puis filtre les nulls pour chaque liste
        foreach (var list in allLists)
        {
            if (list == null) continue;
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i] == go)
                {
                    list[i] = null;
                }
            }
        }

        // Nettoie toutes les listes pour enlever les nulls
        if (resourceManager.marketPlace != null)
            resourceManager.marketPlace = resourceManager.marketPlace.Where(x => x != null).ToArray();
        if (resourceManager.woodCuttersList != null)
            resourceManager.woodCuttersList = resourceManager.woodCuttersList.Where(x => x != null).ToArray();
        if (resourceManager.stoneQuarriesList != null)
            resourceManager.stoneQuarriesList = resourceManager.stoneQuarriesList.Where(x => x != null).ToArray();
        if (resourceManager.inventoriesList != null)
            resourceManager.inventoriesList = resourceManager.inventoriesList.Where(x => x != null).ToArray();
        if (resourceManager.housesList != null)
            resourceManager.housesList = resourceManager.housesList.Where(x => x != null).ToArray();
        if (resourceManager.berryFarmsList != null)
            resourceManager.berryFarmsList = resourceManager.berryFarmsList.Where(x => x != null).ToArray();
        if (resourceManager.fisheriesList != null)
            resourceManager.fisheriesList = resourceManager.fisheriesList.Where(x => x != null).ToArray();
        if (resourceManager.forgesList != null)
            resourceManager.forgesList = resourceManager.forgesList.Where(x => x != null).ToArray();
        if (resourceManager.MineralQuarry != null)
            resourceManager.MineralQuarry = resourceManager.MineralQuarry.Where(x => x != null).ToArray();
        if (resourceManager.windMillsList != null)
            resourceManager.windMillsList = resourceManager.windMillsList.Where(x => x != null).ToArray();
        if (resourceManager.henHousesList != null)
            resourceManager.henHousesList = resourceManager.henHousesList.Where(x => x != null).ToArray();
        if (resourceManager.cowPensList != null)
            resourceManager.cowPensList = resourceManager.cowPensList.Where(x => x != null).ToArray();
        if (resourceManager.pigPensList != null)
            resourceManager.pigPensList = resourceManager.pigPensList.Where(x => x != null).ToArray();
        if (resourceManager.laddersList != null)
            resourceManager.laddersList = resourceManager.laddersList.Where(x => x != null).ToArray();
        if (resourceManager.wellList != null)
            resourceManager.wellList = resourceManager.wellList.Where(x => x != null).ToArray();
        if (resourceManager.pathsList != null)
            resourceManager.pathsList = resourceManager.pathsList.Where(x => x != null).ToArray();
        if (resourceManager.wheatFarmsList != null)
            resourceManager.wheatFarmsList = resourceManager.wheatFarmsList.Where(x => x != null).ToArray();
    }

    Destroy(buildingInstance.gameObject);
}

    public void ReplaceBuilding(BuildingInstance buildingInstance, Vector3Int newGridPos)
    {
        if (buildingsPlacement.IsPlacementValid(newGridPos, buildingInstance.building, buildingInstance.positions))
        {
            buildingInstance.transform.position = new Vector3(newGridPos.x, newGridPos.y, buildingInstance.transform.position.z);
            ResetTile(buildingInstance);
            buildingsPlacement.RemoveNaturalElements(newGridPos, buildingInstance.building);
            buildingsPlacement.addTilemap(buildingInstance.building, surface, newGridPos, buildingInstance);
            buildingInstance.positions.Clear();
            for (int i = 0; i < buildingInstance.building.height; i++)
            {
                for (int j = 0; j < buildingInstance.building.width; j++)
                {
                    buildingInstance.positions.Add(newGridPos + Vector3Int.up * i + Vector3Int.right * j);
                }
            }
            isInDeplacementMode = false;
            deplacementBuildingData = null;
            preview.HidePreview();
        }
    }
    
    public void ResetTile(BuildingInstance buildingInstance)
    {
        foreach (var pos in buildingInstance.positions)
        {
            
            var surface = GameObject.Find("Surface")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceTop = GameObject.Find("SurfaceTop")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceBelow = GameObject.Find("SurfaceBelow")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceTop2 = GameObject.Find("SurfaceTop2")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            
            if (surface != null) surface.SetTile(pos, null);
            if (surfaceTop != null) {
                var tile = surfaceTop.GetTile(pos) as Tile;
                if (tile == null || tile.sprite.name != "tree_2")
                {
                    surfaceTop.SetTile(pos, null);
                }
            }
            if (surfaceBelow != null) surfaceBelow.SetTile(pos, null);
            if (surfaceTop2 != null)
            {
                var tile = surfaceTop2.GetTile(pos) as Tile;
                if (tile == null || tile.sprite.name != "tree_3")
                {
                    surfaceTop2.SetTile(pos, null);
                }
            }
        }
    }
    
    public void AddXP(BuildingInstance buildingInstance, int amount)
    {
        buildingInstance.currentXP += amount;
    }

    public void LvlUpCheck(BuildingInstance buildingInstance)
    {
        BuildingInstance marketPlace = buildings.FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
        if (CanLevelUp(buildingInstance, marketPlace))
        {
            LevelUp(buildingInstance, marketPlace);
        }
        else
        {
            if (popUpLevelUpManager != null)
            {
                popUpLevelUpManager.OpenPopUp();
                StartCoroutine(ClosePopUpAfterDelay());
            }

            else
            {
                Debug.LogWarning("Aucune instance de gestionPopUpLevelUP assignée !");
            }
        }
    }

    private IEnumerator ClosePopUpAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        if (popUpLevelUpManager != null)
            popUpLevelUpManager.ClosePopUp();
    }
    public void ClosePopUp()
    {
        if (popUpLevelUpManager != null)
        {
            popUpLevelUpManager.ClosePopUp();
        }
		if (popUpBatimentDoublons != null)
        {
            popUpBatimentDoublons.ClosePopUp();
        }
		else
        {
            Debug.LogError("Aucune instance de gestionPopUpLevelUP assignée !");
        }
    }
    
    public bool CanLevelUp(BuildingInstance buildingInstance, BuildingInstance marketPlace)
    {
        bool hasRequiredResources = buildingInstance.ResourcesRequiredForUpgrade.All(req =>
            marketPlace.InventoryStorage.ContainsKey(req.Key) && marketPlace.InventoryStorage[req.Key] >= req.Value);
        
        return buildingInstance.currentXP >= buildingInstance.xpToNextLevel && hasRequiredResources;
    }
    
    private void LevelUp(BuildingInstance buildingInstance, BuildingInstance marketPlace)
    {
        buildingInstance.currentXP -= buildingInstance.xpToNextLevel;

        buildingInstance.xpToNextLevel = Mathf.RoundToInt(buildingInstance.xpToNextLevel * 5);
        
        float multiplier = Mathf.Pow(2, buildingInstance.level - 1);

        // Retirer les ressources requises du MarketPlace avec multiplicateur
        foreach (var req in buildingInstance.ResourcesRequiredForUpgrade)
        {
            int cost = Mathf.CeilToInt(req.Value * multiplier);
            if (marketPlace.InventoryStorage.ContainsKey(req.Key))
            {
                marketPlace.InventoryStorage[req.Key] -= cost;
            }
        }
        buildingInstance.ResourcesPerSecond *= 2;
        buildingInstance.level++;
    }

    

    public Building GetBuildingByType(BuildingType type)
    {
        foreach (var building in allBuildings)
        {
            if (building.type == type)
                
                return building;
        }
        return null;
    }
}