using UnityEngine;
using ScriptableObjects.Natural_Elements;

namespace Scripts
{
    public class NaturalElementInstance : MonoBehaviour
    {
        public NaturalElement naturalElement;
        public Vector3 position;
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
            position = transform.position;
            
            this.naturalElement = ScriptableObject.CreateInstance<NaturalElement>();
            
            this.naturalElement.Type = elementData.Type;
            
            this.naturalElement.woodYield = elementData.woodYield;
            this.naturalElement.berryYield = elementData.berryYield;
            this.naturalElement.stoneYield = elementData.stoneYield;
            
            this.naturalElement.treeSprite = elementData.treeSprite;
            this.naturalElement.rockSprite = elementData.rockSprite;
            this.naturalElement.waterSprite = elementData.waterSprite;
            this.naturalElement.berrySprite = elementData.berrySprite;
            
            this.position = gridPosition;

        }
    }
}