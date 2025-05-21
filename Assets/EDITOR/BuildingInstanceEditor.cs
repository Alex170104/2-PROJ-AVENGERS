using System.Collections.Generic;
using ResourcesManagement;
using UnityEditor;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Scripts
{
    [CustomEditor(typeof(BuildingInstance))]
    public class BuildingInstanceEditor : Editor
    {
        // private SerializedProperty workerWoodCutterList;
        // private SerializedProperty workerStoneQuarryList;
        // private SerializedProperty workerInventoryList;
        // private SerializedProperty workerFarmBerryList;

        private Dictionary<BuildingType, System.Action<BuildingInstance>> buildingTypeActions;

        private void OnEnable()
        {
            // workerWoodCutterList = serializedObject.FindProperty("workerWoodCutterList");
            // workerStoneQuarryList = serializedObject.FindProperty("workerStoneQuarryList");
            // workerInventoryList = serializedObject.FindProperty("workerInventoryList");
            // workerFarmBerryList = serializedObject.FindProperty("workerFarmBerryList");
            

            buildingTypeActions = new Dictionary<BuildingType, System.Action<BuildingInstance>>
            {
                {
                    BuildingType.MarketPlace, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("Market Place Settings", EditorStyles.boldLabel);
                        buildingInstance.InventoryStorage[ResourceType.Wood] = EditorGUILayout.IntField("Wood Storage", buildingInstance.InventoryStorage[ResourceType.Wood]);
                        buildingInstance.InventoryStorage[ResourceType.Stone] = EditorGUILayout.IntField("Stone Storage", buildingInstance.InventoryStorage[ResourceType.Stone]);
                        buildingInstance.InventoryStorage[ResourceType.Berry] = EditorGUILayout.IntField("Berry Storage", buildingInstance.InventoryStorage[ResourceType.Berry]);
                        buildingInstance.maxInventoryStorage = EditorGUILayout.IntField("Max Inventory Storage", buildingInstance.maxInventoryStorage);
                    }
                },
                
                {
                    BuildingType.WoodCutter, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("Wood Cutter Storage", EditorStyles.boldLabel);
                        buildingInstance.InventoryStorage[ResourceType.Wood] = EditorGUILayout.IntField("Wood Storage", buildingInstance.InventoryStorage[ResourceType.Wood]);
                        buildingInstance.maxWoodStorage = EditorGUILayout.IntField("Max Wood Storage", buildingInstance.maxWoodStorage);
                    }
                },
                {
                    BuildingType.StoneQuarry, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("Quarry Storage", EditorStyles.boldLabel);
                        buildingInstance.stoneStorage = EditorGUILayout.IntField("Stone Storage", buildingInstance.stoneStorage);
                        buildingInstance.maxStoneStorage = EditorGUILayout.IntField("Max Stone Storage", buildingInstance.maxStoneStorage);
                    }
                },
                {
                    BuildingType.Inventory, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("Inventory Storage", EditorStyles.boldLabel);
                        buildingInstance.InventoryStorage[ResourceType.Wood] = EditorGUILayout.IntField("Inventory Wood", buildingInstance.InventoryStorage[ResourceType.Wood]);
                        buildingInstance.InventoryStorage[ResourceType.Stone] = EditorGUILayout.IntField("Inventory Stone", buildingInstance.InventoryStorage[ResourceType.Stone]);
                        buildingInstance.InventoryStorage[ResourceType.Berry] = EditorGUILayout.IntField("Inventory Berry", buildingInstance.InventoryStorage[ResourceType.Berry]);
                        buildingInstance.maxInventoryStorage = EditorGUILayout.IntField("Max Inventory Storage", buildingInstance.maxInventoryStorage);
                    }
                },
                {
                    BuildingType.House, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("House Settings", EditorStyles.boldLabel);
                        buildingInstance.currentPopulation = EditorGUILayout.IntField("Current Population", buildingInstance.currentPopulation);
                        buildingInstance.maxPopulation = EditorGUILayout.IntField("Max Population", buildingInstance.maxPopulation);
                        EditorGUILayout.PropertyField(serializedObject.FindProperty("houseWorkers"), new GUIContent("Workers"), true);
                    }
                },
                {
                    BuildingType.FarmBerry, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("FarmBerry Settings", EditorStyles.boldLabel);
                        buildingInstance.berryStorage = EditorGUILayout.IntField("Berry Storage", buildingInstance.berryStorage);
                        buildingInstance.maxBerryStorage = EditorGUILayout.IntField("Max Berry Storage", buildingInstance.maxBerryStorage);
                    }
                },
                {
                    BuildingType.Well, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("Well Settings", EditorStyles.boldLabel);
                        // Add any specific settings for Well 
                    }
                },
                {
                    BuildingType.Forgery, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("Forging Settings", EditorStyles.boldLabel);
                        buildingInstance.InventoryStorage[ResourceType.ToolWood] = EditorGUILayout.IntField("ToowWood", buildingInstance.InventoryStorage[ResourceType.ToolWood]);
                        buildingInstance.InventoryStorage[ResourceType.ToolStone] = EditorGUILayout.IntField("ToolStone", buildingInstance.InventoryStorage[ResourceType.ToolStone]);
                        buildingInstance.InventoryStorage[ResourceType.ToolIron] = EditorGUILayout.IntField("ToolIron", buildingInstance.InventoryStorage[ResourceType.ToolIron]);
                        buildingInstance.InventoryStorage[ResourceType.ToolGold] = EditorGUILayout.IntField("ToolGold", buildingInstance.InventoryStorage[ResourceType.ToolGold]);
                        buildingInstance.InventoryStorage[ResourceType.ToolDiamond] = EditorGUILayout.IntField("ToolDiamond", buildingInstance.InventoryStorage[ResourceType.ToolDiamond]);
                        buildingInstance.InventoryStorage[ResourceType.ToolAvengers] = EditorGUILayout.IntField("ToolAvengers", buildingInstance.InventoryStorage[ResourceType.ToolAvengers]);
                    }
                },
                {
                    BuildingType.FishingHut, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("Fishing Hut Settings", EditorStyles.boldLabel);
                        // Add any specific settings for Fishing Hut here
                    }
                },
                {
                    BuildingType.MineralQuerry, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("⛏️ Mineral Quarry Settings", EditorStyles.boldLabel);
                        buildingInstance.mineralStorage = EditorGUILayout.IntField("Mineral Storage", buildingInstance.mineralStorage);
                        buildingInstance.maxMineralStorage = EditorGUILayout.IntField("Max Mineral Storage", buildingInstance.maxMineralStorage);
                    }
                },
                {
                    BuildingType.WheatFarm, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🌾 Wheat Farm Settings", EditorStyles.boldLabel);
                        buildingInstance.wheatStorage = EditorGUILayout.IntField("Wheat Storage", buildingInstance.wheatStorage);
                        buildingInstance.maxWheatStorage = EditorGUILayout.IntField("Max Wheat Storage", buildingInstance.maxWheatStorage);
                    }
                },
                {
                    BuildingType.WheatField, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🌱 Wheat Field Settings", EditorStyles.boldLabel);
                        buildingInstance.wheatGrowthRate = EditorGUILayout.IntField("Wheat Growth Rate", buildingInstance.wheatGrowthRate);
                        buildingInstance.maxWheatCapacity = EditorGUILayout.IntField("Max Wheat Capacity", buildingInstance.maxWheatCapacity);
                    }
                },
                {
                    BuildingType.WindMill, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🌬️ Wind Mill Settings", EditorStyles.boldLabel);
                        buildingInstance.flourStorage = EditorGUILayout.IntField("Flour Storage", buildingInstance.flourStorage);
                        buildingInstance.maxFlourStorage = EditorGUILayout.IntField("Max Flour Storage", buildingInstance.maxFlourStorage);
                    }
                },
                {
                    BuildingType.CowPen, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🐄 Cow Pen Settings", EditorStyles.boldLabel);
                        buildingInstance.milkStorage = EditorGUILayout.IntField("Milk Storage", buildingInstance.milkStorage);
                        buildingInstance.maxMilkStorage = EditorGUILayout.IntField("Max Milk Storage", buildingInstance.maxMilkStorage);
                    }
                },
                {
                    BuildingType.HenHouse, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🐔 Hen House Settings", EditorStyles.boldLabel);
                        buildingInstance.eggStorage = EditorGUILayout.IntField("Egg Storage", buildingInstance.eggStorage);
                        buildingInstance.maxEggStorage = EditorGUILayout.IntField("Max Egg Storage", buildingInstance.maxEggStorage);
                    }
                },
                {
                    BuildingType.PigPen, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🐖 Pig Pen Settings", EditorStyles.boldLabel);
                        buildingInstance.meatStorage = EditorGUILayout.IntField("Meat Storage", buildingInstance.meatStorage);
                        buildingInstance.maxMeatStorage = EditorGUILayout.IntField("Max Meat Storage", buildingInstance.maxMeatStorage);
                    }
                },
                {
                    BuildingType.InConstruction, buildingInstance =>
                    {
                        EditorGUILayout.LabelField("🏗️ In Construction Settings", EditorStyles.boldLabel);
                
                    }
                }
                
                
                
            };
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            BuildingInstance buildingInstance = (BuildingInstance)target;

            // Affichage du type de bâtiment
            buildingInstance.building.type = (BuildingType)EditorGUILayout.EnumPopup("Building Type", buildingInstance.building.type);

            EditorGUILayout.LabelField("Leveling Settings", EditorStyles.boldLabel);
            EditorGUILayout.IntField("Level", buildingInstance.level);
            EditorGUILayout.IntField("Current XP", buildingInstance.currentXP);
            EditorGUILayout.IntField("XP to Next Level", buildingInstance.xpToNextLevel);

            EditorGUILayout.Vector3Field("POSITION", buildingInstance.positions[0]);

            EditorGUILayout.LabelField("Assigned Workers", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("assignedWorkers"), new GUIContent("Assigned Workers"), true);

            // Utilisation du dictionnaire pour afficher les paramètres spécifiques au type
            if (buildingTypeActions.TryGetValue(buildingInstance.building.type, out var action))
            {
                action.Invoke(buildingInstance);
            }
            else
            {
                EditorGUILayout.LabelField("⚠️ Select a Building Type to see resource settings.", EditorStyles.helpBox);
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(buildingInstance);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
// using System.Collections.Generic;
// using ResourcesManagement;
// using UnityEditor;
// using Scripts.PRODUCTION_Buildings;
// using UnityEditor;
// using UnityEngine;
//
// namespace Scripts
// {
//     [CustomEditor(typeof(BuildingInstance))]
//     public class BuildingInstanceEditor : Editor
//     {
//         // private SerializedProperty workerWoodCutterList;
//         // private SerializedProperty workerStoneQuarryList;
//         // private SerializedProperty workerInventoryList;
//         // private SerializedProperty workerFarmBerryList;
//
//         private Dictionary<BuildingType, System.Action<BuildingInstance>> buildingTypeActions;
//
//         private void OnEnable()
//         {
//             // workerWoodCutterList = serializedObject.FindProperty("workerWoodCutterList");
//             // workerStoneQuarryList = serializedObject.FindProperty("workerStoneQuarryList");
//             // workerInventoryList = serializedObject.FindProperty("workerInventoryList");
//             // workerFarmBerryList = serializedObject.FindProperty("workerFarmBerryList");
//             
//
//             buildingTypeActions = new Dictionary<BuildingType, System.Action<BuildingInstance>>
//             {
//                 {
//                     BuildingType.MarketPlace, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("Market Place Settings", EditorStyles.boldLabel);
//                         buildingInstance.InventoryStorage[ResourceType.Wood] = EditorGUILayout.IntField("Wood Storage", buildingInstance.InventoryStorage[ResourceType.Wood]);
//                         buildingInstance.InventoryStorage[ResourceType.Stone] = EditorGUILayout.IntField("Stone Storage", buildingInstance.InventoryStorage[ResourceType.Stone]);
//                         buildingInstance.InventoryStorage[ResourceType.Berry] = EditorGUILayout.IntField("Berry Storage", buildingInstance.InventoryStorage[ResourceType.Berry]);
//                         buildingInstance.maxInventoryStorage = EditorGUILayout.IntField("Max Inventory Storage", buildingInstance.maxInventoryStorage);
//                     }
//                 },
//                 
//                 {
//                     BuildingType.WoodCutter, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("Wood Cutter Storage", EditorStyles.boldLabel);
//                         buildingInstance.InventoryStorage[ResourceType.Wood] = EditorGUILayout.IntField("Wood Storage", buildingInstance.InventoryStorage[ResourceType.Wood]);
//                         buildingInstance.maxWoodStorage = EditorGUILayout.IntField("Max Wood Storage", buildingInstance.maxWoodStorage);
//                     }
//                 },
//                 {
//                     BuildingType.StoneQuarry, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("Quarry Storage", EditorStyles.boldLabel);
//                         buildingInstance.stoneStorage = EditorGUILayout.IntField("Stone Storage", buildingInstance.stoneStorage);
//                         buildingInstance.maxStoneStorage = EditorGUILayout.IntField("Max Stone Storage", buildingInstance.maxStoneStorage);
//                     }
//                 },
//                 {
//                     BuildingType.Inventory, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("Inventory Storage", EditorStyles.boldLabel);
//                         buildingInstance.InventoryStorage[ResourceType.Wood] = EditorGUILayout.IntField("Inventory Wood", buildingInstance.InventoryStorage[ResourceType.Wood]);
//                         buildingInstance.InventoryStorage[ResourceType.Stone] = EditorGUILayout.IntField("Inventory Stone", buildingInstance.InventoryStorage[ResourceType.Stone]);
//                         buildingInstance.InventoryStorage[ResourceType.Berry] = EditorGUILayout.IntField("Inventory Berry", buildingInstance.InventoryStorage[ResourceType.Berry]);
//                         buildingInstance.maxInventoryStorage = EditorGUILayout.IntField("Max Inventory Storage", buildingInstance.maxInventoryStorage);
//                         foreach (ToolType toolType in System.Enum.GetValues(typeof(ToolType)))
//                         {
//                             int toolValue = buildingInstance.ToolStorage.ContainsKey(toolType)
//                                 ? buildingInstance.ToolStorage[toolType]
//                                 : 0;
//                             buildingInstance.ToolStorage[toolType] = EditorGUILayout.IntField($"{toolType} Tool Storage", toolValue);
//                         }
//                     }
//                 },
//                 {
//                     BuildingType.House, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("House Settings", EditorStyles.boldLabel);
//                         buildingInstance.currentPopulation = EditorGUILayout.IntField("Current Population", buildingInstance.currentPopulation);
//                         buildingInstance.maxPopulation = EditorGUILayout.IntField("Max Population", buildingInstance.maxPopulation);
//                         EditorGUILayout.PropertyField(serializedObject.FindProperty("houseWorkers"), new GUIContent("Workers"), true);
//                     }
//                 },
//                 {
//                     BuildingType.FarmBerry, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("FarmBerry Settings", EditorStyles.boldLabel);
//                         buildingInstance.berryStorage = EditorGUILayout.IntField("Berry Storage", buildingInstance.berryStorage);
//                         buildingInstance.maxBerryStorage = EditorGUILayout.IntField("Max Berry Storage", buildingInstance.maxBerryStorage);
//                     }
//                 },
//                 {
//                     BuildingType.Well, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("Well Settings", EditorStyles.boldLabel);
//                         // Add any specific settings for Well 
//                     }
//                 },
//                 {
//                     BuildingType.Forgery, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("Forging Settings", EditorStyles.boldLabel);
//                         foreach (ToolType toolType in System.Enum.GetValues(typeof(ToolType)))
//                         {
//                             int toolValue = buildingInstance.ToolStorage.ContainsKey(toolType)
//                                 ? buildingInstance.ToolStorage[toolType]
//                                 : 0;
//                             buildingInstance.ToolStorage[toolType] = EditorGUILayout.IntField($"{toolType} Tool Storage", toolValue);
//                         }
//                         // Add any specific settings for Forgery here
//                     }
//                 },
//                 {
//                     BuildingType.FishingHut, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("Fishing Hut Settings", EditorStyles.boldLabel);
//                         // Add any specific settings for Fishing Hut here
//                     }
//                 },
//                 {
//                     BuildingType.MineralQuerry, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("⛏️ Mineral Quarry Settings", EditorStyles.boldLabel);
//                         buildingInstance.mineralStorage = EditorGUILayout.IntField("Mineral Storage", buildingInstance.mineralStorage);
//                         buildingInstance.maxMineralStorage = EditorGUILayout.IntField("Max Mineral Storage", buildingInstance.maxMineralStorage);
//                     }
//                 },
//                 {
//                     BuildingType.WheatFarm, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("🌾 Wheat Farm Settings", EditorStyles.boldLabel);
//                         buildingInstance.wheatStorage = EditorGUILayout.IntField("Wheat Storage", buildingInstance.wheatStorage);
//                         buildingInstance.maxWheatStorage = EditorGUILayout.IntField("Max Wheat Storage", buildingInstance.maxWheatStorage);
//                     }
//                 },
//                 {
//                     BuildingType.WheatField, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("🌱 Wheat Field Settings", EditorStyles.boldLabel);
//                         buildingInstance.wheatGrowthRate = EditorGUILayout.IntField("Wheat Growth Rate", buildingInstance.wheatGrowthRate);
//                         buildingInstance.maxWheatCapacity = EditorGUILayout.IntField("Max Wheat Capacity", buildingInstance.maxWheatCapacity);
//                     }
//                 },
//                 {
//                     BuildingType.WindMill, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("🌬️ Wind Mill Settings", EditorStyles.boldLabel);
//                         buildingInstance.flourStorage = EditorGUILayout.IntField("Flour Storage", buildingInstance.flourStorage);
//                         buildingInstance.maxFlourStorage = EditorGUILayout.IntField("Max Flour Storage", buildingInstance.maxFlourStorage);
//                     }
//                 },
//                 {
//                     BuildingType.CowPen, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("🐄 Cow Pen Settings", EditorStyles.boldLabel);
//                         buildingInstance.milkStorage = EditorGUILayout.IntField("Milk Storage", buildingInstance.milkStorage);
//                         buildingInstance.maxMilkStorage = EditorGUILayout.IntField("Max Milk Storage", buildingInstance.maxMilkStorage);
//                     }
//                 },
//                 {
//                     BuildingType.HenHouse, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("🐔 Hen House Settings", EditorStyles.boldLabel);
//                         buildingInstance.eggStorage = EditorGUILayout.IntField("Egg Storage", buildingInstance.eggStorage);
//                         buildingInstance.maxEggStorage = EditorGUILayout.IntField("Max Egg Storage", buildingInstance.maxEggStorage);
//                     }
//                 },
//                 {
//                     BuildingType.PigPen, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("🐖 Pig Pen Settings", EditorStyles.boldLabel);
//                         buildingInstance.meatStorage = EditorGUILayout.IntField("Meat Storage", buildingInstance.meatStorage);
//                         buildingInstance.maxMeatStorage = EditorGUILayout.IntField("Max Meat Storage", buildingInstance.maxMeatStorage);
//                     }
//                 },
//                 {
//                     BuildingType.InConstruction, buildingInstance =>
//                     {
//                         EditorGUILayout.LabelField("🏗️ In Construction Settings", EditorStyles.boldLabel);
//                 
//                     }
//                 }
//                 
//                 
//                 
//             };
//         }
//
//         public override void OnInspectorGUI()
//         {
//             serializedObject.Update();
//
//             BuildingInstance buildingInstance = (BuildingInstance)target;
//
//             // Affichage du type de bâtiment
//             buildingInstance.building.type = (BuildingType)EditorGUILayout.EnumPopup("Building Type", buildingInstance.building.type);
//
//             EditorGUILayout.LabelField("Leveling Settings", EditorStyles.boldLabel);
//             EditorGUILayout.IntField("Level", buildingInstance.level);
//             EditorGUILayout.IntField("Current XP", buildingInstance.currentXP);
//             EditorGUILayout.IntField("XP to Next Level", buildingInstance.xpToNextLevel);
//
//             EditorGUILayout.Vector3Field("POSITION", buildingInstance.positions[0]);
//
//             EditorGUILayout.LabelField("Assigned Workers", EditorStyles.boldLabel);
//             EditorGUILayout.PropertyField(serializedObject.FindProperty("assignedWorkers"), new GUIContent("Assigned Workers"), true);
//
//             // Utilisation du dictionnaire pour afficher les paramètres spécifiques au type
//             if (buildingTypeActions.TryGetValue(buildingInstance.building.type, out var action))
//             {
//                 action.Invoke(buildingInstance);
//             }
//             else
//             {
//                 EditorGUILayout.LabelField("⚠️ Select a Building Type to see resource settings.", EditorStyles.helpBox);
//             }
//
//             if (GUI.changed)
//             {
//                 EditorUtility.SetDirty(buildingInstance);
//             }
//
//             serializedObject.ApplyModifiedProperties();
//         }
//     }
// }