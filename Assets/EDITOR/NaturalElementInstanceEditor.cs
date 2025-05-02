using Scripts.Natural_Element;
using UnityEditor;

namespace Scripts
{
    [CustomEditor(typeof(NaturalElementInstance))]
    public class NaturalElementInstanceEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            NaturalElementInstance naturalElementInstance = (NaturalElementInstance)target;
            
            naturalElementInstance.naturalElement.Type = (NaturalElementType)EditorGUILayout.EnumPopup("Elements Type", naturalElementInstance.naturalElement.Type);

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
                
                case NaturalElementType.Rock:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("🪨 Rock Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("stoneYield", naturalElementInstance.naturalElement.stoneYield);
                    break;
                
                case NaturalElementType.Well:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("💧 Well Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("waterYield", naturalElementInstance.naturalElement.waterYield);
                    break;
            }
        }
    }
}