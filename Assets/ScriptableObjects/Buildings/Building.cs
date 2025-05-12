using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public class ToolResourceRequirement
{
    public ToolType toolType; // Type d'outil
    public List<ResourceRequirement> resourceRequirements = new List<ResourceRequirement>();
}

[Serializable]
public class ResourceRequirement
{
    public ResourceType resourceType;
    public int amount;
}

[CreateAssetMenu(menuName = "Building")]
public class Building : ScriptableObject
{
    public string name;
    public string description;
    public int age;
    public BuildingType type;
    public int height;
    public int width;
    //
    // public int woodRequired;
    // public int stoneRequired;
    // public int berryRequired;

    public List<ResourceRequirement> resourceRequirements = new List<ResourceRequirement>();
    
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
    
    [Header("Wood Production Settings")]
    [SerializeField, HideInInspector] public int workerWoodCutter;
    [SerializeField, HideInInspector] public int workerWoodCutterRequired;
    // [SerializeField, HideInInspector] public int woodPerSecond;
    [SerializeField, HideInInspector] public int woodStorage;
    [SerializeField, HideInInspector] public int maxWoodStorage;
    [SerializeField, HideInInspector] public int requiredWoodWoodCutter;
    [SerializeField, HideInInspector] public TileBase[] woodCutterSprite;
    
    [Header("Stone Production Settings")]
    [SerializeField, HideInInspector] public int workerStoneQuarry;
    [SerializeField, HideInInspector] public int workerStoneQuarryRequired;
    // [SerializeField, HideInInspector] public int stonePerSecond;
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
    
    [Header("Market Place Settings")]
    [SerializeField, HideInInspector] public TileBase[] marketPlaceSprite;
    [SerializeField, HideInInspector] public int workerMarketPlace;
    [SerializeField, HideInInspector] public int workerMarketPlaceRequired;
    
    [Header("Farm Berry Settings")]
    [SerializeField, HideInInspector] public int workerFarmBerry;
    [SerializeField, HideInInspector] public int workerFarmBerryRequired;
    [SerializeField, HideInInspector] public int berryStorage;
    [SerializeField, HideInInspector] public int maxBerryStorage;
    [SerializeField, HideInInspector] public TileBase[] berryFarmSprite;
    
    [Header("Water Collector Settings")]
    [SerializeField, HideInInspector] public int workerWaterCollector;
    [SerializeField, HideInInspector] public int workerWaterCollectorRequired;
    [SerializeField, HideInInspector] public int maxWaterCollectorStorage;
    [SerializeField, HideInInspector] public TileBase[] waterCollectorSprite;
    
    [Header("Forge Settings")]
    [SerializeField, HideInInspector] public int workerForge;
    [SerializeField, HideInInspector] public int workerForgeRequired;
    [SerializeField, HideInInspector] public int maxToolStorage;
    [SerializeField, HideInInspector] public TileBase[] forgeSprite;
    // [SerializeField, HideInInspector] public List<ToolResourceRequirement> toolResourceRequirements = new List<ToolResourceRequirement>();
}