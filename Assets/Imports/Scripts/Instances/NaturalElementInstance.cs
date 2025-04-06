using UnityEngine;
using Imports.ScriptableObjects.Natural_Elements;

namespace Imports.Scripts
{
    public class NaturalElementInstance : MonoBehaviour
    {
        public NaturalElement naturalElement;
        public Vector3Int position;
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
            this.naturalElement = ScriptableObject.CreateInstance<NaturalElement>();
            this.naturalElement.Type = elementData.Type;
            this.naturalElement.woodYield = elementData.woodYield;
            this.naturalElement.berryYield = elementData.berryYield;
            
            this.naturalElement.treeSprite = elementData.treeSprite;
            this.naturalElement.rockSprite = elementData.rockSprite;
            this.naturalElement.waterSprite = elementData.waterSprite;
            this.naturalElement.berrySprite = elementData.berrySprite;
            
            this.position = gridPosition;

        }
    }
}