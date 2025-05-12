using System;
using ResourcesManagement;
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
            
            // if (building.resourceRequirements != null)
            // {
            //     for (int i = 0; i < building.resourceRequirements.Count; i++)
            //     {
            //         var requirement = building.resourceRequirements[i];
            //         EditorGUILayout.BeginHorizontal();
            //         requirement.resourceType = (ResourceType)EditorGUILayout.EnumPopup("Resource", requirement.resourceType);
            //         requirement.amount = EditorGUILayout.IntField("Amount", requirement.amount);
            //         if (GUILayout.Button("Remove"))
            //         {
            //             building.resourceRequirements.RemoveAt(i);
            //         }
            //         EditorGUILayout.EndHorizontal();
            //     }
            // }
            //
            // if (GUILayout.Button("Add Resource"))
            // {
            //     building.resourceRequirements.Add(new ResourceRequirement());
            // }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(building);
            }

            switch (building.type)
            {
                case BuildingType.MarketPlace:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🏪 Market Place Settings", EditorStyles.boldLabel);
                    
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
                    building.maxWoodStorage = EditorGUILayout.IntField("Max Wood Storage", building.maxWoodStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Sprite WoodCutter", EditorStyles.boldLabel);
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
                    building.maxStoneStorage = EditorGUILayout.IntField("Max Stone Storage", building.maxStoneStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Sprite Stone Quarry", EditorStyles.boldLabel);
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
                    
                    building.maxStorage = EditorGUILayout.IntField("Max Inventory Storage", building.maxStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Sprite Inventory", EditorStyles.boldLabel);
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
                    // Display and edit the TileBase array
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Sprite House", EditorStyles.boldLabel);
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
                
                case BuildingType.FarmBerry:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🍓 Farm Berry Settings", EditorStyles.boldLabel);
                    building.maxBerryStorage = EditorGUILayout.IntField("Max Berry Storage", building.maxBerryStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Sprite Berry Farm", EditorStyles.boldLabel);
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
                
                case BuildingType.WaterCollector:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("💧 Water Collector Settings", EditorStyles.boldLabel);
                    building.maxWaterCollectorStorage = EditorGUILayout.IntField("Max Water Storage", building.maxWaterCollectorStorage);
                    // Display and edit the TileBase array
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Sprite Water Collector", EditorStyles.boldLabel);
                    if (building.waterCollectorSprite != null)
                    {
                        for (int i = 0; i < building.waterCollectorSprite.Length; i++)
                        {
                            building.waterCollectorSprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.waterCollectorSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.waterCollectorSprite, building.waterCollectorSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.waterCollectorSprite.Length > 0)
                        {
                            Array.Resize(ref building.waterCollectorSprite, building.waterCollectorSprite.Length - 1);
                        }
                    }
                    building.workerWaterCollectorRequired = EditorGUILayout.IntField("Worker Farm Berry Required", building.workerWaterCollectorRequired);
                    break;
                
                case BuildingType.Forge:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🔨 Forge Settings", EditorStyles.boldLabel);
                    building.maxToolStorage = EditorGUILayout.IntField("Max Tool Storage", building.maxToolStorage);

                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Sprite Forge", EditorStyles.boldLabel);
                    if (building.forgeSprite != null)
                    {
                        for (int i = 0; i < building.forgeSprite.Length; i++)
                        {
                            building.forgeSprite[i] = (TileBase) EditorGUILayout.ObjectField($"Element {i}", building.forgeSprite[i], typeof(TileBase), false);
                        }
                    }

                    if (GUILayout.Button("Add TileBase"))
                    {
                        Array.Resize(ref building.forgeSprite, building.forgeSprite.Length + 1);
                    }

                    if (GUILayout.Button("Remove Last TileBase"))
                    {
                        if (building.forgeSprite.Length > 0)
                        {
                            Array.Resize(ref building.forgeSprite, building.forgeSprite.Length - 1);
                        }
                    }
                    building.workerForgeRequired = EditorGUILayout.IntField("Worker Forge Required", building.workerForgeRequired);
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