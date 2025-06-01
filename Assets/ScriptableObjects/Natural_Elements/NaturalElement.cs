using UnityEngine;
using Scripts.Natural_Element;
using UnityEngine.Tilemaps;

namespace ScriptableObjects.Natural_Elements
{
    [CreateAssetMenu(fileName = "NewNaturalElement", menuName = "NaturalElement")]
    public class NaturalElement : ScriptableObject
    {
        public NaturalElementType Type;
        public int height;
        public int width;
        public int maxYield;
        public int minYield;
        public int woodYield;
        public int berryYield;
        public int stoneYield;
        public int ironYield;
        public int goldYield;
        public int diamondYield;
        public int wheatYield;
        
        [SerializeField] public Sprite screenNaturalElement;
        
        [Header("Tree Settings")]
        [SerializeField, HideInInspector] public TileBase[] treeSprite;
        
        [Header("Rock Settings")]
        [SerializeField, HideInInspector] public TileBase[] rockSprite;
        
        [Header("Well Settings")]
        [SerializeField, HideInInspector] public TileBase[] wellSprite;
        
        [Header("Berry Settings")]
        [SerializeField, HideInInspector] public TileBase[] berrySprite;
        
        [Header("Iron Settings")]
        [SerializeField, HideInInspector] public TileBase[] ironSprite;
        
        [Header("Gold Settings")]
        [SerializeField, HideInInspector] public TileBase[] goldSprite;
        
        [Header("Diamond Settings")]
        [SerializeField, HideInInspector] public TileBase[] diamondSprite;
        
        [Header("Wheat Settings")]
        [SerializeField, HideInInspector] public TileBase[] wheatSprite;
    }
}