using System.Collections.Generic;
using UnityEngine;
using ScriptableObjects.Natural_Elements;
using Scripts.Natural_Element;

namespace Scripts
{
    public class NaturalElementInstance : MonoBehaviour
    {
        public NaturalElement naturalElement;
        public List<Vector3Int> positions = new List<Vector3Int>();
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
            naturalElement.waterYield = elementData.waterYield;

            naturalElement.treeSprite = elementData.treeSprite;
            naturalElement.rockSprite = elementData.rockSprite;
            naturalElement.wellSprite = elementData.wellSprite;
            naturalElement.berrySprite = elementData.berrySprite;
            
            // Les coordonées ne sont pas les mêmes en focntion du type
            if (naturalElement.Type == NaturalElementType.BerryBush || naturalElement.Type == NaturalElementType.Tree)
            {
                elementData.height = 1;
                elementData.width = 1;
            }
            else if (naturalElement.Type == NaturalElementType.Rock)
            {
                elementData.height = 2;
                elementData.width = 2;
            }
            
            for (int i = 0; i < elementData.height; i++)
            {
                for (int j = 0; j < elementData.width; j++)
                {
                    positions.Add(gridPosition + Vector3Int.up * i + Vector3Int.right * j);
                }
            }
        }
    }
}