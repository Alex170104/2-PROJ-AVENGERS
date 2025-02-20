using System.Collections;
using System.Collections.Generic;
using Imports.Scripts;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;

    
public class BuildingManager : MonoBehaviour
{
    // private Building building;
    private MapManager mapManager;
    public List<BuildingInstance> buildings = new List<BuildingInstance>();
    private bool isGeneratingResources = false;
    private BuildingInstance inventoryBuildingInstance;
    private Building building;

    public void StartGeneratingResources(MapManager mapManager)
    {
        this.mapManager = mapManager;
        CheckIncreaseHousePopulation();
        foreach (var buildingInstance in buildings)
        {
            if (hasEnoughtWorkers(buildingInstance))
            {
                Debug.Log("🏗️ Building has enough workers!");
                if (!isGeneratingResources)
                {
                    Debug.Log("🏗️ Starting to generate resources...");
                    GenerateResources();
                    InvokeRepeating(nameof(GenerateResources), 1f, 1f);
                    isGeneratingResources = true;
                }
                
            }
        }
    }
    
    private bool hasEnoughtWorkers(BuildingInstance buildingInstance)
    {
        switch (buildingInstance.building.Type)
        {
            case BuildingType.WoodCutter:
                Debug.Log("🪓 Checking if we have enough woodcutters...");
                Debug.Log($"🪓 Woodcutters: {buildingInstance.workerWoodCutter} / {buildingInstance.workerWoodCutterRequired}");
                Debug.Log($"🪓 Woodcutters: {buildingInstance.workerWoodCutter >= buildingInstance.workerWoodCutterRequired}");
                return buildingInstance.workerWoodCutter >= buildingInstance.workerWoodCutterRequired;
            case BuildingType.StoneQuarry:
                return buildingInstance.workerStoneQuarry >= buildingInstance.workerStoneQuarryRequired;
            case BuildingType.Inventory:
                return buildingInstance.workerInventory >= buildingInstance.workerInventoryRequired;
            default:
                return false;
        }
    }

    public void CheckIncreaseHousePopulation()
    {
        Debug.Log("🏠 Checking if we can increase population...");
        int totalRequiredPopulation = 0;
        foreach (var buildingInstance in buildings)
        {
            totalRequiredPopulation += buildingInstance.workerWoodCutterRequired;
            totalRequiredPopulation += buildingInstance.workerStoneQuarryRequired;
            totalRequiredPopulation += buildingInstance.workerInventoryRequired;
        }
        
        int currentPopulation = 0;
        foreach (var buildingInstance in buildings)
        {
            if (buildingInstance.building.Type == BuildingType.House)
            {
                currentPopulation += buildingInstance.population;
            }
        }
        
        Debug.Log($"🏠 Total required population: {totalRequiredPopulation}");
        Debug.Log($"🏠 Current population: {currentPopulation}");
        
        if (totalRequiredPopulation > currentPopulation)
        {
            Debug.Log("🏠 Not enough houses to increase population!");
        }
    }
    
    public void AddBuilding(BuildingInstance buildingInstance)
    {
        buildings.Add(buildingInstance);
        if (buildingInstance.building.Type == BuildingType.Inventory)
        {
            inventoryBuildingInstance = buildingInstance;
        }
    }
    
    private void GenerateResources()
    {
        foreach (var buildingInstance in buildings)
        {
            if (buildingInstance.building == null)
            {
                Debug.LogError("❌ Building est NULL !");
                continue;
            }

            switch (buildingInstance.building.Type)
            {
                case BuildingType.WoodCutter:
                    if (buildingInstance.woodStorage < buildingInstance.maxWoodStorage)
                    {
                        int woodGenerated = buildingInstance.building.woodPerSecond;
                        buildingInstance.woodStorage += woodGenerated;
                        buildingInstance.woodStorage = Mathf.Min(buildingInstance.woodStorage, buildingInstance.maxWoodStorage);
                        AddXP(buildingInstance, woodGenerated);
                    }
                    break;

                case BuildingType.StoneQuarry:
                    if (buildingInstance.stoneStorage < buildingInstance.maxStoneStorage)
                    {
                        int stoneGenerated = buildingInstance.building.stonePerSecond;
                        buildingInstance.stoneStorage += stoneGenerated;
                        buildingInstance.stoneStorage = Mathf.Min(buildingInstance.stoneStorage, buildingInstance.maxStoneStorage);
                        AddXP(buildingInstance, stoneGenerated);
                    }
                    break;
            }
        }
        TransferResourcesToInventory();
    }
    
    private void TransferResourcesToInventory()
    {
        foreach (var buildingInstance in buildings)
        {
            if (buildingInstance.building == null)
            {
                Debug.LogError("❌ Building est NULL !");
                continue;
            }

            switch (buildingInstance.building.Type)
            {
                case BuildingType.WoodCutter:
                    if (buildingInstance.woodStorage > 0)
                    {
                        int woodToTransfer = Mathf.Min(buildingInstance.woodStorage, 10); // Transférer 10 unités de bois par seconde
                        buildingInstance.woodStorage -= woodToTransfer;
                        inventoryBuildingInstance.inventoryStorageWOOD += woodToTransfer;
                    }
                    break;

                case BuildingType.StoneQuarry:
                    if (buildingInstance.stoneStorage > 0)
                    {
                        int stoneToTransfer = Mathf.Min(buildingInstance.stoneStorage, 10); // Transférer 10 unités de pierre par seconde
                        buildingInstance.stoneStorage -= stoneToTransfer;
                        inventoryBuildingInstance.inventoryStorageSTONE += stoneToTransfer;
                    }
                    break;
            }
        }
    }
    
    public void AddXP(BuildingInstance buildingInstance, int amount)
    {
        buildingInstance.currentXP += amount;
        if (CanLevelUp(buildingInstance))
        {
            Debug.Log($"🚀 {buildingInstance.building.name} leveled up!");
            LevelUp(buildingInstance);
        }
    }
    
    private bool CanLevelUp(BuildingInstance buildingInstance)
    {
        return buildingInstance.currentXP >= buildingInstance.xpToNextLevel &&
               inventoryBuildingInstance.inventoryStorageWOOD >= buildingInstance.requiredWood &&
               inventoryBuildingInstance.inventoryStorageSTONE >= buildingInstance.requiredStone;
    }
    
    private void LevelUp(BuildingInstance buildingInstance)
    {
        buildingInstance.level++;
        buildingInstance.currentXP -= buildingInstance.xpToNextLevel;
        inventoryBuildingInstance.inventoryStorageWOOD = Mathf.Max(0, inventoryBuildingInstance.inventoryStorageWOOD - buildingInstance.requiredWood);
        inventoryBuildingInstance.inventoryStorageSTONE = Mathf.Max(0, inventoryBuildingInstance.inventoryStorageSTONE - buildingInstance.requiredStone);
        buildingInstance.xpToNextLevel = Mathf.RoundToInt(buildingInstance.xpToNextLevel * 1.5f);
        
        buildingInstance.building.woodPerSecond += 1;
        buildingInstance.building.maxWoodStorage += 10;
        buildingInstance.building.stonePerSecond += 1;
        buildingInstance.building.maxStoneStorage += 10;
        buildingInstance.building.maxStorage += 20;
        buildingInstance.requiredWood = Mathf.RoundToInt(Mathf.Max(1, buildingInstance.requiredWood) * 1.5f);
        buildingInstance.requiredStone = Mathf.RoundToInt(Mathf.Max(1, buildingInstance.requiredStone) * 1.5f);
    }
}