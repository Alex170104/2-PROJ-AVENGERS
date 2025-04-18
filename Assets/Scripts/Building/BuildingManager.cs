using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    
    private Worker.WorkerManager workerManager;
    
    private void Start()
    {
        populationManager = GetComponent<PopulationManager>();
    }
    
    public BuildingInstance GetBuildingAtPosition(Vector3Int position)
    {
        return buildings.FirstOrDefault(b => b.gridPosition == position);
    }
    
    public void AddBuilding(BuildingInstance buildingInstance)
    {
        buildings.Add(buildingInstance);
    }
    
    public void AddXP(BuildingInstance buildingInstance, int amount)
    {
        buildingInstance.currentXP += amount;
    }
    
    public void LvlUpCheck(Vector3Int gridPos)
    {
        BuildingInstance buildingAtPosition = GetBuildingAtPosition(gridPos);
        if (buildingAtPosition != null)
        {
            Debug.Log($"Bâtiment trouvé : {buildingAtPosition.name}");
            bool canLevelUp = CanLevelUp(buildingAtPosition);
            if (canLevelUp)
            {
                Debug.Log($"✅ Le bâtiment {buildingAtPosition.name} peut monter de niveau !");
                LevelUp(buildingAtPosition);
            }
            else
            {
                Debug.Log($"❌ Le bâtiment {buildingAtPosition.name} ne peut pas monter de niveau.");
            }
        }
        else
        {
            Debug.Log("Aucun bâtiment trouvé à cette position.");
        }
    }
    
    public bool CanLevelUp(BuildingInstance buildingInstance)
    {
        var closestInventory = buildings
            .Where(b => b.building.Type == BuildingType.Inventory)
            .OrderBy(b => Vector3.Distance(buildingInstance.transform.position, b.transform.position))
            .FirstOrDefault();

        if (closestInventory == null)
        {
            Debug.Log("Aucun inventory disponible pour vérifier les ressources.");
            return false;
        }

        bool hasRequiredResources = closestInventory.inventoryStorageWOOD >= buildingInstance.requiredWood;
        hasRequiredResources &= closestInventory.inventoryStorageSTONE >= buildingInstance.requiredStone;
        return buildingInstance.currentXP >= buildingInstance.xpToNextLevel && hasRequiredResources;
    }
    
    private void LevelUp(BuildingInstance buildingInstance)
    {
        buildingInstance.level++;
        buildingInstance.currentXP -= buildingInstance.xpToNextLevel;
        
        buildingInstance.xpToNextLevel = Mathf.RoundToInt(buildingInstance.xpToNextLevel * 1.5f);
        
        buildingInstance.workerWoodCutterRequired += 1;
        buildingInstance.workerStoneQuarryRequired += 1;
        buildingInstance.workerFarmBerryRequired += 1;
        
        buildingInstance.woodStorage += Mathf.RoundToInt(buildingInstance.woodStorage * 0.1f);
        
        WorkerInstance availableWorker = workerManager.GetAvailableWorker();
        if (availableWorker != null)
        {
            availableWorker.assignedBuilding = buildingInstance;
            Debug.Log($"👷 Worker assigné au WoodCutter : {availableWorker.name}");
        }
    }
}