using UnityEditor;
using UnityEngine;

namespace Scripts
{
    [CustomEditor(typeof(WorkerInstance))]
    public class WorkerInstanceEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            
            // DrawDefaultInspector();
            
            WorkerInstance workerInstance = (WorkerInstance)target;
                
            // workerInstance.worker.Type = (BuildingType)EditorGUILayout.EnumPopup("Building Type", buildingInstance.building.Type);
            
            EditorGUILayout.LabelField("Worker Settings", EditorStyles.boldLabel);
            workerInstance.workerName = EditorGUILayout.TextField("Worker Name", workerInstance.workerName);
            EditorGUILayout.IntField("Health", workerInstance.health);
            EditorGUILayout.IntField("Hunger", workerInstance.hunger);
            EditorGUILayout.IntField("Thirst", workerInstance.thirst);
            
            EditorGUILayout.LabelField("BirthDay", EditorStyles.boldLabel);
            EditorGUILayout.IntField("Hapiness", workerInstance.happiness);
            EditorGUILayout.LabelField("Day", EditorStyles.boldLabel);
            EditorGUILayout.IntField(workerInstance.birthDay);
            EditorGUILayout.LabelField("at Hour", EditorStyles.boldLabel);
            EditorGUILayout.IntField(workerInstance.birthHour);
            
            EditorGUILayout.IntField("Speed", workerInstance.speed);
            EditorGUILayout.IntField("Resources", workerInstance.capacityResource);
            
            EditorGUILayout.LabelField("Ressources Stockées", EditorStyles.boldLabel);
            foreach (var resource in workerInstance.resourceStorage)
            {
                EditorGUILayout.LabelField(resource.Key.ToString(), resource.Value.ToString());
            }
            
            EditorGUILayout.IntField(workerInstance.maxCapacityResource);
            
            
            EditorGUILayout.LabelField("Assigned House", EditorStyles.boldLabel);
            workerInstance.assignedHouse = (BuildingInstance)EditorGUILayout.ObjectField("Assigned House", workerInstance.assignedHouse, typeof(BuildingInstance), true);
            
            EditorGUILayout.LabelField("Assigned Building", EditorStyles.boldLabel);
            workerInstance.assignedBuilding = (BuildingInstance)EditorGUILayout.ObjectField("Assigned Building Job", workerInstance.assignedBuilding, typeof(BuildingInstance), true);
            
            workerInstance.target = (Transform)EditorGUILayout.ObjectField("Target", workerInstance.target, typeof(Transform), true);
            
            EditorGUILayout.LabelField("Job", EditorStyles.boldLabel);
            workerInstance.job = (BuildingInstance)EditorGUILayout.ObjectField("Job", workerInstance.job, typeof(BuildingInstance), true);
            
            EditorGUILayout.LabelField("Worker Type", EditorStyles.boldLabel);
            workerInstance.isTransporter = EditorGUILayout.Toggle("Is Transporter", workerInstance.isTransporter);
            workerInstance.isWorker = EditorGUILayout.Toggle("Is Cutter", workerInstance.isWorker);
            
            EditorGUILayout.LabelField("State", EditorStyles.boldLabel);
            workerInstance.state = (WorkerState)EditorGUILayout.EnumPopup("State", workerInstance.state);
        }
    }
}