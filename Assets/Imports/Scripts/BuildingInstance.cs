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

        [Header("Leveling Settings")] public int level;
        public int currentXP;
        public int xpToNextLevel;
        public int requiredWood;
        public int requiredStone;

        [Header("Wood Cutter")] public int workerWoodCutter;
        public int workerWoodCutterRequired;
        public int woodStorage;
        public int maxWoodStorage;

        [Header("Stone Quarry")] public int workerStoneQuarry;
        public int workerStoneQuarryRequired;
        public int stoneStorage;
        public int maxStoneStorage;

        [Header("Inventory")] public int workerInventory;
        public int workerInventoryRequired;
        public int inventoryStorageWOOD;
        public int inventoryStorageSTONE;
        public int maxInventoryStorage;

        [Header("House")] public int population;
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
            this.building = buildingData;
            this.position = gridPosition;
            this.level = 1;
            this.currentXP = 0;
            this.xpToNextLevel = 10;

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
                    break;

                case BuildingType.House:
                    requiredWood = 10;
                    requiredStone = 10;
                    maxPopulation = building.maxPopulation;
                    break;
                default:
                    Debug.LogError($"❌ Aucun sprite défini pour le type {building.Type} !");
                    break;
            }
        }
    }
}