using System;
using Scripts.PRODUCTION_Buildings;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Scripts
{
    [CustomEditor(typeof(Building))]
    public class BuildingEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            Building building = (Building) target;

            switch (building.Type)
            {
                case BuildingType.MarketPlace:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🏪 Market Place Settings", EditorStyles.boldLabel);
                    building.woodStorageMarketPlace = EditorGUILayout.IntField("Wood Storage", building.woodStorageMarketPlace);
                    building.stoneStorageMarketPlace = EditorGUILayout.IntField("Stone Storage", building.stoneStorageMarketPlace);
                    building.berryStorageMarketPlace = EditorGUILayout.IntField("Berry Storage", building.berryStorageMarketPlace);

                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite MarketPlace");
                    if (building.marketPlaceSprite != null)
                    {
                        for (int i = 0; i < building.marketPlaceSprite.Length; i++)
                        {
                            building.marketPlaceSprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.marketPlaceSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.marketPlaceSprite, building.marketPlaceSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.marketPlaceSprite.Length > 0)
                        {
                            Array.Resize(ref building.marketPlaceSprite, building.marketPlaceSprite.Length - 1);
                        }
                    } 
                    building.workerMarketPlaceRequired = EditorGUILayout.IntField("Worker Market Place Required", building.workerMarketPlaceRequired);
                    break;

                case BuildingType.WoodCutter:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🌳 Wood Production Settings", EditorStyles.boldLabel);
                    building.woodPerSecond = EditorGUILayout.IntField("Wood Per Second", building.woodPerSecond);
                    building.woodStorage = EditorGUILayout.IntField("Wood Storage", building.woodStorage);
                    building.maxWoodStorage = EditorGUILayout.IntField("Max Wood Storage", building.maxWoodStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite WoodCutter");
                    if (building.woodCutterSprite != null)
                    {
                        for (int i = 0; i < building.woodCutterSprite.Length; i++)
                        {
                            building.woodCutterSprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.woodCutterSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.woodCutterSprite, building.woodCutterSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.woodCutterSprite.Length > 0)
                        {
                            Array.Resize(ref building.woodCutterSprite, building.woodCutterSprite.Length - 1);
                        }
                    } 
                    building.workerWoodCutterRequired = EditorGUILayout.IntField("Worker Wood Cutter Required", building.workerWoodCutterRequired);
                    break;

                case BuildingType.StoneQuarry:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🪨 Stone Production Settings", EditorStyles.boldLabel);
                    building.stonePerSecond = EditorGUILayout.IntField("Stone Per Second", building.stonePerSecond);
                    building.stoneStorage = EditorGUILayout.IntField("Stone Storage", building.stoneStorage);
                    building.maxStoneStorage = EditorGUILayout.IntField("Max Stone Storage", building.maxStoneStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Stone Quarry");
                    if (building.stoneQuarrySprite != null)
                    {
                        for (int i = 0; i < building.stoneQuarrySprite.Length; i++)
                        {
                            building.stoneQuarrySprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.stoneQuarrySprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.stoneQuarrySprite, building.stoneQuarrySprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.stoneQuarrySprite.Length > 0)
                        {
                            Array.Resize(ref building.stoneQuarrySprite, building.stoneQuarrySprite.Length - 1);
                        }
                    }
                    building.workerStoneQuarryRequired = EditorGUILayout.IntField("Worker Stone Quarry Required", building.workerStoneQuarryRequired);
                    break;

                case BuildingType.Inventory:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("📦 Inventory Settings", EditorStyles.boldLabel);
                    building.totalWood = EditorGUILayout.IntField("Total Wood", building.totalWood);
                    building.totalStone = EditorGUILayout.IntField("Total Stone", building.totalStone);
                    building.maxStorage = EditorGUILayout.IntField("Max Inventory Storage", building.maxStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Inventory");
                    if (building.inventorySprite != null)
                    {
                        for (int i = 0; i < building.inventorySprite.Length; i++)
                        {
                            building.inventorySprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.inventorySprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.inventorySprite, building.inventorySprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.inventorySprite.Length > 0)
                        {
                            Array.Resize(ref building.inventorySprite, building.inventorySprite.Length - 1);
                        }
                    }
                    building.workerInventoryRequired = EditorGUILayout.IntField("Worker Inventory Required", building.workerInventoryRequired);
                    break;

                case BuildingType.House:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🏠 House Settings", EditorStyles.boldLabel);
                    building.currentPopulation = EditorGUILayout.IntField("Population", building.currentPopulation);
                    building.maxPopulation = EditorGUILayout.IntField("Max Population", building.maxPopulation);
                    building.berryStorageHouse = EditorGUILayout.IntField("Berry Storage", building.berryStorageHouse);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite House");
                    if (building.houseSprite != null)
                    {
                        for (int i = 0; i < building.houseSprite.Length; i++)
                        {
                            building.houseSprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.houseSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.houseSprite, building.houseSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.houseSprite.Length > 0)
                        {
                            Array.Resize(ref building.houseSprite, building.houseSprite.Length - 1);
                        }
                    }
                    break;
                
                case BuildingType.Campfire:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🔥 Campfire Settings", EditorStyles.boldLabel);
                    EditorGUILayout.LabelField("Sprite Campfire");
                    if (building.campfireSprite != null)
                    {
                        for (int i = 0; i < building.campfireSprite.Length; i++)
                        {
                            building.campfireSprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.campfireSprite[i], typeof(TileBase), false);
                        }
                    }
                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.campfireSprite, building.campfireSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.campfireSprite.Length > 0)
                        {
                            Array.Resize(ref building.campfireSprite, building.campfireSprite.Length - 1);
                        }
                    }
                    break;

                case BuildingType.FarmBerry:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🍓 Farm Berry Settings", EditorStyles.boldLabel);
                    building.berryPerSecond = EditorGUILayout.IntField("Berry Per Second", building.berryPerSecond);
                    building.berryStorage = EditorGUILayout.IntField("Berry Storage", building.berryStorage);
                    building.maxBerryStorage = EditorGUILayout.IntField("Max Berry Storage", building.maxBerryStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.LabelField("Sprite Berry Farm");
                    if (building.berryFarmSprite != null)
                    {
                        for (int i = 0; i < building.berryFarmSprite.Length; i++)
                        {
                            building.berryFarmSprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.berryFarmSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.berryFarmSprite, building.berryFarmSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.berryFarmSprite.Length > 0)
                        {
                            Array.Resize(ref building.berryFarmSprite, building.berryFarmSprite.Length - 1);
                        }
                    }
                    building.workerFarmBerryRequired = EditorGUILayout.IntField("Worker Farm Berry Required", building.workerFarmBerryRequired);
                    break;


                default:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("⚠️ Select a Building Type to see resource settings.", EditorStyles.helpBox);
                    break;
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(building);
            }
        }
    }
}