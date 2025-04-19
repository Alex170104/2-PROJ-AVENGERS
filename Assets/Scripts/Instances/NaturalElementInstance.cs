using System.Collections.Generic;
using UnityEngine;
using ScriptableObjects.Natural_Elements;
using Scripts.Natural_Element;

namespace Scripts
{
    public class NaturalElementInstance : MonoBehaviour
    {
        public NaturalElement naturalElement;
        public List<Vector3> positions = new List<Vector3>();
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.LogError("No SpriteRenderer found on the NaturalElementInstance!");
            }
        }

        public void Init(NaturalElement elementData, Vector3Int gridPosition)
        {
            naturalElement = ScriptableObject.CreateInstance<NaturalElement>();

            naturalElement.Type = elementData.Type;

            naturalElement.woodYield = elementData.woodYield;
            naturalElement.berryYield = elementData.berryYield;
            naturalElement.stoneYield = elementData.stoneYield;

            naturalElement.treeSprite = elementData.treeSprite;
            naturalElement.rockSprite = elementData.rockSprite;
            naturalElement.waterSprite = elementData.waterSprite;
            naturalElement.berrySprite = elementData.berrySprite;
            
            // Les coordonées ne sont pas les mêmes en focntion du type
            if (naturalElement.Type == NaturalElementType.BerryBush)
            {
                positions.Add(gridPosition);
            }
            
            if (naturalElement.Type == NaturalElementType.Tree)
            {
                positions.Add(gridPosition);
                positions.Add(gridPosition + Vector3Int.up);
                positions.Add(gridPosition + Vector3Int.up * 2);
            }
        }
    }
}