using UnityEngine;
using Imports.Scripts.Natural_Element;
using UnityEngine.Tilemaps;

namespace Imports.ScriptableObjects.Natural_Elements
{
    [CreateAssetMenu(fileName = "NewNaturalElement", menuName = "NaturalElement")]
    public class NaturalElement : ScriptableObject
    {
        public NaturalElementType Type;
        public int woodYield;
        
        [Header("Tree Settings")]
        [SerializeField, HideInInspector] public TileBase[] treeSprite;
        
        [Header("Rock Settings")]
        [SerializeField, HideInInspector] public TileBase[] rockSprite;
        
        [Header("Water Settings")]
        [SerializeField, HideInInspector] public TileBase[] waterSprite;
    }
}