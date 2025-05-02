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
}