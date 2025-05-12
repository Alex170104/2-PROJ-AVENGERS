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
        public Dictionary<ResourceType, int> inventoryStorage = new Dictionary<ResourceType, int>();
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

        [Header("Well")]
        public int workerWell;
        public int workerWellRequired;
        public int waterStorage;
        public int maxWaterStorage;
        public int waterPerSecond;

        [Header("Forging")]
        public int workerForging;
        public int workerForgingRequired;
        public int forgingStorage;
        public int maxForgingStorage;
        public int forgingPerSecond;

        [Header("Fishing Hut")]
        public int workerFishingHut;
        public int workerFishingHutRequired;
        public int fishStorage;
        public int maxFishStorage;
        public int fishPerSecond;
        
        [Header("Mineral Quarry")]
        public int workerMineralQuarry;
        public int workerMineralQuarryRequired;
        public int mineralStorage;
        public int maxMineralStorage;

        [Header("Wheat Farm")]
        public int workerWheatFarm;
        public int workerWheatFarmRequired;
        public int wheatStorage;
        public int maxWheatStorage;

        [Header("Wheat Field")]
        public int wheatGrowthRate;
        public int maxWheatCapacity;

        [Header("Wind Mill")]
        public int workerWindMill;
        public int workerWindMillRequired;
        public int flourStorage;
        public int maxFlourStorage;

        [Header("Cow Pen")]
        public int workerCowPen;
        public int workerCowPenRequired;
        public int milkStorage;
        public int maxMilkStorage;

        [Header("Hen House")]
        public int workerHenHouse;
        public int workerHenHouseRequired;
        public int eggStorage;
        public int maxEggStorage;

        [Header("Pig Pen")]
        public int workerPigPen;
        public int workerPigPenRequired;
        public int meatStorage;
        public int maxMeatStorage;
        
        [Header("In Construction")]
        

        private Dictionary<BuildingType, Action> buildingTypeInitializers;

        private void Start()
        {
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                inventoryStorage[resource] = 0;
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

            buildingTypeInitializers = new Dictionary<BuildingType, Action>
            {
                {
                    BuildingType.MarketPlace, () =>
                    {
                        requiredWood = 0;
                        requiredStone = 0;
                    }
                },
                {
                    BuildingType.WoodCutter, () =>
                    {
                        requiredWood = 10;
                        requiredStone = 0;
                        maxWoodStorage = building.maxWoodStorage;
                        woodStorage = building.woodStorage;
                    }
                },
                {
                    BuildingType.StoneQuarry, () =>
                    {
                        requiredWood = 0;
                        requiredStone = 10;
                        maxStoneStorage = building.maxStoneStorage;
                        stoneStorage = building.stoneStorage;
                    }
                },
                {
                    BuildingType.Inventory, () =>
                    {
                        requiredWood = 10;
                        requiredStone = 10;
                        maxInventoryStorage = building.maxStorage;
                        productionWorkersArrived = false;
                    }
                },
                {
                    BuildingType.House, () =>
                    {
                        requiredWood = 10;
                        requiredStone = 10;
                        maxPopulation = building.maxPopulation;
                        houseWorkers = new List<WorkerInstance>();
                        berryStorageHouse = building.berryStorageHouse;
                    }
                },
                {
                    BuildingType.FarmBerry, () =>
                    {
                        requiredWood = 10;
                        requiredStone = 0;
                        maxBerryStorage = building.maxBerryStorage;
                    }
                },
                {
                    BuildingType.Well, () =>
                    {
                        requiredWood = 5;
                        requiredStone = 5;
                        maxWaterStorage = building.maxWaterStorage;
                        waterStorage = building.waterStorage;
                    }
                },
                {
                    BuildingType.FishingHut, () =>
                    {
                        requiredWood = 15;
                        requiredStone = 5;
                        maxFishStorage = building.maxFishStorage;
                        fishStorage = building.fishStorage;
                    }
                },
                {
                    BuildingType.Forgery, () =>
                    {
                        requiredWood = 20;
                        requiredStone = 15;
                        maxForgingStorage = building.maxToolsStorage;
                        forgingStorage = building.toolsStorage;
                        forgingPerSecond = building.toolsPerSecond;
                    }
                },
                {
                    BuildingType.MineralQuerry, () =>
                    {
                        requiredWood = 20;
                        requiredStone = 20;
                        maxMineralStorage = building.maxMineralStorage;
                        mineralStorage = building.mineralStorage;
                    }
                },
                {
                    BuildingType.WheatFarm, () =>
                    {
                        requiredWood = 15;
                        requiredStone = 10;
                        maxWheatStorage = building.maxWheatStorage;
                        wheatStorage = building.wheatStorage;
                    }
                },
                {
                    BuildingType.WheatField, () =>
                    {
                        requiredWood = 10;
                        requiredStone = 5;
                        maxWheatCapacity = building.maxWheatCapacity;
                    }
                },
                {
                    BuildingType.WindMill, () =>
                    {
                        requiredWood = 25;
                        requiredStone = 15;
                        maxFlourStorage = building.maxFlourStorage;
                        flourStorage = building.flourStorage;
                    }
                },
                {
                    BuildingType.CowPen, () =>
                    {
                        requiredWood = 30;
                        requiredStone = 20;
                        maxMilkStorage = building.maxMilkStorage;
                        milkStorage = building.milkStorage;
                    }
                },
                {
                    BuildingType.HenHouse, () =>
                    {
                        requiredWood = 20;
                        requiredStone = 10;
                        maxEggStorage = building.maxEggStorage;
                        eggStorage = building.eggStorage;
                    }
                },
                {
                    BuildingType.PigPen, () =>
                    {
                        requiredWood = 35;
                        requiredStone = 25;
                        maxMeatStorage = building.maxMeatStorage;
                        meatStorage = building.meatStorage;
                    }
                },
                {
                    BuildingType.inConstruction, () =>
                    {
                        requiredWood = 0;
                        requiredStone = 0;
                    }
                }
            };
        }

        public void Init(Building buildingData, Vector3Int gridPosition)
        {
            building = buildingData;
            isUnderConstruction = true;
            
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

            if (buildingTypeInitializers.TryGetValue(buildingData.type, out var initializer))
            {
                initializer.Invoke();
            }
            else
            {
                Debug.LogError($"Type de bâtiment non pris en charge : {buildingData.type}");
            }
        }

        public void Construct()
        {
            isUnderConstruction = false;
        }
    }
}