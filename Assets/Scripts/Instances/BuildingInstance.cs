using System;
using System.Collections.Generic;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Scripts
{
    public class BuildingInstance : MonoBehaviour
    {
        public Building building;
        public WorkerManager workerManager;
        public BuildingManager buildingManager;
        public Vector3 position;
        public Vector3Int gridPosition;
        public bool isUnderConstruction;
        public bool isActive;
        private SpriteRenderer spriteRenderer;
        
        
        [Header("Leveling Settings")]
        public int level;
        public int currentXP;
        public int xpToNextLevel;
        public int requiredWood;
        public int requiredStone;
        
        public bool workersArrived = false;
        
        public List<WorkerInstance> assignedWorkers = new List<WorkerInstance>();
        
        [Header("Wood Cutter")]
        public int workerWoodCutter;
        public int workerWoodCutterRequired;
        public int woodStorage;
        public int maxWoodStorage;
        
        [Header("Stone Quarry")]
        public int workerStoneQuarry;
        public int workerStoneQuarryRequired;
        public int stoneStorage;
        public int maxStoneStorage;
        
        [Header("Inventory")]
        public int workerInventory;
        public int workerInventoryRequired;
        public bool productionWorkersArrived;
        public int inventoryStorageWOOD;
        public int inventoryStorageSTONE;
        public int inventoryStorageBERRY;
        public int maxInventoryStorage;
        
        [Header("House")]
        public int currentPopulation;
        public int maxPopulation;
        public int berryStorageHouse;
        public int woodStorageHouse;
        public List<WorkerInstance> houseWorkers;
        
        [Header("Farm Berry")]
        public int workerFarmBerry;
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

            houseWorkers = new List<WorkerInstance>();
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
            
            this.building.currentPopulation = buildingData.currentPopulation;
            this.building.maxPopulation = buildingData.maxPopulation;
            
            this.gridPosition = gridPosition;
            this.position = transform.position;
            
            this.level = 1;
            this.currentXP = 0;
            this.xpToNextLevel = 10;
            
            this.currentPopulation = 0;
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
                    productionWorkersArrived = false;
                    break;
                
                case BuildingType.House:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxPopulation = building.maxPopulation;
                    houseWorkers = new List<WorkerInstance>();
                    berryStorageHouse = building.berryStorageHouse;
                    break;
                
                case BuildingType.FarmBerry:
                    requiredWood = 10;
                    requiredStone = 0;
                    maxBerryStorage = building.maxBerryStorage;
                    break;
                case BuildingType.Campfire:
                    requiredWood = 0;
                    requiredStone = 0;
                    break;
                default:
                    Debug.LogError($"❌ Aucun sprite défini pour le type {building.Type} !");
                    break;
            }
            // spriteRenderer.sortingLayerName = "Building";
        }
        
        public void Construct()
        {
            isUnderConstruction = false;
        }
        
    }
}