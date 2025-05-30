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
                
                case NaturalElementType.Iron:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Iron Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("ironYield", naturalElementInstance.naturalElement.ironYield);
                    break;
                
                case NaturalElementType.Gold:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Gold Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("goldYield", naturalElementInstance.naturalElement.goldYield);
                    break;
                
                case NaturalElementType.Diamond:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Diamond Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("diamondYield", naturalElementInstance.naturalElement.diamondYield);
                    break;
                
                case NaturalElementType.WheatField:
                    EditorGUILayout.Space();
                    EditorGUILayout.LabelField("Wheat Settings", EditorStyles.boldLabel);
                    EditorGUILayout.IntField("wheatYield", naturalElementInstance.naturalElement.wheatYield);
                    break;
                
                
            }
        }
    }
}