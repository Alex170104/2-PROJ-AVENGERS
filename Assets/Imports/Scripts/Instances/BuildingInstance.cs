using System;
using System.Collections.Generic;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Imports.Scripts
{
    public class BuildingInstance : MonoBehaviour
    {
        public Building building;
        public WorkerManager workerManager;
        public BuildingManager buildingManager;
        public Vector3Int position;
        public bool isUnderConstruction;
        public bool isActive;
        private SpriteRenderer spriteRenderer;
        
        [Header("Leveling Settings")]
        public int level;
        public int currentXP;
        public int xpToNextLevel;
        public int requiredWood;
        public int requiredStone;
        
        [Header("Wood Cutter")]
        public int workerWoodCutter;
        public List<WorkerInstance> workerWoodCutterList = new List<WorkerInstance>();
        public int workerWoodCutterRequired;
        public int woodStorage;
        public int maxWoodStorage;
        
        [Header("Stone Quarry")]
        public int workerStoneQuarry;
        public List<WorkerInstance> workerStoneQuarryList = new List<WorkerInstance>();
        public int workerStoneQuarryRequired;
        public int stoneStorage;
        public int maxStoneStorage;
        
        [Header("Inventory")]
        public int workerInventory;
        public List<WorkerInstance> workerInventoryList = new List<WorkerInstance>();
        public int workerInventoryRequired;
        public int inventoryStorageWOOD;
        public int inventoryStorageSTONE;
        public int inventoryStorageBERRY;
        public int maxInventoryStorage;
        
        [Header("House")]
        public int population;
        public int populationWorkerHouse;
        public int maxPopulation;
        public int berryStorageHouse;
        
        [Header("Farm Berry")]
        public int workerFarmBerry;
        public List<WorkerInstance> workerFarmBerryList = new List<WorkerInstance>();
        public int workerFarmBerryRequired;
        public int berryStorage;
        public int maxBerryStorage;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.LogError("No SpriteRenderer found on the BuildingInstance!");
            }
        }
        
        public void Init(Building buildingData, Vector3Int gridPosition)
        {
            this.building = ScriptableObject.CreateInstance<Building>();
            this.building.Type = buildingData.Type;
            
            isUnderConstruction = true;
            
            this.building.woodCutterSprite = buildingData.woodCutterSprite;
            this.building.stoneQuarrySprite = buildingData.stoneQuarrySprite;
            this.building.inventorySprite = buildingData.inventorySprite;
            this.building.houseSprite = buildingData.houseSprite;
            this.building.berryFarmSprite = buildingData.berryFarmSprite;
            
            this.building.woodPerSecond = buildingData.woodPerSecond;
            this.building.stonePerSecond = buildingData.stonePerSecond;
            this.building.berryPerSecond = buildingData.berryPerSecond;
            
            this.building.maxStorage = buildingData.maxStorage;
            
            this.building.maxWoodStorage = buildingData.maxWoodStorage;
            this.building.maxStoneStorage = buildingData.maxStoneStorage;
            this.building.maxBerryStorage = buildingData.maxBerryStorage;
            
            this.position = gridPosition;
            this.level = 1;
            this.currentXP = 0;
            this.xpToNextLevel = 10;
            
            this.population = buildingData.population;
            this.populationWorkerHouse = buildingData.populationWorkerHouse;
            this.maxPopulation = buildingData.maxPopulation;
            this.workerWoodCutter = buildingData.workerWoodCutter;
            this.workerWoodCutterRequired = buildingData.workerWoodCutterRequired;
            this.workerStoneQuarry = buildingData.workerStoneQuarry;
            this.workerStoneQuarryRequired = buildingData.workerStoneQuarryRequired;
            this.workerInventory = buildingData.workerInventory;
            this.workerInventoryRequired = buildingData.workerInventoryRequired;
            this.workerFarmBerry = buildingData.workerFarmBerry;
            this.workerFarmBerryRequired = buildingData.workerFarmBerryRequired;

            switch (building.Type)
            {
                case BuildingType.WoodCutter:
                    requiredWood = 10;
                    requiredStone = 0;
                    Debug.Log($"👷‍♂️ {workerWoodCutter} / {workerWoodCutterRequired} workers assigned to the Wood Cutter.");
                     while (workerWoodCutter < workerWoodCutterRequired && population > 0)
                     {
                         population--;
                         foreach (var worker in workerManager.workers)
                         {
                             if (worker.workerType == WorkerType.WoodCutter)
                             {
                                 workerManager.workers.Remove(worker);
                                 break;
                             }
                         }
                         workerWoodCutterList.Add(new WorkerInstance());
                         workerWoodCutter++;
                         Debug.Log($"👷‍♂️ {workerWoodCutter} / {workerWoodCutterRequired} workers assigned to the Wood Cutter.");
                     }
                    // spriteRenderer.sprite = building.woodCutterSprite;
                    maxWoodStorage = building.maxWoodStorage;
                    woodStorage = building.woodStorage;
                    break;

                case BuildingType.StoneQuarry:
                    requiredWood = 0;
                    requiredStone = 10;
                    maxStoneStorage = building.maxStoneStorage;
                    stoneStorage = building.stoneStorage;
                    break;

                case BuildingType.Inventory:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxInventoryStorage = building.maxStorage;
                    inventoryStorageWOOD = building.totalWood;
                    break;
                
                case BuildingType.House:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxPopulation = building.maxPopulation;
                    berryStorageHouse = building.berryStorageHouse;
                    break;
                
                case BuildingType.FarmBerry:
                    requiredWood = 10;
                    requiredStone = 0;
                    maxBerryStorage = building.maxBerryStorage;
                    break;

                default:
                    Debug.LogError($"❌ Aucun sprite défini pour le type {building.Type} !");
                    break;
            }
        }
        
        public void Construct()
        {
            isUnderConstruction = false;
        }
        
    }
}