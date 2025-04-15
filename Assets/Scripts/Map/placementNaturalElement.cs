using System;
using System.Collections.Generic;
using ScriptableObjects.Natural_Elements;
using Scripts;
using Scripts.Natural_Element;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class placementNaturalElement : MonoBehaviour
{

    [SerializeField] private NaturalElementInstance _naturalElementInstance;
    public GameObject naturalElementPrefab;
    [SerializeField] private icones _icones;
    private int buildingCounter = 0;

    private Dictionary<NaturalElementType, Action<Vector3Int, Tilemap, NaturalElement>> elementTypeActions;

    [SerializeField] private NaturalElementManager naturalElementManager;

    private void Awake()
    {
        naturalElementManager = FindObjectOfType<NaturalElementManager>();

        // Initialisation du dictionnaire
        elementTypeActions = new Dictionary<NaturalElementType, Action<Vector3Int, Tilemap, NaturalElement>>
        {
            { NaturalElementType.Tree, (gridPosition, grid, elementData) =>
                {
                    if (elementData.treeSprite != null && elementData.treeSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.treeSprite[0]);
                    }
                }
            },
            { NaturalElementType.Rock, (gridPosition, grid, elementData) =>
                {
                    if (elementData.rockSprite != null && elementData.rockSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.rockSprite[0]);
                    }
                }
            },
            { NaturalElementType.Water, (gridPosition, grid, elementData) =>
                {
                    if (elementData.waterSprite != null && elementData.waterSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.waterSprite[0]);
                    }
                }
            },
            { NaturalElementType.BerryBush, (gridPosition, grid, elementData) =>
                {
                    if (elementData.berrySprite != null && elementData.berrySprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.berrySprite[0]);
                    }
                }
            }
        };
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
            instance.Init(elementData, gridPosition);

            // Appel de l'action associée au type d'élément
            if (elementTypeActions.TryGetValue(elementData.Type, out var action))
            {
                action.Invoke(gridPosition, grid, elementData);
            }
            else
            {
                Debug.LogError($"Type d'élément naturel '{elementData.Type}' non pris en charge !");
            }
        }
        else
        {
            Debug.LogError("Le prefab n'a pas de composant NaturalElementInstance !");
        }
    }
}


