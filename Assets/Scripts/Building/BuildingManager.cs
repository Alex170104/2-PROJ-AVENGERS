using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.Population;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
    
public class BuildingManager : MonoBehaviour
{
    private MapManager mapManager;
    public List<BuildingInstance> buildings = new List<BuildingInstance>();
    private BuildingInstance inventoryBuildingInstance;
    private Building building;
    private PopulationManager populationManager;
    private infoTiles infoTiles;
    
    private Worker.WorkerManager workerManager;
    
    private void Start()
    {
        populationManager = GetComponent<PopulationManager>();
    }
    
    public void AddBuilding(BuildingInstance buildingInstance)
    {
        buildings.Add(buildingInstance);
    }
    
    public void TakeResources(BuildingInstance instance)
    {
        foreach (var b in buildings)
        {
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
    
    public void DestroyBuilding(BuildingInstance buildingInstance)
    {
        if (buildingInstance == null)
        {
            Debug.LogError("Aucun batiment fourni pour la destruction !");
            return;
        }
            
        buildings.Remove(buildingInstance);
        ResetTile(buildingInstance);
    }
    
    public void ResetTile(BuildingInstance buildingInstance)
    {
        foreach (var pos in buildingInstance.positions)
        {
            var surface = GameObject.Find("Surface")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceTop = GameObject.Find("SurfaceTop")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceBelow = GameObject.Find("SurfaceBelow")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();

            if (surface != null) surface.SetTile(pos, null);
            if (surfaceTop != null) surfaceTop.SetTile(pos, null);
            if (surfaceBelow != null) surfaceBelow.SetTile(pos, null);
        }
    }
    
    public void AddXP(BuildingInstance buildingInstance, int amount)
    {
        buildingInstance.currentXP += amount;
    }
    
    public void LvlUpCheck(Vector3Int gridPos)
    {
        BuildingInstance buildingAtPosition = infoTiles.GetBuildingInstanceAtPosition(gridPos);
        
        if (buildingAtPosition != null)
        {
            BuildingInstance marketPlace = buildings.FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
            if (CanLevelUp(buildingAtPosition, marketPlace))
            {
                LevelUp(buildingAtPosition, marketPlace);
            }
        }
        else
        {
            Debug.Log("Aucun bâtiment trouvé à cette position.");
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
        buildingInstance.level++;
        buildingInstance.currentXP -= buildingInstance.xpToNextLevel;
        
        buildingInstance.xpToNextLevel = Mathf.RoundToInt(buildingInstance.xpToNextLevel * 1.5f);
        
        buildingInstance.workerWoodCutterRequired += 1;
        buildingInstance.workerStoneQuarryRequired += 1;
        buildingInstance.workerFarmBerryRequired += 1;
        
        marketPlace.InventoryStorage[ResourceType.Wood] -= buildingInstance.requiredWood;
        marketPlace.InventoryStorage[ResourceType.Stone] -= buildingInstance.requiredStone;
        
        buildingInstance.InventoryStorage[ResourceType.Wood] += Mathf.RoundToInt(buildingInstance.InventoryStorage[ResourceType.Wood] * 0.1f);
    }
}