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
        private SerializedProperty workerWoodCutterList;
        private SerializedProperty workerStoneQuarryList;
        private SerializedProperty workerInventoryList;
        private SerializedProperty workerFarmBerryList;
        
        
        private void OnEnable()
        {
            workerWoodCutterList = serializedObject.FindProperty("workerWoodCutterList");
            workerStoneQuarryList = serializedObject.FindProperty("workerStoneQuarryList");
            workerInventoryList = serializedObject.FindProperty("workerInventoryList");
            workerFarmBerryList = serializedObject.FindProperty("workerFarmBerryList");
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
            
            EditorGUILayout.LabelField("Assigned Workers", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("assignedWorkers"), new GUIContent("Assigned Workers"), true);
            
            EditorGUILayout.Toggle("Is Under Construction", buildingInstance.isUnderConstruction);
            
            foreach (ToolType toolType in System.Enum.GetValues(typeof(ToolType)))
            {
                int toolValue = buildingInstance.ToolStorage.ContainsKey(toolType)
                    ? buildingInstance.ToolStorage[toolType]
                    : 0;
                buildingInstance.ToolStorage[toolType] = EditorGUILayout.IntField($"{toolType} Storage", toolValue);
            }
            
            
            // Afficher uniquement les variables liées au type sélectionné
            switch (buildingInstance.building.type)
            {
                case BuildingType.MarketPlace:
                    EditorGUILayout.LabelField("Market Place Storage", EditorStyles.boldLabel);
                    foreach (ResourceType resourceType in System.Enum.GetValues(typeof(ResourceType)))
                    {
                        int resourceValue = buildingInstance.InventoryStorage.ContainsKey(resourceType) 
                            ? buildingInstance.InventoryStorage[resourceType] 
                            : 0;
                        EditorGUILayout.IntField(resourceType.ToString(), resourceValue);
                    }
                    break;
                
                case BuildingType.WoodCutter:
                    EditorGUILayout.LabelField("Wood Cutter Storage", EditorStyles.boldLabel);
                    buildingInstance.InventoryStorage[ResourceType.Wood] = EditorGUILayout.IntField("Wood Storage", buildingInstance.InventoryStorage[ResourceType.Wood]);
                    buildingInstance.maxWoodStorage = EditorGUILayout.IntField("Max Wood Storage", buildingInstance.maxWoodStorage);
                    break;
            
                case BuildingType.StoneQuarry:
                    EditorGUILayout.LabelField("Quarry Storage", EditorStyles.boldLabel);
                    buildingInstance.InventoryStorage[ResourceType.Stone] = EditorGUILayout.IntField("Stone Storage", buildingInstance.InventoryStorage[ResourceType.Stone]);
                    buildingInstance.maxStoneStorage = EditorGUILayout.IntField("Max Stone Storage", buildingInstance.maxStoneStorage);
                    break;
            
                case BuildingType.Inventory:
                    EditorGUILayout.LabelField("Inventory Storage", EditorStyles.boldLabel);
                    foreach (var resource in buildingInstance.InventoryStorage)
                    {
                        EditorGUILayout.IntField(resource.Key.ToString(), resource.Value);
                    }
                    buildingInstance.maxInventoryStorage = EditorGUILayout.IntField("Max Inventory Storage", buildingInstance.maxInventoryStorage);
                    break;
                
                case BuildingType.House:
                    EditorGUILayout.LabelField("House Settings", EditorStyles.boldLabel);
                    buildingInstance.currentPopulation = EditorGUILayout.IntField("currentPopulation", buildingInstance.currentPopulation);
                    buildingInstance.maxPopulation = EditorGUILayout.IntField("Max Population", buildingInstance.maxPopulation);
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("houseWorkers"), new GUIContent("Workers"), true);
                    break;
            
                case BuildingType.FarmBerry:
                    EditorGUILayout.LabelField("FarmBerry Settings", EditorStyles.boldLabel);
                    buildingInstance.InventoryStorage[ResourceType.Berry] = EditorGUILayout.IntField("Berry Storage", buildingInstance.InventoryStorage[ResourceType.Berry]);
                    buildingInstance.maxBerryStorage = EditorGUILayout.IntField("Max Berry Storage", buildingInstance.maxBerryStorage);
                    break;
                
                case BuildingType.Forge:
                    EditorGUILayout.LabelField("Forge Settings", EditorStyles.boldLabel);
                    foreach (ToolType toolType in System.Enum.GetValues(typeof(ToolType)))
                    {
                        int toolValue = buildingInstance.ToolStorage.ContainsKey(toolType)
                            ? buildingInstance.ToolStorage[toolType]
                            : 0;
                        buildingInstance.ToolStorage[toolType] = EditorGUILayout.IntField($"{toolType} Tool Storage", toolValue);
                    }
                    buildingInstance.maxToolStorage = EditorGUILayout.IntField("Max Tool Storage", buildingInstance.maxToolStorage);
                    break;

                default:
                    EditorGUILayout.LabelField("⚠️ Select a Building Type to see resource settings.", EditorStyles.helpBox);
                    break;
            }
            // Appliquer les changements
            if (GUI.changed)
            {
                EditorUtility.SetDirty(buildingInstance);
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}