using Imports.ScriptableObjects.Workers;
using UnityEditor;

namespace Imports.Scripts
{
    [CustomEditor(typeof(Worker))]
    public class WorkerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            Worker worker = (Worker)target;
            worker.workerName = EditorGUILayout.TextField("Worker Name", worker.workerName);
        }
    }
}