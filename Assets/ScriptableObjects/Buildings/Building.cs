using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Building")]
public class Building : ScriptableObject
{
    public string name;
    public string description;
    public int age;
    public BuildingType type;
    public int height;
    public int width;
    [SerializeField] public Sprite screenBuilding;
    public TileBase[] constructionSprite;

    [Serializable]
    public class ResourceRequirement
    {
        public ResourceType resourceType;
        public int amount;
    }
    //
    // public int woodRequired;
    // public int stoneRequired;
    // public int berryRequired;

    public List<ResourceRequirement> resourceRequirements = new List<ResourceRequirement>();
    public List<ResourceRequirement> resourceRequirementForLVLUp = new List<ResourceRequirement>();
    
    
    public Dictionary<ResourceType, int> ResourcesRequiredForConstruction
    {
        get
        {
            var dictionary = new Dictionary<ResourceType, int>();
            foreach (var requirement in resourceRequirements)
            {
                dictionary[requirement.resourceType] = requirement.amount;
            }
            return dictionary;
        }
    }
    public Dictionary<ResourceType, int> ResourcesRequiredForUpgrade
    {
        get
        {
            var dictionary = new Dictionary<ResourceType, int>();
            foreach (var requirement in resourceRequirementForLVLUp)
            {
                dictionary[requirement.resourceType] = requirement.amount;
            }
            return dictionary;
        }
    }
    
    [Header("Wood Production Settings")]
    [SerializeField, HideInInspector] public int workerWoodCutter;
    [SerializeField, HideInInspector] public int workerWoodCutterRequired;
    [SerializeField, HideInInspector] public int woodPerSecond;
    [SerializeField, HideInInspector] public int woodStorage;
    [SerializeField, HideInInspector] public int maxWoodStorage;
    [SerializeField, HideInInspector] public int requiredWoodWoodCutter;
    [SerializeField, HideInInspector] public TileBase[] woodCutterSprite;
    
    [Header("Stone Production Settings")]
    [SerializeField, HideInInspector] public int workerStoneQuarry;
    [SerializeField, HideInInspector] public int workerStoneQuarryRequired;
    [SerializeField, HideInInspector] public int stonePerSecond;
    [SerializeField, HideInInspector] public int stoneStorage;
    [SerializeField, HideInInspector] public int maxStoneStorage;
    [SerializeField, HideInInspector] public TileBase[] stoneQuarrySprite;
    
    [Header("Inventory Settings")]
    [SerializeField, HideInInspector] public int workerInventory;
    [SerializeField, HideInInspector] public int workerInventoryRequired;
    [SerializeField, HideInInspector] public int totalWood;
    [SerializeField, HideInInspector] public int totalStone;
    [SerializeField, HideInInspector] public int maxStorage;
    [SerializeField, HideInInspector] public bool productionWorkerArrived;
    [SerializeField, HideInInspector] public TileBase[] inventorySprite;
    
    [Header("House Settings")]
    [SerializeField, HideInInspector] public int currentPopulation;
    [SerializeField, HideInInspector] public int maxPopulation;
    [SerializeField, HideInInspector] public int workerHouseRequired;
    [SerializeField, HideInInspector] public int requiredWoodHouse;
    [SerializeField, HideInInspector] public int berryStorageHouse;
    [SerializeField, HideInInspector] public TileBase[] houseSprite;
    
    [Header("Campfire Settings")] 
    [SerializeField, HideInInspector] public TileBase[] campfireSprite;
    
    [Header("Market Place Settings")]
    [SerializeField, HideInInspector] public TileBase[] marketPlaceSprite;
    [SerializeField, HideInInspector] public int workerMarketPlace;
    [SerializeField, HideInInspector] public int workerMarketPlaceRequired;
    [SerializeField, HideInInspector] public int woodStorageMarketPlace;
    [SerializeField, HideInInspector] public int stoneStorageMarketPlace;
    [SerializeField, HideInInspector] public int berryStorageMarketPlace;
    
    
    [Header("Farm Berry Settings")]
    [SerializeField, HideInInspector] public int workerFarmBerry;
    [SerializeField, HideInInspector] public int workerFarmBerryRequired;
    [SerializeField, HideInInspector] public int berryPerSecond;
    [SerializeField, HideInInspector] public int berryStorage;
    [SerializeField, HideInInspector] public int maxBerryStorage;
    [SerializeField, HideInInspector] public TileBase[] berryFarmSprite;
    
    [Header("Well Settings")]
    [SerializeField, HideInInspector] public int workerWell;
    [SerializeField, HideInInspector] public int workerWellRequired;
    [SerializeField, HideInInspector] public int waterPerSecond;
    [SerializeField, HideInInspector] public int waterStorage;
    [SerializeField, HideInInspector] public int maxWaterStorage;
    [SerializeField, HideInInspector] public TileBase[] wellSprite;
    
    [Header("Fishing Hut Settings")]
    [SerializeField, HideInInspector] public int workerFishingHut;
    [SerializeField, HideInInspector] public int workerFishingHutRequired;
    [SerializeField, HideInInspector] public int fishPerSecond;
    [SerializeField, HideInInspector] public int fishStorage;
    [SerializeField, HideInInspector] public int maxFishStorage;
    [SerializeField, HideInInspector] public TileBase[] fishingHutSprite;
    [Header("Forging Settings")]
    [SerializeField, HideInInspector] public int workerForging;
    [SerializeField, HideInInspector] public int workerForgingRequired;
    [SerializeField, HideInInspector] public int toolsPerSecond;
    [SerializeField, HideInInspector] public int toolsStorage;
    [SerializeField, HideInInspector] public int maxToolsStorage;
    
    [SerializeField, HideInInspector] public TileBase[] forgingSprite;
 
    [Header("Mineral Quarry Settings")]
    [SerializeField, HideInInspector] public int workerMineralQuarry;
    [SerializeField, HideInInspector] public int workerMineralQuarryRequired;
    [SerializeField, HideInInspector] public int mineralsPerSecond;
    [SerializeField, HideInInspector] public int mineralStorage;
    [SerializeField, HideInInspector] public int maxMineralStorage;
    [SerializeField, HideInInspector] public TileBase[] mineralQuarrySprite;

    [Header("Wheat Farm Settings")]
    [SerializeField, HideInInspector] public int workerWheatFarm;
    [SerializeField, HideInInspector] public int workerWheatFarmRequired;
    [SerializeField, HideInInspector] public int wheatPerSecond;
    [SerializeField, HideInInspector] public int wheatStorage;
    [SerializeField, HideInInspector] public int maxWheatStorage;
    [SerializeField, HideInInspector] public TileBase[] wheatFarmSprite;

    [Header("Wheat Field Settings")]
    [SerializeField, HideInInspector] public int wheatGrowthRate;
    [SerializeField, HideInInspector] public int maxWheatCapacity;
    [SerializeField, HideInInspector] public TileBase[] wheatFieldSprite;

    [Header("Wind Mill Settings")]
    [SerializeField, HideInInspector] public int workerWindMill;
    [SerializeField, HideInInspector] public int workerWindMillRequired;
    [SerializeField, HideInInspector] public int flourPerSecond;
    [SerializeField, HideInInspector] public int flourStorage;
    [SerializeField, HideInInspector] public int maxFlourStorage;
    [SerializeField, HideInInspector] public TileBase[] windMillSprite;

    [Header("Cow Pen Settings")]
    [SerializeField, HideInInspector] public int workerCowPen;
    [SerializeField, HideInInspector] public int workerCowPenRequired;
    [SerializeField, HideInInspector] public int milkPerSecond;
    [SerializeField, HideInInspector] public int milkStorage;
    [SerializeField, HideInInspector] public int maxMilkStorage;
    [SerializeField, HideInInspector] public TileBase[] cowPenSprite;

    [Header("Hen House Settings")]
    [SerializeField, HideInInspector] public int workerHenHouse;
    [SerializeField, HideInInspector] public int workerHenHouseRequired;
    [SerializeField, HideInInspector] public int eggsPerSecond;
    [SerializeField, HideInInspector] public int eggStorage;
    [SerializeField, HideInInspector] public int maxEggStorage;
    [SerializeField, HideInInspector] public TileBase[] henHouseSprite;

    [Header("Pig Pen Settings")]
    [SerializeField, HideInInspector] public int workerPigPen;
    [SerializeField, HideInInspector] public int workerPigPenRequired;
    [SerializeField, HideInInspector] public int meatPerSecond;
    [SerializeField, HideInInspector] public int meatStorage;
    [SerializeField, HideInInspector] public int maxMeatStorage;
    [SerializeField, HideInInspector] public TileBase[] pigPenSprite;
    
    [Header("In Construction Settings")]
    [SerializeField, HideInInspector] public TileBase[] inConstructionSprite;
        
    [Header("Path Settings")]
    [SerializeField, HideInInspector] public TileBase[] pathSprite;
    
    [Header("Ladder Settings")]
    [SerializeField, HideInInspector] public TileBase[] ladderSprite;
}