using Imports.Scripts.Natural_Element;
using UnityEditor;

namespace Imports.Scripts
{
    [CustomEditor(typeof(NaturalElementInstance))]
    public class NaturalElementInstanceEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            NaturalElementInstance naturalElementInstance = (NaturalElementInstance)target;
            
            naturalElementInstance.naturalElement.Type = (NaturalElementType)EditorGUILayout.EnumPopup("Building Type", naturalElementInstance.naturalElement.Type);

            switch (naturalElementInstance.naturalElement.Type)
            {
                case NaturalElementType.Tree:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🌳 Tree Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("woodYield", naturalElementInstance.naturalElement.woodYield);
                    break;
                
                case NaturalElementType.BerryBush:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🍓 Berry Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("berryYield", naturalElementInstance.naturalElement.berryYield);
                    break;
            }
        }
    }
}