using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace Scripts
{
    [Serializable]
    public class ResourceAmount
    {
        public ResourceType resourceType;
        public int amount;
    }
    
    public class BuildingInstance : MonoBehaviour
    {
        public Building building;
        [FormerlySerializedAs("workerMove")] public Worker.WorkerManager workerManager;
        public BuildingManager buildingManager;
        public List<Vector3Int> positions = new List<Vector3Int>();
        public bool isUnderConstruction;
        public bool isActive;
        private SpriteRenderer spriteRenderer;

        [Header("Leveling Settings")] public int level;
        public int currentXP;
        public int xpToNextLevel;

        public Dictionary<ResourceType, int> ResourcesRequiredForConstruction = new Dictionary<ResourceType, int>();
        public Dictionary<ResourceType, int> ResourcesRequiredForUpgrade = new Dictionary<ResourceType, int>();
        public Dictionary<ResourceType, int> InventoryStorage = new Dictionary<ResourceType, int>();
        
        public int ResourcesPerSecond;

        public List<WorkerInstance> assignedWorkers = new List<WorkerInstance>();

        [Header("Market Place")] public int workerMarketPlaceRequired;

        [Header("Wood Cutter")] public int workerWoodCutterRequired;
        public int maxWoodStorage;

        [Header("Stone Quarry")] public int workerStoneQuarryRequired;
        public int stoneStorage;
        public int maxStoneStorage;

        [Header("Inventory")] public int maxInventoryStorage;

        [Header("House")] public int currentPopulation;
        public int maxPopulation;

        [Header("Farm Berry")] public int workerFarmBerryRequired;
        public int berryStorage;
        public int maxBerryStorage;

        [Header("Well")] public int workerWell;
        public int waterStorage;
        public int maxWaterStorage;
        public int waterPerSecond;
        public int workerWellRequired;

        [Header("Forging")] public int workerForging;
        public int forgingStorage;
        public int maxForgingStorage;
        public int forgingPerSecond;
        public int maxToolStorage;
        public int workerForgeRequired;

        [Header("Fishing Hut")] public int workerFishingHut;
        public int fishStorage;
        public int maxFishStorage;
        public int fishPerSecond;

        [Header("Mineral Quarry")] public int workerMineralQuarry;
        public int mineralStorage;
        public int maxMineralStorage;
        public int workerMineralQuarryRequired;

        [Header("Wheat Farm")] public int workerWheatFarm;
        public int wheatStorage;
        public int maxWheatStorage;
        public int workerWheatFarmRequired;

        [Header("Wheat Field")] public int wheatGrowthRate;
        public int maxWheatCapacity;

        [Header("Wind Mill")] public int workerWindMill;
        public int breadStorage;
        public int maxBreadStorage;
        public int workerWindMillRequired;

        [Header("Cow Pen")] public int workerCowPen;
        public int milkStorage;
        public int maxMilkStorage;
        public int workerCowPenRequired;

        [Header("Hen House")] public int workerHenHouse;
        public int eggStorage;
        public int maxEggStorage;
        public int workerHenHouseRequired;

        [Header("Pig Pen")] public int workerPigPen;
        public int meatStorage;
        public int maxMeatStorage;
        public int workerPigPenRequired;
        
        [Header("In Construction")] private Dictionary<BuildingType, Action> buildingTypeInitializers;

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

            for (int i = 0; i < buildingData.height; i++)
            {
                for (int j = 0; j < buildingData.width; j++)
                {
                    positions.Add(gridPosition + Vector3Int.up * i + Vector3Int.right * j);
                }
            }

            level = 1;
            currentXP = 0;
            xpToNextLevel = 100;
            
            
            workerMarketPlaceRequired = buildingData.workerMarketPlaceRequired;
            workerWoodCutterRequired = buildingData.workerWoodCutterRequired;
            workerStoneQuarryRequired = buildingData.workerStoneQuarryRequired;
            workerFarmBerryRequired = buildingData.workerFarmBerryRequired;
            workerWindMillRequired = buildingData.workerWindMillRequired;
            workerCowPenRequired = buildingData.workerCowPenRequired;
            workerHenHouseRequired = buildingData.workerHenHouseRequired;
            workerPigPenRequired = buildingData.workerPigPenRequired;
            workerMineralQuarryRequired = buildingData.workerMineralQuarryRequired;
            workerFishingHut = buildingData.workerFishingHutRequired;
            workerWheatFarmRequired = buildingData.workerWheatFarmRequired;
            workerForgeRequired = buildingData.workerForgingRequired;
            workerWellRequired = buildingData.workerWellRequired;
            ResourcesRequiredForUpgrade = buildingData.ResourcesRequiredForUpgrade;
            
            currentPopulation = 0;
            maxPopulation = buildingData.maxPopulation;
            
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                InventoryStorage[resource] = 0;
            }

            // Initialisation spécifique au type de bâtiment
            switch (buildingData.type)
            {
                case BuildingType.WoodCutter:
                    maxWoodStorage = buildingData.maxWoodStorage;
                    ResourcesPerSecond = buildingData.woodPerSecond;
                    break;

                case BuildingType.StoneQuarry:
                    maxStoneStorage = buildingData.maxStoneStorage;
                    ResourcesPerSecond = buildingData.stonePerSecond;
                    
                    break;

                case BuildingType.Inventory:
                    maxInventoryStorage = buildingData.maxStorage;
                    break;

                case BuildingType.House:
                    maxPopulation = buildingData.maxPopulation;
                    break;

                case BuildingType.FarmBerry:
                    maxBerryStorage = buildingData.maxBerryStorage;
                    ResourcesPerSecond = buildingData.berryPerSecond;
                    break;

                case BuildingType.Forgery:
                    maxToolStorage = buildingData.maxToolsStorage;
                    break;
                case BuildingType.Well:
                    ResourcesPerSecond = buildingData.waterPerSecond;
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
        // Dans `BuildingInstance.cs`
        public void RemoveWorker(WorkerInstance worker)
        {
            var toRemove = assignedWorkers.Find(w => w == worker || w.workerName == worker.workerName);
            if (toRemove != null)
            {
                assignedWorkers.Remove(toRemove);
                Debug.Log($"Worker {worker.workerName} retiré du bâtiment {name}.");
                Debug.Log($"Liste des workers après suppression : {string.Join(", ", assignedWorkers.ConvertAll(w => w.workerName))}");
            }
            else
            {
                Debug.LogWarning($"Le worker {worker.workerName} n'est pas trouvé dans {name}.");
            }
        }
    }
}