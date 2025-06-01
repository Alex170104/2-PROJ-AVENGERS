using System.Collections.Generic;
using UnityEngine;
using ScriptableObjects.Natural_Elements;
using Scripts.Natural_Element;
using UnityEngine.Tilemaps;

namespace Scripts
{
    public class NaturalElementInstance : MonoBehaviour
    {
        public NaturalElement naturalElement;
        public List<Vector3Int> positions = new List<Vector3Int>();
        private NaturalElementManager naturalElementManager;
        private SpriteRenderer spriteRenderer;
        private Tilemap surfaceBelow;
        private Tilemap surface;
        private Tilemap surfaceTop;
        private Tilemap surfaceTop2;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            surfaceBelow = GameObject.Find("SurfaceBelow")?.GetComponent<Tilemap>();
            surface = GameObject.Find("Surface")?.GetComponent<Tilemap>();
            surfaceTop = GameObject.Find("SurfaceTop")?.GetComponent<Tilemap>();
            surfaceTop2 = GameObject.Find("SurfaceTop2")?.GetComponent<Tilemap>();
            naturalElementManager = GameObject.Find("NaturalElementManager").GetComponent<NaturalElementManager>();
            if (spriteRenderer == null)
            {
                Debug.LogError("No SpriteRenderer found on the NaturalElementInstance!");
            }
            if (surfaceBelow == null)
            {
                Debug.LogError("La Tilemap 'SurfaceBelow' est introuvable !");
            }
            if (surface == null)
            {
                Debug.LogError("La Tilemap 'Surface' est introuvable !");
            }
            if (surfaceTop == null)
            {
                Debug.LogError("La Tilemap 'SurfaceTop' est introuvable !");
            }
            if (surfaceTop2 == null)
            {
                Debug.LogError("La Tilemap 'SurfaceTop2' est introuvable !");
            }
            if (naturalElementManager == null)
            {
                Debug.LogError("NaturalElementManager not found in the scene.");
            }
        }

        public void Init(NaturalElement elementData, Vector3Int gridPosition)
        {
            naturalElement = ScriptableObject.CreateInstance<NaturalElement>();

            naturalElement.Type = elementData.Type;

            naturalElement.woodYield = elementData.woodYield;
            naturalElement.berryYield = elementData.berryYield;
            naturalElement.stoneYield = elementData.stoneYield;
            naturalElement.ironYield = elementData.ironYield;
            naturalElement.goldYield = elementData.goldYield;
            naturalElement.diamondYield = elementData.diamondYield;
            naturalElement.wheatYield = elementData.wheatYield;

            naturalElement.treeSprite = elementData.treeSprite;
            naturalElement.rockSprite = elementData.rockSprite;
            naturalElement.berrySprite = elementData.berrySprite;
            naturalElement.ironSprite = elementData.ironSprite;
            naturalElement.goldSprite = elementData.goldSprite;
            naturalElement.diamondSprite = elementData.diamondSprite;
            naturalElement.wheatSprite = elementData.wheatSprite;
            
            for (int i = 0; i < elementData.height; i++)
            {
                for (int j = 0; j < elementData.width; j++)
                {
                    positions.Add(gridPosition + Vector3Int.up * i + Vector3Int.right * j);
                }
            }
        }
        
        public void DestroyNaturalElement(Vector3Int gridPosition, NaturalElement elementData)
        {
            if (elementData == null)
            {
                Debug.LogError("Aucun élément naturel fourni pour la destruction !");
                return;
            }
            
            naturalElementManager.naturalElements.Remove(this);

            switch (elementData.Type)
            {
                case NaturalElementType.Tree:
                    surface.SetTile(gridPosition, null);
                    surfaceTop.SetTile(gridPosition + Vector3Int.up, null);
                    surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2, null);
                    break;
                case NaturalElementType.Rock:
                    surface.SetTile(gridPosition, null);
                    break;
                case NaturalElementType.BerryBush:
                    surface.SetTile(gridPosition, null);
                    break;
                case NaturalElementType.Wheat:
                    surfaceBelow.SetTile(gridPosition, null);
                    surface.SetTile(gridPosition, null);
                    surfaceTop.SetTile(gridPosition + Vector3Int.up, null);
                    break;
                default:
                    Debug.LogError($"Type d'élément naturel '{elementData.Type}' non pris en charge pour la destruction !");
                    break;
            }
        }
        
        public void PlaceDeadTree(Vector3Int gridPosition, NaturalElement elementData)
        {
            if (elementData == null)
            {
                Debug.LogError("Aucun élément naturel fourni pour la destruction !");
                return;
            }
            
            naturalElementManager.naturalElementsDestroyed.Add(gridPosition, elementData);

            switch (elementData.Type)
            {
                case NaturalElementType.Tree:
                    surfaceBelow.SetTile(gridPosition, elementData.treeSprite[0]);
                    break;
                case NaturalElementType.Rock:
                    surfaceBelow.SetTile(gridPosition, elementData.rockSprite[0]);
                    break;
                case NaturalElementType.BerryBush:
                    surfaceBelow.SetTile(gridPosition, elementData.berrySprite[0]);
                    break;
                case NaturalElementType.Wheat:
                    surfaceBelow.SetTile(gridPosition, elementData.wheatSprite[0]);
                    break;
                default:
                    Debug.LogError($"Type d'élément naturel '{elementData.Type}' non pris en charge pour la destruction !");
                    break;
            }
        }
    }
}