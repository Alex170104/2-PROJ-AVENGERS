using System;
using System.Collections.Generic;
using ResourcesManagement;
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
        public List<Vector3Int> positions = new List<Vector3Int>();
        public bool isUnderConstruction;
        public bool isActive;
        private SpriteRenderer spriteRenderer;
        
        
        
        [Header("Leveling Settings")]
        public int level;
        public int currentXP;
        public int xpToNextLevel;
        public int requiredWood;
        public int requiredStone;
        // public Dictionary<ResourceType, int> ResourcesRequiredForConstruction = new Dictionary<ResourceType, int>();
        
        public Dictionary<ResourceType, int> ResourcesRequiredForConstruction = new Dictionary<ResourceType, int>();
        public Dictionary<ResourceType, int> InventoryStorage = new Dictionary<ResourceType, int>();
        
        public List<WorkerInstance> assignedWorkers = new List<WorkerInstance>();
        
        [Header("Market Place")]
        public int workerMarketPlace;
        public int workerMarketPlaceRequired;
        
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
        public int maxInventoryStorage;
        
        [Header("House")]
        public int currentPopulation;
        public int maxPopulation;
        public List<WorkerInstance> houseWorkers;
        
        [Header("Farm Berry")]
        public int workerFarmBerry;
        public int workerFarmBerryRequired;
        public int berryStorage;
        public int maxBerryStorage;

        private void Start()
        {
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                InventoryStorage[resource] = 0;
                ResourcesRequiredForConstruction[resource] = 0;
            }
        }
        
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
            building = buildingData;

            // Initialisation des propriétés nécessaires
            if (buildingData.type == BuildingType.House)
            {
                buildingData.height = 4;
                buildingData.width = 4;
            }
            else if (buildingData.type == BuildingType.MarketPlace)
            {
                buildingData.height = 4;
                buildingData.width = 8;
            }
            else
            {
                buildingData.height = 5;
                buildingData.width = 5;
            }

            for (int i = 0; i < buildingData.height; i++)
            {
                for (int j = 0; j < buildingData.width; j++)
                {
                    positions.Add(gridPosition + Vector3Int.up * i + Vector3Int.right * j);
                }
            }
            
            level = 1;
            currentXP = 0;
            xpToNextLevel = 10;

            currentPopulation = 0;
            maxPopulation = buildingData.maxPopulation;
            workerMarketPlace = buildingData.workerMarketPlace;
            workerMarketPlaceRequired = buildingData.workerMarketPlaceRequired;
            workerWoodCutter = buildingData.workerWoodCutter;
            workerWoodCutterRequired = buildingData.workerWoodCutterRequired;
            workerStoneQuarry = buildingData.workerStoneQuarry;
            workerStoneQuarryRequired = buildingData.workerStoneQuarryRequired;
            workerInventory = buildingData.workerInventory;
            workerInventoryRequired = buildingData.workerInventoryRequired;
            workerFarmBerry = buildingData.workerFarmBerry;
            workerFarmBerryRequired = buildingData.workerFarmBerryRequired;

            // Initialisation spécifique au type de bâtiment
            switch (buildingData.type)
            {
                case BuildingType.MarketPlace:
                    requiredWood = 0;
                    requiredStone = 0;
                    InventoryStorage[ResourceType.Wood] = 100;
                    InventoryStorage[ResourceType.Stone] = 100;
                    InventoryStorage[ResourceType.Berry] = 100;
                    break;
                
                case BuildingType.WoodCutter:
                    requiredWood = 10;
                    requiredStone = 0;
                    maxWoodStorage = buildingData.maxWoodStorage;
                    woodStorage = buildingData.woodStorage;
                    ResourcesRequiredForConstruction[ResourceType.Wood] = 20;
                    break;

                case BuildingType.StoneQuarry:
                    requiredWood = 0;
                    requiredStone = 10;
                    maxStoneStorage = buildingData.maxStoneStorage;
                    stoneStorage = buildingData.stoneStorage;
                    ResourcesRequiredForConstruction[ResourceType.Wood] = 20;
                    
                    break;

                case BuildingType.Inventory:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxInventoryStorage = buildingData.maxStorage;
                    ResourcesRequiredForConstruction[ResourceType.Wood] = 15;
                    break;

                case BuildingType.House:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxPopulation = buildingData.maxPopulation;
                    houseWorkers = new List<WorkerInstance>();
                    ResourcesRequiredForConstruction[ResourceType.Wood] = 10;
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