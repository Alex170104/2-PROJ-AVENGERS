using System;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Imports.Scripts
{
    public class BuildingInstance : MonoBehaviour
    {
        public Building building;
        public BuildingManager buildingManager;
        public Vector3Int position;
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
        public int inventoryStorageWOOD;
        public int inventoryStorageSTONE;
        public int maxInventoryStorage;
        
        [Header("House")]
        public int population;
        public int maxPopulation;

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
            
            this.building.woodCutterSprite = buildingData.woodCutterSprite;
            this.building.stoneQuarrySprite = buildingData.stoneQuarrySprite;
            this.building.inventorySprite = buildingData.inventorySprite;
            this.building.houseSprite = buildingData.houseSprite;
            
            this.building.woodPerSecond = buildingData.woodPerSecond;
            this.building.stonePerSecond = buildingData.stonePerSecond;
            
            this.building.maxStorage = buildingData.maxStorage;
            
            this.building.maxWoodStorage = buildingData.maxWoodStorage;
            this.building.maxStoneStorage = buildingData.maxStoneStorage;
            
            this.position = gridPosition;
            this.level = 1;
            this.currentXP = 0;
            this.xpToNextLevel = 10;
            
            this.population = buildingData.population;
            this.maxPopulation = buildingData.maxPopulation;
            this.workerWoodCutter = buildingData.workerWoodCutter;
            this.workerWoodCutterRequired = buildingData.workerWoodCutterRequired;
            this.workerStoneQuarry = buildingData.workerStoneQuarry;
            this.workerStoneQuarryRequired = buildingData.workerStoneQuarryRequired;
            this.workerInventory = buildingData.workerInventory;
            this.workerInventoryRequired = buildingData.workerInventoryRequired;

            switch (building.Type)
            {
                case BuildingType.WoodCutter:
                    requiredWood = 10;
                    requiredStone = 0;
                    bool loop = true;
                    Debug.Log($"👷‍♂️ {workerWoodCutter} / {workerWoodCutterRequired} workers assigned to the Wood Cutter.");
                    while (loop)
                    {
                        if (workerWoodCutter < workerWoodCutterRequired)
                        {
                            if (population > 0)
                            {
                                population--;
                                workerWoodCutter++;
                                Debug.Log($"👷‍♂️ {workerWoodCutter} / {workerWoodCutterRequired} workers assigned to the Wood Cutter.");
                            }
                            else
                            {
                                loop = false;
                            }
                        }
                        else
                        {
                            loop = false;
                        }
                    }
                    //spriteRenderer.sprite = building.woodCutterSprite;
                    maxWoodStorage = building.maxWoodStorage;
                    break;

                case BuildingType.StoneQuarry:
                    requiredWood = 0;
                    requiredStone = 10;
                    //spriteRenderer.sprite = building.stoneQuarrySprite;
                    maxStoneStorage = building.maxStoneStorage;
                    break;
                
                case BuildingType.Inventory:
                    requiredWood = 10;
                    requiredStone = 10;
                    //spriteRenderer.sprite = building.inventorySprite;
                    maxInventoryStorage = building.maxStorage;
                    break;
                
                case BuildingType.House:
                    requiredWood = 10;
                    requiredStone = 10;
                    //spriteRenderer.sprite = building.houseSprite;
                    break;

                default:
                    Debug.LogError($"❌ Aucun sprite défini pour le type {building.Type} !");
                    break;
            }
        }
    }
}