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
            var closestInventory = buildings
                .Where(b => b.building.type == BuildingType.Inventory)
                .OrderBy(b => Vector3.Distance(buildingAtPosition.transform.position, b.transform.position))
                .FirstOrDefault();
            if (closestInventory != null)
            {
                bool canLevelUp = CanLevelUp(buildingAtPosition, closestInventory);
                if (canLevelUp)
                {
                    LevelUp(buildingAtPosition, closestInventory);
                }
            }
            else
            {
                Debug.Log("Aucun inventaire trouvé à proximité.");
            }
        }
        else
        {
            Debug.Log("Aucun bâtiment trouvé à cette position.");
        }
    }
    
    public bool CanLevelUp(BuildingInstance buildingInstance, BuildingInstance closestInventory)
    {
        if (closestInventory == null)
        {
            Debug.Log("Aucun inventory disponible pour vérifier les ressources.");
            return false;
        }

        bool hasRequiredResources = closestInventory.InventoryStorage[ResourceType.Wood] >= buildingInstance.requiredWood;
        hasRequiredResources &= closestInventory.InventoryStorage[ResourceType.Stone] >= buildingInstance.requiredStone;
        
        return buildingInstance.currentXP >= buildingInstance.xpToNextLevel && hasRequiredResources;
    }
    
    private void LevelUp(BuildingInstance buildingInstance, BuildingInstance closestInventory)
    {
        buildingInstance.level++;
        buildingInstance.currentXP -= buildingInstance.xpToNextLevel;
        
        buildingInstance.xpToNextLevel = Mathf.RoundToInt(buildingInstance.xpToNextLevel * 1.5f);
        
        buildingInstance.workerWoodCutterRequired += 1;
        buildingInstance.workerStoneQuarryRequired += 1;
        buildingInstance.workerFarmBerryRequired += 1;
        
        closestInventory.InventoryStorage[ResourceType.Wood] -= buildingInstance.requiredWood;
        closestInventory.InventoryStorage[ResourceType.Stone] -= buildingInstance.requiredStone;
        
        buildingInstance.InventoryStorage[ResourceType.Wood] += Mathf.RoundToInt(buildingInstance.InventoryStorage[ResourceType.Wood] * 0.1f);
    }
}