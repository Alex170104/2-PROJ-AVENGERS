using System.Collections.Generic;
using UnityEditor;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Imports.Scripts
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
            buildingInstance.building.Type = (BuildingType)EditorGUILayout.EnumPopup("Building Type", buildingInstance.building.Type);
            
            EditorGUILayout.LabelField("Leveling Settings", EditorStyles.boldLabel);
            EditorGUILayout.IntField("Level", buildingInstance.level);
            EditorGUILayout.IntField("Current XP", buildingInstance.currentXP);
            EditorGUILayout.IntField("XP to Next Level", buildingInstance.xpToNextLevel);
            EditorGUILayout.IntField("Required Wood", buildingInstance.requiredWood);
            EditorGUILayout.IntField("Required Stone", buildingInstance.requiredStone);
            
            EditorGUILayout.Vector3Field("POSITION", buildingInstance.position);
            
            EditorGUILayout.LabelField("Assigned Workers", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("assignedWorkers"), new GUIContent("Assigned Workers"), true);
            
            // Afficher uniquement les variables liées au type sélectionné
            switch (buildingInstance.building.Type)
            {
                case BuildingType.WoodCutter:
                    EditorGUILayout.LabelField("Wood Cutter Storage", EditorStyles.boldLabel);
                    EditorGUILayout.PropertyField(workerWoodCutterList, new GUIContent("Worker List"), true);
                    buildingInstance.woodStorage = EditorGUILayout.IntField("Wood Storage", buildingInstance.woodStorage);
                    buildingInstance.maxWoodStorage = EditorGUILayout.IntField("Max Wood Storage", buildingInstance.maxWoodStorage);
                    break;
            
                case BuildingType.StoneQuarry:
                    EditorGUILayout.LabelField("Quarry Storage", EditorStyles.boldLabel);
                    EditorGUILayout.PropertyField(workerStoneQuarryList, new GUIContent("Worker List"), true);
                    buildingInstance.stoneStorage = EditorGUILayout.IntField("Stone Storage", buildingInstance.stoneStorage);
                    buildingInstance.maxStoneStorage = EditorGUILayout.IntField("Max Stone Storage", buildingInstance.maxStoneStorage);
                    break;
            
                case BuildingType.Inventory:
                    EditorGUILayout.LabelField("Inventory Storage", EditorStyles.boldLabel);
                    EditorGUILayout.PropertyField(workerInventoryList, new GUIContent("Worker List"), true);
                    buildingInstance.inventoryStorageWOOD = EditorGUILayout.IntField("Inventory Wood", buildingInstance.inventoryStorageWOOD);
                    buildingInstance.inventoryStorageSTONE = EditorGUILayout.IntField("Inventory Stone", buildingInstance.inventoryStorageSTONE);
                    buildingInstance.inventoryStorageBERRY = EditorGUILayout.IntField("Inventory Berry", buildingInstance.inventoryStorageBERRY);
                    buildingInstance.maxInventoryStorage = EditorGUILayout.IntField("Max Inventory Storage", buildingInstance.maxInventoryStorage);
                    break;
                
                case BuildingType.House:
                    EditorGUILayout.LabelField("House Settings", EditorStyles.boldLabel);
                    buildingInstance.population = EditorGUILayout.IntField("Population", buildingInstance.population);
                    buildingInstance.populationWorkerHouse = EditorGUILayout.IntField("Population Worker House", buildingInstance.populationWorkerHouse);
                    buildingInstance.maxPopulation = EditorGUILayout.IntField("Max Population", buildingInstance.maxPopulation);
                    buildingInstance.berryStorageHouse = EditorGUILayout.IntField("Berry Storage", buildingInstance.berryStorageHouse);
                    break;
            
                case BuildingType.FarmBerry:
                    EditorGUILayout.LabelField("FarmBerry Settings", EditorStyles.boldLabel);
                    EditorGUILayout.PropertyField(workerFarmBerryList, new GUIContent("Worker List"), true);
                    buildingInstance.berryStorage = EditorGUILayout.IntField("Berry Storage", buildingInstance.berryStorage);
                    buildingInstance.maxBerryStorage = EditorGUILayout.IntField("Max Berry Storage", buildingInstance.maxBerryStorage);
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