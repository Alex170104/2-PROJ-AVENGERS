using System;
using System.Collections.Generic;
using Scripts.PRODUCTION_Buildings;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Scripts
{
    [CustomEditor(typeof(Building))]
    public class BuildingEditor : Editor
    {
        private Dictionary<BuildingType, System.Action<Building>> buildingTypeActions;

        private void OnEnable()
        {
            buildingTypeActions = new Dictionary<BuildingType, System.Action<Building>>
            {
                {
                    BuildingType.MarketPlace, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🏪 Market Place Settings", EditorStyles.boldLabel);
                        building.woodStorageMarketPlace = EditorGUILayout.IntField("Wood Storage", building.woodStorageMarketPlace);
                        building.stoneStorageMarketPlace = EditorGUILayout.IntField("Stone Storage", building.stoneStorageMarketPlace);
                        building.berryStorageMarketPlace = EditorGUILayout.IntField("Berry Storage", building.berryStorageMarketPlace);

                        DisplayTileBaseArray("Sprite MarketPlace", ref building.marketPlaceSprite);
                        building.workerMarketPlaceRequired = EditorGUILayout.IntField("Worker Market Place Required", building.workerMarketPlaceRequired);
                    }
                },
                {
                    BuildingType.Well , building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("💧 Well Settings", EditorStyles.boldLabel);
                        building.waterStorage = EditorGUILayout.IntField("Water Storage", building.waterStorage);
                        building.maxWaterStorage = EditorGUILayout.IntField("Max Water Storage", building.maxWaterStorage);
                        building.waterPerSecond = EditorGUILayout.IntField("Water Per Second", building.waterPerSecond);
                        DisplayTileBaseArray("Sprite Well", ref building.wellSprite);
                        building.workerWellRequired = EditorGUILayout.IntField("Worker Well Required", building.workerWellRequired);
                    }
                },
                {
                    BuildingType.FarmBerry, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🍓 Farm Berry Settings", EditorStyles.boldLabel);
                        building.berryPerSecond = EditorGUILayout.IntField("Berry Per Second", building.berryPerSecond);
                        building.berryStorage = EditorGUILayout.IntField("Berry Storage", building.berryStorage);
                        building.maxBerryStorage = EditorGUILayout.IntField("Max Berry Storage", building.maxBerryStorage);
                        DisplayTileBaseArray("Sprite Farm Berry", ref building.berryFarmSprite);
                        building.workerFarmBerryRequired = EditorGUILayout.IntField("Worker Farm Berry Required", building.workerFarmBerryRequired);
                    }
                },
                {
                    BuildingType.FishingHut, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🎣 Fishing Hut Settings", EditorStyles.boldLabel);
                        building.fishPerSecond = EditorGUILayout.IntField("Fish Per Second", building.fishPerSecond);
                        building.fishStorage = EditorGUILayout.IntField("Fish Storage", building.fishStorage);
                        building.maxFishStorage = EditorGUILayout.IntField("Max Fish Storage", building.maxFishStorage);
                        DisplayTileBaseArray("Sprite Fishing Hut", ref building.fishingHutSprite);
                        building.workerFishingHutRequired = EditorGUILayout.IntField("Worker Fishing Hut Required", building.workerFishingHutRequired);
                        
                    }
                },
                {
                    BuildingType.Forgery, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("⚒️ Forgery Settings", EditorStyles.boldLabel);
                        building.toolsPerSecond = EditorGUILayout.IntField("Tools Storage", building.toolsPerSecond);
                        building.toolsStorage = EditorGUILayout.IntField("Tools Storage", building.toolsStorage);
                        building.maxToolsStorage = EditorGUILayout.IntField("Max Tools Storage", building.maxToolsStorage);
                        DisplayTileBaseArray("Sprite Forgery", ref building.forgingSprite);
                        building.workerForgingRequired = EditorGUILayout.IntField("Worker Forging Required", building.workerForgingRequired);
                    }
                },
                {
                    BuildingType.WoodCutter, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🌳 Wood Production Settings", EditorStyles.boldLabel);
                        building.woodPerSecond = EditorGUILayout.IntField("Wood Per Second", building.woodPerSecond);
                        building.woodStorage = EditorGUILayout.IntField("Wood Storage", building.woodStorage);
                        building.maxWoodStorage = EditorGUILayout.IntField("Max Wood Storage", building.maxWoodStorage);

                        DisplayTileBaseArray("Sprite WoodCutter", ref building.woodCutterSprite);
                        building.workerWoodCutterRequired = EditorGUILayout.IntField("Worker Wood Cutter Required", building.workerWoodCutterRequired);
                    }
                },
                {
                    BuildingType.StoneQuarry, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🪨 Stone Production Settings", EditorStyles.boldLabel);
                        building.stonePerSecond = EditorGUILayout.IntField("Stone Per Second", building.stonePerSecond);
                        building.stoneStorage = EditorGUILayout.IntField("Stone Storage", building.stoneStorage);
                        building.maxStoneStorage = EditorGUILayout.IntField("Max Stone Storage", building.maxStoneStorage);

                        DisplayTileBaseArray("Sprite Stone Quarry", ref building.stoneQuarrySprite);
                        building.workerStoneQuarryRequired = EditorGUILayout.IntField("Worker Stone Quarry Required", building.workerStoneQuarryRequired);
                    }
                },
                {
                    BuildingType.Inventory, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("📦 Inventory Settings", EditorStyles.boldLabel);
                        building.totalWood = EditorGUILayout.IntField("Total Wood", building.totalWood);
                        building.totalStone = EditorGUILayout.IntField("Total Stone", building.totalStone);
                        building.maxStorage = EditorGUILayout.IntField("Max Inventory Storage", building.maxStorage);

                        DisplayTileBaseArray("Sprite Inventory", ref building.inventorySprite);
                        building.workerInventoryRequired = EditorGUILayout.IntField("Worker Inventory Required", building.workerInventoryRequired);
                    }
                },
                {
                    BuildingType.House, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🏠 House Settings", EditorStyles.boldLabel);
                        building.currentPopulation = EditorGUILayout.IntField("Population", building.currentPopulation);
                        building.maxPopulation = EditorGUILayout.IntField("Max Population", building.maxPopulation);
                        building.berryStorageHouse = EditorGUILayout.IntField("Berry Storage", building.berryStorageHouse);

                        DisplayTileBaseArray("Sprite House", ref building.houseSprite);
                    }
                },
                {
                    BuildingType.WindMill, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🌬️ Wind Mill Settings", EditorStyles.boldLabel);
                        building.flourPerSecond = EditorGUILayout.IntField("Flour Per Second", building.flourPerSecond);
                        building.flourStorage = EditorGUILayout.IntField("Flour Storage", building.flourStorage);
                        building.maxFlourStorage = EditorGUILayout.IntField("Max Flour Storage", building.maxFlourStorage);
                        DisplayTileBaseArray("Sprite Wind Mill", ref building.windMillSprite);
                        building.workerWindMillRequired = EditorGUILayout.IntField("Worker Wind Mill Required", building.workerWindMillRequired);
                    }
                },
                {
                    BuildingType.CowPen, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🐄 Cow Pen Settings", EditorStyles.boldLabel);
                        building.milkPerSecond = EditorGUILayout.IntField("Milk Per Second", building.milkPerSecond);
                        building.milkStorage = EditorGUILayout.IntField("Milk Storage", building.milkStorage);
                        building.maxMilkStorage = EditorGUILayout.IntField("Max Milk Storage", building.maxMilkStorage);
                        DisplayTileBaseArray("Sprite Cow Pen", ref building.cowPenSprite);
                        building.workerCowPenRequired = EditorGUILayout.IntField("Worker Cow Pen Required", building.workerCowPenRequired);
                    }
                },
                {
                    BuildingType.HenHouse, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🐔 Hen House Settings", EditorStyles.boldLabel);
                        building.eggsPerSecond = EditorGUILayout.IntField("Eggs Per Second", building.eggsPerSecond);
                        building.eggStorage = EditorGUILayout.IntField("Egg Storage", building.eggStorage);
                        building.maxEggStorage = EditorGUILayout.IntField("Max Egg Storage", building.maxEggStorage);
                        DisplayTileBaseArray("Sprite Hen House", ref building.henHouseSprite);
                        building.workerHenHouseRequired = EditorGUILayout.IntField("Worker Hen House Required", building.workerHenHouseRequired);
                    }
                },
                {
                    BuildingType.PigPen, building =>
                    {
                        EditorGUILayout.Space();
                        EditorGUILayout.LabelField("🐖 Pig Pen Settings", EditorStyles.boldLabel);
                        building.meatPerSecond = EditorGUILayout.IntField("Meat Per Second", building.meatPerSecond);
                        building.meatStorage = EditorGUILayout.IntField("Meat Storage", building.meatStorage);
                        building.maxMeatStorage = EditorGUILayout.IntField("Max Meat Storage", building.maxMeatStorage);
                        DisplayTileBaseArray("Sprite Pig Pen", ref building.pigPenSprite);
                        building.workerPigPenRequired = EditorGUILayout.IntField("Worker Pig Pen Required", building.workerPigPenRequired);
                    }
                },
                {
                    BuildingType.MineralQuerry, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("⛏️ Mineral Quarry Settings", EditorStyles.boldLabel);
                        buildingInstance.mineralsPerSecond = EditorGUILayout.IntField("Minerals Per Second", buildingInstance.mineralsPerSecond);
                        buildingInstance.mineralStorage = EditorGUILayout.IntField("Mineral Storage", buildingInstance.mineralStorage);
                        buildingInstance.maxMineralStorage = EditorGUILayout.IntField("Max Mineral Storage", buildingInstance.maxMineralStorage);
                        buildingInstance.workerMineralQuarryRequired = EditorGUILayout.IntField("Worker Mineral Quarry Required", buildingInstance.workerMineralQuarryRequired);
                        DisplayTileBaseArray("Sprite Mineral Quarry", ref buildingInstance.mineralQuarrySprite);
                    }
                },
                {
                    BuildingType.WheatFarm, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🌾 Wheat Farm Settings", EditorStyles.boldLabel);
                        buildingInstance.wheatStorage = EditorGUILayout.IntField("Wheat Storage", buildingInstance.wheatStorage);
                        buildingInstance.maxWheatStorage = EditorGUILayout.IntField("Max Wheat Storage", buildingInstance.maxWheatStorage);
                        DisplayTileBaseArray("Sprite Wheat Farm", ref buildingInstance.wheatFarmSprite);
                    }
                },
                {
                    BuildingType.WheatField, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🌱 Wheat Field Settings", EditorStyles.boldLabel);
                        buildingInstance.wheatGrowthRate = EditorGUILayout.IntField("Wheat Growth Rate", buildingInstance.wheatGrowthRate);
                        buildingInstance.maxWheatCapacity = EditorGUILayout.IntField("Max Wheat Capacity", buildingInstance.maxWheatCapacity);
                        DisplayTileBaseArray("Sprite Wheat Field", ref buildingInstance.wheatFieldSprite);
                    }
                },
                {
                    BuildingType.InConstruction, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("in Construction Settings", EditorStyles.boldLabel);
                        DisplayTileBaseArray("In Construction tiles", ref buildingInstance.inConstructionSprite);
                    }
                },
                {
                    BuildingType.Path, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🛤️ Path Settings", EditorStyles.boldLabel);
                        DisplayTileBaseArray("Sprite Path", ref buildingInstance.pathSprite);
                    }
                },
                {
                    BuildingType.Ladder, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🪜 Ladder Settings", EditorStyles.boldLabel);
                        DisplayTileBaseArray("Sprite Ladder", ref buildingInstance.ladderSprite);
                    }
                },
                {
                    BuildingType.Campfire, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🔥 Campfire Settings", EditorStyles.boldLabel);
                        DisplayTileBaseArray("Sprite Campfire", ref buildingInstance.campfireSprite);
                    }
                }
            };
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            Building building = (Building)target;

            if (buildingTypeActions.TryGetValue(building.type, out var action))
            {
                action.Invoke(building);
            }
            else
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("⚠️ Select a Building Type to see resource settings.", EditorStyles.helpBox);
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(building);
            }
        }

        private void DisplayTileBaseArray(string label, ref TileBase[] tileArray)
        {
            EditorGUILayout.LabelField(label);
            if (tileArray != null)
            {
                for (int i = 0; i < tileArray.Length; i++)
                {
                    tileArray[i] = (TileBase)EditorGUILayout.ObjectField($"Element {i}", tileArray[i], typeof(TileBase), false);
                }
            }

            if (GUILayout.Button("Add TileBase"))
            {
                Array.Resize(ref tileArray, tileArray.Length + 1);
            }

            if (GUILayout.Button("Remove Last TileBase"))
            {
                if (tileArray.Length > 0)
                {
                    Array.Resize(ref tileArray, tileArray.Length - 1);
                }
            }
        }
    }
}