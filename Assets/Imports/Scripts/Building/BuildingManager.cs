using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Imports.Scripts;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;
    
public class BuildingManager : MonoBehaviour
{
    private MapManager mapManager;
    public List<BuildingInstance> buildings = new List<BuildingInstance>();
    private bool isGeneratingResources = false;
    private BuildingInstance inventoryBuildingInstance;
    private Building building;
    
    private WorkerManager workerManager;


    public void StartGeneratingResources()
    {
        foreach (var buildingInstance in buildings)
        {
            Debug.Log($"Building: {buildingInstance.building.name}, Assigned Workers: {string.Join(", ", buildingInstance.assignedWorkers.Select(w => w.name))}");
            StartGeneration(buildingInstance);
        }
    }
    
    
    // public void StartGeneratingResources(MapManager mapManager)
    // {
    //     this.mapManager = mapManager;
    //     int totalCurrentPopulation = CheckPopulation();
    //     if (checkPopulation.totalRequiredPopulation > 0)
    //     {
    //         foreach (var buildingInstance in buildings)
    //         {
    //             int requiredWorkers = GetRequiredWorkers(buildingInstance);
    //             for (int i = 0; i < requiredWorkers; i++)
    //             {
    //                 if (!hasEnoughtWorkers(buildingInstance) && checkPopulation.currentPopulation > 0)
    //                 {
    //                     Debug.Log("🏗️ Building does NOT have enough workers!");
    //                     AddWorkers(buildingInstance, ref checkPopulation.currentPopulation);
    //                     
    //                     Debug.Log("🏗️ Workers added!");
    //                     Debug.Log($"🏗️ Worker In Building: {buildingInstance.workerWoodCutter} / {buildingInstance.workerWoodCutterRequired}");
    //                 }
    //             }
    //             StartGeneration(buildingInstance);
    //         }
    //         Debug.Log($"🏗️ CurrentPopulation: {checkPopulation.currentPopulation}");
    //     }
    // }

    private int GetRequiredWorkers(BuildingInstance buildingInstance)
    {
        switch (buildingInstance.building.Type)
        {
            case BuildingType.WoodCutter:
                return buildingInstance.workerWoodCutterRequired;
            case BuildingType.StoneQuarry:
                return buildingInstance.workerStoneQuarryRequired;
            case BuildingType.Inventory:
                return buildingInstance.workerInventoryRequired;
            case BuildingType.FarmBerry:
                return buildingInstance.workerFarmBerryRequired;
            default:
                return 0;
        }
    }

    private void StartGeneration(BuildingInstance buildingInstance)
    {
        if (hasEnoughtWorkers(buildingInstance))
        {
            if (!isGeneratingResources)
            {
                InvokeRepeating(nameof(GenerateResources), 0f, 1f);
                isGeneratingResources = true;
            }
        }
    }
    
    private bool hasEnoughtWorkers(BuildingInstance buildingInstance)
    {
        switch (buildingInstance.building.Type)
        {
            case BuildingType.WoodCutter:
                return buildingInstance.assignedWorkers.Count >= buildingInstance.workerWoodCutterRequired;
            case BuildingType.StoneQuarry:
                return buildingInstance.assignedWorkers.Count >= buildingInstance.workerStoneQuarryRequired;
            case BuildingType.Inventory:
                return buildingInstance.assignedWorkers.Count >= buildingInstance.workerInventoryRequired;
            case BuildingType.FarmBerry:
                return buildingInstance.assignedWorkers.Count >= buildingInstance.workerFarmBerryRequired;
            default:
                return false;
        }
    }
    
    private void UpdateHousePopulation(int workersAdded)
    {
        foreach (var buildingInstance in buildings)
        {
            if (buildingInstance.building.Type == BuildingType.House)
            {
                int populationToDeduct = Math.Min(buildingInstance.currentPopulation, workersAdded);
                buildingInstance.currentPopulation -= populationToDeduct;
                workersAdded -= populationToDeduct;
                if (workersAdded <= 0)
                {
                    break;
                }
            }
        }
    }
    
    private void AddWorkers(BuildingInstance buildingInstance, ref int currentPopulation)
    {
        if (currentPopulation <= 0)
        {
            Debug.Log("❌ No population available!");
            return;
        }

        int workersAdded = 0;
        switch (buildingInstance.building.Type)
        {
            case BuildingType.WoodCutter:
                buildingInstance.workerWoodCutter++;
                workersAdded = 1;
                break;
            case BuildingType.StoneQuarry:
                buildingInstance.workerStoneQuarry++;
                workersAdded = 1;
                break;
            case BuildingType.Inventory:
                buildingInstance.workerInventory++;
                workersAdded = 1;
                break;
            case BuildingType.FarmBerry:
                buildingInstance.workerFarmBerry++;
                workersAdded = 1;
                break;
        }

        currentPopulation -= workersAdded;
        UpdateHousePopulation(workersAdded);
    }

    public int CheckPopulation()
    {
        int totalCurrentPopulation = 0;
        foreach (var buildingInstance in buildings)
        {
            if (buildingInstance.building.Type == BuildingType.House)
            {
                totalCurrentPopulation += buildingInstance.currentPopulation;
            }
        }
        Debug.Log("🏠 Total current population: " + totalCurrentPopulation);
        return totalCurrentPopulation;
    }

    // public (int totalRequiredPopulation, int currentPopulation) CheckPopulation()
    // {
    //     int totalRequiredPopulation = 0;
    //     foreach (var buildingInstance in buildings)
    //     {
    //         totalRequiredPopulation += buildingInstance.workerWoodCutterRequired - buildingInstance.workerWoodCutter;
    //         totalRequiredPopulation += buildingInstance.workerStoneQuarryRequired - buildingInstance.workerStoneQuarry;
    //         totalRequiredPopulation += buildingInstance.workerInventoryRequired - buildingInstance.workerInventory;
    //         totalRequiredPopulation += buildingInstance.workerFarmBerryRequired - buildingInstance.workerFarmBerry;
    //     }
    //     
    //     int currentPopulation = 0;
    //     foreach (var buildingInstance in buildings)
    //     {
    //         if (buildingInstance.building.Type == BuildingType.House)
    //         {
    //             currentPopulation += buildingInstance.population;
    //         }
    //     }
    //     
    //     Debug.Log($"🏠 Total required population: {totalRequiredPopulation}");
    //     Debug.Log($"🏠 Current population: {currentPopulation}");
    //     
    //     return (totalRequiredPopulation, currentPopulation);
    // }
    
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
            if (buildingInstance.workersArrived)
            {
                Debug.Log("✅ Workers arrived!");
                switch (buildingInstance.building.Type)
                {
                    case BuildingType.WoodCutter:
                        if (buildingInstance.woodStorage < buildingInstance.maxWoodStorage)
                        {
                            int woodGenerated = buildingInstance.building.woodPerSecond;
                            buildingInstance.woodStorage += woodGenerated;
                            buildingInstance.woodStorage = Mathf.Min(buildingInstance.woodStorage,
                                buildingInstance.maxWoodStorage);
                            AddXP(buildingInstance, woodGenerated);
                        }

                        break;

                    case BuildingType.StoneQuarry:
                        if (buildingInstance.stoneStorage < buildingInstance.maxStoneStorage)
                        {
                            int stoneGenerated = buildingInstance.building.stonePerSecond;
                            buildingInstance.stoneStorage += stoneGenerated;
                            buildingInstance.stoneStorage = Mathf.Min(buildingInstance.stoneStorage,
                                buildingInstance.maxStoneStorage);
                            AddXP(buildingInstance, stoneGenerated);
                        }

                        break;

                    case BuildingType.FarmBerry:
                        if (buildingInstance.berryStorage < buildingInstance.maxBerryStorage)
                        {
                            int berryGenerated = buildingInstance.building.berryPerSecond;
                            buildingInstance.berryStorage += berryGenerated;
                            buildingInstance.berryStorage = Mathf.Min(buildingInstance.berryStorage,
                                buildingInstance.maxBerryStorage);
                            AddXP(buildingInstance, berryGenerated);
                        }

                        break;
                }
            }
        }

        if (inventoryBuildingInstance != null)
        {
            TransferResourcesToInventory();
        }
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

            foreach (var worker in buildingInstance.assignedWorkers)
            {
                switch (buildingInstance.building.Type)
                {
                    case BuildingType.WoodCutter:
                        if (worker.capacityResource < worker.maxCapacityResource)
                        {
                            StartCoroutine(LoadResources(worker, buildingInstance));
                        }
                        else
                        {
                            worker.assignedBuilding = inventoryBuildingInstance;
                            worker.targetPosition = new Vector3(inventoryBuildingInstance.position.x + 0.5f, inventoryBuildingInstance.position.y + 0.5f, 0);
                            Debug.Log($"🚶 Worker is exiting {buildingInstance.building.Type} and heading to inventory.");
                            StartCoroutine(TransferResources(worker, buildingInstance));
                        }
                        break;

                    case BuildingType.StoneQuarry:
                        if (buildingInstance.stoneStorage > 0)
                        {
                            int stoneToTransfer = Mathf.Min(buildingInstance.stoneStorage, 10);
                            buildingInstance.stoneStorage -= stoneToTransfer;
                            inventoryBuildingInstance.inventoryStorageSTONE += stoneToTransfer;
                        }
                        break;
                    
                    case BuildingType.FarmBerry:
                        if (buildingInstance.berryStorage > 0)
                        {
                            int berryToTransfer = Mathf.Min(buildingInstance.berryStorage, 10);
                            buildingInstance.berryStorage -= berryToTransfer;
                            inventoryBuildingInstance.inventoryStorageBERRY += berryToTransfer;
                        }
                        break;
                    
                    case BuildingType.House:
                        if (buildingInstance.currentPopulation > 0 && inventoryBuildingInstance.inventoryStorageBERRY > 0 && buildingInstance.berryStorageHouse < buildingInstance.currentPopulation * 5)
                        {
                            int berriesNeeded = buildingInstance.currentPopulation * 5;
                            int berriesToTransfer = Mathf.Min(inventoryBuildingInstance.inventoryStorageBERRY, berriesNeeded);
                            inventoryBuildingInstance.inventoryStorageBERRY -= berriesToTransfer;
                            buildingInstance.berryStorageHouse += berriesToTransfer;
                        }
                        break;
                }
            }
        }
    }
    
    private IEnumerator LoadResources(WorkerInstance worker, BuildingInstance buildingInstance)
    {
        while (Vector3.Distance(worker.transform.position, worker.targetPosition) > 0.1f)
        {
            yield return null;
        }
        int woodToTransfer = Mathf.Min(buildingInstance.woodStorage, worker.maxCapacityResource);
        buildingInstance.woodStorage -= woodToTransfer;
        worker.capacityResource += woodToTransfer;
        
        worker.assignedBuilding = worker.job;
        worker.targetPosition = new Vector3(worker.job.position.x + 0.5f, worker.job.position.y + 0.5f, 0);
    }
    
    private IEnumerator TransferResources(WorkerInstance worker, BuildingInstance buildingInstance)
    {
        while (Vector3.Distance(worker.transform.position, worker.targetPosition) > 0.1f)
        {
            yield return null;
        }
        int woodToTransfer = Mathf.Min(worker.capacityResource, worker.assignedBuilding.maxInventoryStorage - worker.assignedBuilding.inventoryStorageWOOD);
        worker.assignedBuilding.inventoryStorageWOOD += woodToTransfer;
        worker.capacityResource -= woodToTransfer;
        
        worker.assignedBuilding = worker.job;
        worker.targetPosition = new Vector3(worker.job.position.x + 0.5f, worker.job.position.y + 0.5f, 0);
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
        if (inventoryBuildingInstance != null)
        {
            return buildingInstance.currentXP >= buildingInstance.xpToNextLevel &&
                   inventoryBuildingInstance.inventoryStorageWOOD >= buildingInstance.requiredWood &&
                   inventoryBuildingInstance.inventoryStorageSTONE >= buildingInstance.requiredStone;

        }
        else
        {
            return buildingInstance.currentXP >= buildingInstance.xpToNextLevel &&
                   buildingInstance.woodStorage >= buildingInstance.requiredWood &&
                   buildingInstance.stoneStorage >= buildingInstance.requiredStone;
        }
    }
    
    private void LevelUp(BuildingInstance buildingInstance)
    {
        buildingInstance.level++;
        buildingInstance.currentXP -= buildingInstance.xpToNextLevel;
        
        if (inventoryBuildingInstance != null)
        {
            inventoryBuildingInstance.inventoryStorageWOOD = Mathf.Max(0, inventoryBuildingInstance.inventoryStorageWOOD - buildingInstance.requiredWood);
            inventoryBuildingInstance.inventoryStorageSTONE = Mathf.Max(0, inventoryBuildingInstance.inventoryStorageSTONE - buildingInstance.requiredStone);
        }
        else
        {
            buildingInstance.woodStorage = Mathf.Max(0, buildingInstance.woodStorage - buildingInstance.requiredWood);
            buildingInstance.stoneStorage = Mathf.Max(0, buildingInstance.stoneStorage - buildingInstance.requiredStone);
        }
        
        buildingInstance.xpToNextLevel = Mathf.RoundToInt(buildingInstance.xpToNextLevel * 1.5f);
        
        buildingInstance.building.woodPerSecond += 1;
        buildingInstance.building.maxWoodStorage += 10;
        buildingInstance.building.stonePerSecond += 1;
        buildingInstance.building.maxStoneStorage += 10;
        buildingInstance.building.berryPerSecond += 1;
        buildingInstance.building.maxBerryStorage += 10;
        buildingInstance.building.maxStorage += 20;
        buildingInstance.requiredWood = Mathf.RoundToInt(Mathf.Max(1, buildingInstance.requiredWood) * 1.5f);
        buildingInstance.requiredStone = Mathf.RoundToInt(Mathf.Max(1, buildingInstance.requiredStone) * 1.5f);
    }
    
    private IEnumerator WaitAndProceed(float seconds)
    {
        yield return new WaitForSeconds(seconds);
    }
}