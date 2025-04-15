using ScriptableObjects.Workers;
using UnityEditor;

namespace Scripts
{
    [CustomEditor(typeof(ScriptableObjects.Workers.Worker))]
    public class WorkerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            ScriptableObjects.Workers.Worker worker = (ScriptableObjects.Workers.Worker)target;
        }
    }
}