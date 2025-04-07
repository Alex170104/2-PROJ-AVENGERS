using ScriptableObjects.Workers;
using UnityEditor;

namespace Scripts
{
    [CustomEditor(typeof(Worker))]
    public class WorkerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            Worker worker = (Worker)target;
        }
    }
}