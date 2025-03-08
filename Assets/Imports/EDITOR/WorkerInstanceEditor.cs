using UnityEditor;

namespace Imports.Scripts
{
    [CustomEditor(typeof(WorkerInstance))]
    public class WorkerInstanceEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            WorkerInstance workerInstance = (WorkerInstance)target;
                
            // workerInstance.worker.Type = (BuildingType)EditorGUILayout.EnumPopup("Building Type", buildingInstance.building.Type);
            
            EditorGUILayout.LabelField("Worker Settings", EditorStyles.boldLabel);
            EditorGUILayout.IntField("Health", workerInstance.health);
            EditorGUILayout.IntField("Hunger", workerInstance.hunger);
            EditorGUILayout.IntField("Thirst", workerInstance.thirst);
            EditorGUILayout.IntField("Age", workerInstance.age);
            EditorGUILayout.IntField("Speed", workerInstance.speed);
            
            EditorGUILayout.LabelField("Assigned House", EditorStyles.boldLabel);
            workerInstance.assignedHouse = (BuildingInstance)EditorGUILayout.ObjectField("Assigned House", workerInstance.assignedHouse, typeof(BuildingInstance), true);
            
            EditorGUILayout.LabelField("Assigned Building Job", EditorStyles.boldLabel);
            workerInstance.assignedBuilding = (BuildingInstance)EditorGUILayout.ObjectField("Assigned Building Job", workerInstance.assignedBuilding, typeof(BuildingInstance), true);
        }
    }
}