using System;
using System.Collections;
using System.Collections.Generic;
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
    
    public List<WorkerInstance> availableWorkers = new List<WorkerInstance>();

    public void StartGeneratingResources(MapManager mapManager)
    {
        this.mapManager = mapManager;
        (int totalRequiredPopulation, int currentPopulation) checkPopulation = CheckPopulation();
        Debug.Log($"🏠 Total required population: {checkPopulation.totalRequiredPopulation}");
        Debug.Log($"🏠 Current population: {checkPopulation.currentPopulation}");
        if (checkPopulation.totalRequiredPopulation > 0)
        {
            Debug.Log("🏗️ Checking if we have enough workers...");
            
            foreach (var buildingInstance in buildings)
            {
                int requiredWorkers = GetRequiredWorkers(buildingInstance);

                Debug.Log($"🏗️ Required workers: {requiredWorkers} | Current building: {buildingInstance.building.Type}");

                for (int i = 0; i < requiredWorkers; i++)
                {
                    if (!hasEnoughtWorkers(buildingInstance) && checkPopulation.currentPopulation > 0)
                    {
                        Debug.Log("🏗️ Building does NOT have enough workers!");
                        AddWorkers(buildingInstance, ref checkPopulation.currentPopulation);
                        
                        Debug.Log("🏗️ Workers added!");
                        Debug.Log($"🏗️ Worker In Building: {buildingInstance.workerWoodCutter} / {buildingInstance.workerWoodCutterRequired}");
                    }
                }
                StartGeneration(buildingInstance);
            }
            Debug.Log($"🏗️ CurrentPopulation: {checkPopulation.currentPopulation}");
        }
    }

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
                Debug.Log("🏗️ Starting to generate resources...");
                GenerateResources();
                InvokeRepeating(nameof(GenerateResources), 1f, 1f);
                isGeneratingResources = true;
            }
        }
    }
    
    private bool hasEnoughtWorkers(BuildingInstance buildingInstance)
    {
        switch (buildingInstance.building.Type)
        {
            case BuildingType.WoodCutter:
                return buildingInstance.workerWoodCutter >= buildingInstance.workerWoodCutterRequired;
            case BuildingType.StoneQuarry:
                return buildingInstance.workerStoneQuarry >= buildingInstance.workerStoneQuarryRequired;
            case BuildingType.Inventory:
                return buildingInstance.workerInventory >= buildingInstance.workerInventoryRequired;
            case BuildingType.FarmBerry:
                return buildingInstance.workerFarmBerry >= buildingInstance.workerFarmBerryRequired;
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
                int populationToDeduct = Math.Min(buildingInstance.population, workersAdded);
                buildingInstance.population -= populationToDeduct;
                buildingInstance.populationWorkerHouse += populationToDeduct;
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
                buildingInstance.workerWoodCutterList.Add(new WorkerInstance());
                buildingInstance.workerWoodCutter++;
                workersAdded = 1;
                break;
            case BuildingType.StoneQuarry:
                buildingInstance.workerStoneQuarryList.Add(new WorkerInstance());
                buildingInstance.workerStoneQuarry++;
                workersAdded = 1;
                break;
            case BuildingType.Inventory:
                buildingInstance.workerInventoryList.Add(new WorkerInstance());
                buildingInstance.workerInventory++;
                workersAdded = 1;
                break;
            case BuildingType.FarmBerry:
                buildingInstance.workerFarmBerryList.Add(new WorkerInstance());
                buildingInstance.workerFarmBerry++;
                workersAdded = 1;
                break;
        }

        currentPopulation -= workersAdded;
        UpdateHousePopulation(workersAdded);
    }

    public (int totalRequiredPopulation, int currentPopulation) CheckPopulation()
    {
        int totalRequiredPopulation = 0;
        foreach (var buildingInstance in buildings)
        {
            totalRequiredPopulation += buildingInstance.workerWoodCutterRequired - buildingInstance.workerWoodCutter;
            totalRequiredPopulation += buildingInstance.workerStoneQuarryRequired - buildingInstance.workerStoneQuarry;
            totalRequiredPopulation += buildingInstance.workerInventoryRequired - buildingInstance.workerInventory;
            totalRequiredPopulation += buildingInstance.workerFarmBerryRequired - buildingInstance.workerFarmBerry;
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
        
        return (totalRequiredPopulation, currentPopulation);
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
                
                case BuildingType.FarmBerry:
                    if (buildingInstance.berryStorage < buildingInstance.maxBerryStorage)
                    {
                        int berryGenerated = buildingInstance.building.berryPerSecond;
                        buildingInstance.berryStorage += berryGenerated;
                        buildingInstance.berryStorage = Mathf.Min(buildingInstance.berryStorage, buildingInstance.maxBerryStorage);
                        AddXP(buildingInstance, berryGenerated);
                    }
                    break;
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

            switch (buildingInstance.building.Type)
            {
                case BuildingType.WoodCutter:
                    if (buildingInstance.woodStorage > 0)
                    {
                        int woodToTransfer = Mathf.Min(buildingInstance.woodStorage, 10);
                        buildingInstance.woodStorage -= woodToTransfer;
                        inventoryBuildingInstance.inventoryStorageWOOD += woodToTransfer;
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
                    if (buildingInstance.population > 0 && inventoryBuildingInstance.inventoryStorageBERRY > 0 && buildingInstance.berryStorageHouse < buildingInstance.population * 5)
                    {
                        int berriesNeeded = buildingInstance.population * 5;
                        int berriesToTransfer = Mathf.Min(inventoryBuildingInstance.inventoryStorageBERRY, berriesNeeded);
                        inventoryBuildingInstance.inventoryStorageBERRY -= berriesToTransfer;
                        buildingInstance.berryStorageHouse += berriesToTransfer;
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


    // public void AssignWorker(WorkerInstance workerInstance)
    // {
    //     if (workerInstance != null && workerInstance.assignedHouse != null)
    //     {
    //         Vector3 housePosition = workerInstance.assignedHouse.transform.position;
    //         Vector3 buildingPosition = transform.position;
    //
    //         // Déplacer le travailleur vers le bâtiment de production
    //         workerManager.MoveTo(buildingPosition);
    //
    //         // Simuler le travailleur travaillant au bâtiment de production
    //         StartCoroutine(WorkerWorkCycle(workerInstance, housePosition, buildingPosition));
    //     }
    // }
    //
    // private IEnumerator WorkerWorkCycle(WorkerInstance worker, Vector3 housePosition, Vector3 buildingPosition)
    // {
    //     while (true)
    //     {
    //         // Simuler le travailleur travaillant au bâtiment de production
    //         yield return new WaitForSeconds(5f);
    //
    //         // Déplacer le travailleur vers sa maison
    //         workerManager.MoveTo(housePosition);
    //
    //         // Simuler le travailleur se reposant à la maison
    //         yield return new WaitForSeconds(5f);
    //
    //         // Déplacer le travailleur vers le bâtiment de production
    //         workerManager.MoveTo(buildingPosition);
    //     }
    // }
    //
    // public void AssignWorkerToBuildings()
    // {
    //     foreach (var building in buildings)
    //     {
    //         if (building.building.Type == BuildingType.WoodCutter || building.building.Type == BuildingType.StoneQuarry || building.building.Type == BuildingType.Inventory || building.building.Type == BuildingType.FarmBerry)
    //         {
    //             for (int i = 0; i < building.workerWoodCutterRequired; i++)
    //             {
    //                 WorkerInstance worker = GetAvailableWorker();
    //                 if (worker != null)
    //                 {
    //                     AssignWorker(worker);
    //                 }
    //             }
    //         }
    //     }
    // }
}