using System;
using ScriptableObjects.Natural_Elements;
using Scripts;
using Scripts.Natural_Element;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class placementNaturalElement : MonoBehaviour
{
    // private NaturalElementInstance _naturalElementInstance;
    public GameObject naturalElementPrefab;
    [SerializeField] private icones _icones;
    private int buildingCounter = 0;
    [SerializeField] private NaturalElementManager naturalElementManager;

    private void Awake()
    {
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        

    }

    public void PlaceNaturalElement(Vector3Int gridPosition, NaturalElement elementData, Tilemap grid)
    {
        Transform parent = null;
        if (elementData.name == "Tree")
        {
            parent = GameObject.Find("Trees")?.transform;
            if (parent == null)
            {
                Debug.LogError("Le GameObject 'Trees' est introuvable dans la scène !");
                return;
            }
        }
        else if (elementData.name == "BerryBush")
        {
            parent = GameObject.Find("BerryBushes")?.transform;
            if (parent == null)
            {
                Debug.LogError("Le GameObject 'BerryBushTree' est introuvable dans la scène !");
                return;
            }
        }
        
        if (naturalElementPrefab == null)
        {
            Debug.LogError("Aucun prefab assigné à 'naturalElementPrefab' !");
            return;
        }

        grid.SetTile(gridPosition, null);

        Vector2 worldPosition = grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
        GameObject newElement = Instantiate(naturalElementPrefab, worldPosition, Quaternion.identity, parent);

        newElement.name = $"{_icones.GetElementIcon(elementData.Type.ToString())}{elementData.Type}_{buildingCounter++}";

        NaturalElementInstance instance = newElement.GetComponent<NaturalElementInstance>();
        if (instance != null)
        {
            if (elementData.Type == NaturalElementType.Tree)
            {
                int randomValue = Random.Range(1, 101);
                if (randomValue <= 60)
                {
                    elementData.woodYield = 1; // 60% chance to yield 1 wood
                }
                else if(randomValue <= 90)
                {
                    elementData.woodYield = 2; // 30% chance to yield 2 wood
                }
                else
                {
                    elementData.woodYield = 3; // 10% chance to yield 3 wood
                }
            }
            
            if (elementData.Type == NaturalElementType.BerryBush)
            {
                int randomValue = Random.Range(1, 101);
                if (randomValue <= 60)
                {
                    elementData.berryYield = 1; // 60% chance to yield 1 berry
                }
                else if(randomValue <= 90)
                {
                    elementData.berryYield = 2; // 30% chance to yield 2 berry
                }
                else
                {
                    elementData.berryYield = 3; // 10% chance to yield 3 berry
                }
            }
            
            instance.Init(elementData, gridPosition);
            naturalElementManager.AddNaturalElement(instance);
            
            switch (elementData.Type)
            {
                case NaturalElementType.Tree:
                    if (elementData.treeSprite != null && elementData.treeSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.treeSprite[0]);
                    }
                    break;
                case NaturalElementType.Rock:
                    if (elementData.rockSprite != null && elementData.rockSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.rockSprite[0]);
                    }

                    break;
                case NaturalElementType.Water:
                    if (elementData.waterSprite != null && elementData.waterSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.waterSprite[0]);
                    }

                    break;
                
                case NaturalElementType.BerryBush:
                    if (elementData.berrySprite != null && elementData.berrySprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.berrySprite[0]);
                    }
                    break;
            }
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant NaturalElementInstance !");
        }
    }
}


