using System;
using System.Collections.Generic;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Serialization;

namespace Scripts
{
    public class BuildingInstance : MonoBehaviour
    {
        public Building building;
        [FormerlySerializedAs("workerMove")] public Worker.WorkerManager workerManager;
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
        
        [Header("Market Place")]
        public int workerMarketPlace;
        public int workerMarketPlaceRequired;
        public int woodStorageMarketPlace;
        public int stoneStorageMarketPlace;
        public int berryStorageMarketPlace;
        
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
            // Référencer directement buildingData au lieu de créer une nouvelle instance
            this.building = buildingData;

            isUnderConstruction = true;

            // Initialisation des propriétés nécessaires
            this.gridPosition = gridPosition;
            this.position = transform.position;

            this.level = 1;
            this.currentXP = 0;
            this.xpToNextLevel = 10;

            this.currentPopulation = 0;
            this.maxPopulation = buildingData.maxPopulation;
            this.workerMarketPlace = buildingData.workerMarketPlace;
            this.workerMarketPlaceRequired = buildingData.workerMarketPlaceRequired;
            this.workerWoodCutter = buildingData.workerWoodCutter;
            this.workerWoodCutterRequired = buildingData.workerWoodCutterRequired;
            this.workerStoneQuarry = buildingData.workerStoneQuarry;
            this.workerStoneQuarryRequired = buildingData.workerStoneQuarryRequired;
            this.workerInventory = buildingData.workerInventory;
            this.workerInventoryRequired = buildingData.workerInventoryRequired;
            this.workerFarmBerry = buildingData.workerFarmBerry;
            this.workerFarmBerryRequired = buildingData.workerFarmBerryRequired;

            // Initialisation spécifique au type de bâtiment
            switch (buildingData.Type)
            {
                case BuildingType.MarketPlace:
                    requiredWood = 0;
                    requiredStone = 0;
                    break;
                
                case BuildingType.WoodCutter:
                    requiredWood = 10;
                    requiredStone = 0;
                    maxWoodStorage = buildingData.maxWoodStorage;
                    woodStorage = buildingData.woodStorage;
                    break;

                case BuildingType.StoneQuarry:
                    requiredWood = 0;
                    requiredStone = 10;
                    maxStoneStorage = buildingData.maxStoneStorage;
                    stoneStorage = buildingData.stoneStorage;
                    break;

                case BuildingType.Inventory:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxInventoryStorage = buildingData.maxStorage;
                    inventoryStorageWOOD = buildingData.totalWood;
                    productionWorkersArrived = false;
                    break;

                case BuildingType.House:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxPopulation = buildingData.maxPopulation;
                    houseWorkers = new List<WorkerInstance>();
                    berryStorageHouse = buildingData.berryStorageHouse;
                    break;

                case BuildingType.FarmBerry:
                    requiredWood = 10;
                    requiredStone = 0;
                    maxBerryStorage = buildingData.maxBerryStorage;
                    break;
            }
        }
                
        public void Construct()
        {
            isUnderConstruction = false;
        }
    }
}