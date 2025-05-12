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
        public Dictionary<ToolType, int> ToolStorage = new Dictionary<ToolType, int>();
        
        public List<WorkerInstance> assignedWorkers = new List<WorkerInstance>();
        
        [Header("Market Place")]
        public int workerMarketPlaceRequired;
        
        [Header("Wood Cutter")]
        public int workerWoodCutterRequired;
        public int maxWoodStorage;
        
        [Header("Stone Quarry")]
        public int workerStoneQuarryRequired;
        public int stoneStorage;
        public int maxStoneStorage;
        
        [Header("Inventory")]
        public int maxInventoryStorage;
        
        [Header("House")]
        public int currentPopulation;
        public int maxPopulation;
        
        [Header("Farm Berry")]
        public int workerFarmBerryRequired;
        public int berryStorage;
        public int maxBerryStorage;
        
        [Header("Forge")]
        public int workerForgeRequired;
        public int maxToolStorage;

        private void Start()
        {
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                InventoryStorage[resource] = 0;
                // ResourcesRequiredForConstruction[resource] = 0;
            }
        }
        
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
            workerMarketPlaceRequired = buildingData.workerMarketPlaceRequired;
            workerWoodCutterRequired = buildingData.workerWoodCutterRequired;
            workerStoneQuarryRequired = buildingData.workerStoneQuarryRequired;
            workerFarmBerryRequired = buildingData.workerFarmBerryRequired;
            workerForgeRequired = buildingData.workerForgeRequired;

            // Initialisation spécifique au type de bâtiment
            switch (buildingData.type)
            {
                case BuildingType.WoodCutter:
                    maxWoodStorage = buildingData.maxWoodStorage;
                    break;

                case BuildingType.StoneQuarry:
                    maxStoneStorage = buildingData.maxStoneStorage;
                    
                    break;

                case BuildingType.Inventory:
                    maxInventoryStorage = buildingData.maxStorage;
                    break;

                case BuildingType.House:
                    maxPopulation = buildingData.maxPopulation;
                    break;

                case BuildingType.FarmBerry:
                    maxBerryStorage = buildingData.maxBerryStorage;
                    break;
                
                case BuildingType.Forge:
                    maxToolStorage = buildingData.maxToolStorage;
                    break;
            }
        }
        
        public bool HasResource(ResourceType resourceType, int amount)
        {
            return InventoryStorage.ContainsKey(resourceType) && InventoryStorage[resourceType] >= amount;
        }

        public void RemoveResource(ResourceType resourceType, int amount)
        {
            if (InventoryStorage.ContainsKey(resourceType))
                InventoryStorage[resourceType] -= amount;
        }

        public void AddResource(ResourceType resourceType, int amount)
        {
            if (!InventoryStorage.ContainsKey(resourceType))
                InventoryStorage[resourceType] = 0;
            InventoryStorage[resourceType] += amount;
        }
        
        
        public void AddTool(ToolType toolType, int amount)
        {
            if (!ToolStorage.ContainsKey(toolType))
                ToolStorage[toolType] = 0;
            ToolStorage[toolType] += amount;
        }

        public void RemoveTool(ToolType toolType, int amount)
        {
            if (ToolStorage.ContainsKey(toolType))
                ToolStorage[toolType] -= amount;
        }

        public bool HasTool(ToolType toolType, int amount)
        {
            return ToolStorage.ContainsKey(toolType) && ToolStorage[toolType] >= amount;
        }
    }
}