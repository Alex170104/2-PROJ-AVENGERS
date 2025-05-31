using System;
using System.Collections.Generic;
using ScriptableObjects.Natural_Elements;
using Scripts;
using Scripts.Natural_Element;
using UnityEngine;
using UnityEngine.Tilemaps;

public class placementNaturalElement : MonoBehaviour
{

    [SerializeField] private NaturalElementInstance _naturalElementInstance;
    public GameObject naturalElementPrefab;
    [SerializeField] private icones _icones;
    private int buildingCounter = 0;
    private infoTiles infoTiles;

    private Dictionary<NaturalElementType, Action<Vector3Int, Tilemap, NaturalElement, NaturalElementInstance, int>> elementTypeActions;
    // private Dictionary<NaturalElementType, Action<NaturalElementInstance, int>> elementTypeActionsYield;
    private MapManager mapManager;

    [SerializeField] private NaturalElementManager naturalElementManager;
    
    private void Awake()
    {
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        infoTiles = FindObjectOfType<infoTiles>();
        Tilemap surfaceBelow = GameObject.Find("SurfaceBelow")?.GetComponent<Tilemap>();
        Tilemap surface = GameObject.Find("Surface")?.GetComponent<Tilemap>();
        Tilemap surfaceTop = GameObject.Find("SurfaceTop")?.GetComponent<Tilemap>();
        Tilemap surfaceTop2 = GameObject.Find("SurfaceTop2")?.GetComponent<Tilemap>();
        if (naturalElementManager == null)
        {
            Debug.LogError("NaturalElementManager non trouvé dans la scène !");
            return;
        }
        if (surfaceBelow == null)
        {
            Debug.LogError("La Tilemap 'SurfaceBelow' est introuvable !");
            return;
        }
        if (surface == null)
        {
            Debug.LogError("La Tilemap 'Surface' est introuvable !");
            return;
        }
        if (surfaceTop == null)
        {
            Debug.LogError("La Tilemap 'SurfaceTop' est introuvable !");
            return;
        }
        if (surfaceTop2 == null)
        {
            Debug.LogError("La Tilemap 'SurfaceTop2' est introuvable !");
            return;
        }
        
        // elementTypeActionsYield = new Dictionary<NaturalElementType, Action<NaturalElementInstance, int>>
        // {
        //     { NaturalElementType.Tree, (instance, yield) => instance.naturalElement.woodYield = yield },
        //     { NaturalElementType.Rock, (instance, yield) => instance.naturalElement.stoneYield = yield },
        //     { NaturalElementType.BerryBush, (instance, yield) => instance.naturalElement.berryYield = yield }
        // };

        // Initialisation du dictionnaire
        elementTypeActions = new Dictionary<NaturalElementType, Action<Vector3Int, Tilemap, NaturalElement, NaturalElementInstance, int>>
        {
            { NaturalElementType.Tree, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.woodYield = yield;
                    if (elementData.treeSprite != null && elementData.treeSprite.Length >= 3)
                    {
                        grid.SetTile(gridPosition, elementData.treeSprite[0]);
                        surfaceTop.SetTile(gridPosition + Vector3Int.up, elementData.treeSprite[1]);
                        surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2, elementData.treeSprite[2]);
                    }
                    else
                    {
                        Debug.LogError("Les sprites pour l'arbre sont incomplets !");
                    }
                }
            },
            { NaturalElementType.Rock, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.stoneYield = yield;
                    if (elementData.rockSprite != null && elementData.rockSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.rockSprite[0]);
                    }
                }
            },
            { NaturalElementType.BerryBush, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.berryYield = yield;
                    if (elementData.berrySprite != null && elementData.berrySprite.Length > 0)
                    {
                        surfaceBelow.SetTile(gridPosition, elementData.berrySprite[0]);
                        surface.SetTile(gridPosition, elementData.berrySprite[1]);
                    }
                }
            },
            { NaturalElementType.Iron, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.ironYield = yield;
                    if (elementData.ironSprite != null && elementData.ironSprite.Length >= 4)
                    {
                        // Placement sur une zone 2x2 tuiles
                        surface.SetTile(gridPosition, elementData.ironSprite[2]);
                        surface.SetTile(gridPosition + Vector3Int.right, elementData.ironSprite[3]);
                        surface.SetTile(gridPosition + Vector3Int.up, elementData.ironSprite[0]);
                        surface.SetTile(gridPosition + Vector3Int.right + Vector3Int.up, elementData.ironSprite[1]);
                    }
                    else
                    {
                        Debug.LogError("Les sprites pour le minerai de fer sont incomplets !");
                    }
                }
            },
            { NaturalElementType.Gold, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.goldYield = yield;
                    if (elementData.goldSprite != null && elementData.goldSprite.Length >= 4)
                    {
                        // Placement sur une zone 2x2 tuiles
                        surface.SetTile(gridPosition, elementData.goldSprite[2]);
                        surface.SetTile(gridPosition + Vector3Int.right, elementData.goldSprite[3]);
                        surface.SetTile(gridPosition + Vector3Int.up, elementData.goldSprite[0]);
                        surface.SetTile(gridPosition + Vector3Int.right + Vector3Int.up, elementData.goldSprite[1]);
                    }
                    else
                    {
                        Debug.LogError("Les sprites pour le minerai de fer sont incomplets !");
                    }
                }
            },
            { NaturalElementType.Diamond, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.diamondYield = yield;
                    if (elementData.diamondSprite != null && elementData.diamondSprite.Length >= 4)
                    {
                        // Placement sur une zone 2x2 tuiles
                        surface.SetTile(gridPosition, elementData.diamondSprite[2]);
                        surface.SetTile(gridPosition + Vector3Int.right, elementData.diamondSprite[3]);
                        surface.SetTile(gridPosition + Vector3Int.up, elementData.diamondSprite[0]);
                        surface.SetTile(gridPosition + Vector3Int.right + Vector3Int.up, elementData.diamondSprite[1]);
                    }
                    else
                    {
                        Debug.LogError("Les sprites pour le minerai de fer sont incomplets !");
                    }
                }
            },
            {
                NaturalElementType.Wheat, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.wheatYield = yield;
                    if (elementData.wheatSprite != null && elementData.wheatSprite.Length >= 3)
                    {
                        surfaceBelow.SetTile(gridPosition, elementData.wheatSprite[0]);
                        surface.SetTile(gridPosition, elementData.wheatSprite[1]);
                        surfaceTop.SetTile(gridPosition + Vector3Int.up * 1, elementData.wheatSprite[2]);
                    }
                    else
                    {
                        Debug.LogError("Les sprites pour le blé sont incomplets !");
                    }
                }
            }
        };
    }

    public void PlaceNaturalElement(Vector3Int gridPosition, NaturalElement elementData, Tilemap grid)
    {
        if (infoTiles.AvailableZone(gridPosition))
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
            else if (elementData.name == "Rock")
            {
                parent = GameObject.Find("Rocks")?.transform;
                if (parent == null)
                {
                    Debug.LogError("Le GameObject 'Rocks' est introuvable dans la scène !");
                    return;
                }
            }
            else if (elementData.name == "Wheat")
            {
                Debug.LogError("ATTEINT");
                parent = GameObject.Find("Wheat")?.transform;
                if (parent == null)
                {
                    Debug.LogError("Le GameObject 'Wheat' est introuvable dans la scène !");
                    return;
                }
            }

            if (naturalElementPrefab == null)
            {
                Debug.LogError("Aucun prefab assigné à 'naturalElementPrefab' !");
                return;
            }

            // for (int i = 0; i < elementData.height; i++)
            // {
            //     for (int j = 0; j < elementData.width; j++)
            //     {
            //         Vector3Int positionTest = new Vector3Int(gridPosition.x + j, gridPosition.y + i, gridPosition.z);
            //         NaturalElementInstance naturalElementInstance = infoTiles.GetNaturalElementAtPosition(positionTest);
            //         if (naturalElementInstance != null)
            //         {
            //             naturalElementManager.DestroyNaturalElement(positionTest, naturalElementInstance.naturalElement);
            //         }
            //     }
            // }

            grid.SetTile(gridPosition, null);

            Vector2 worldPosition =
                grid != null ? grid.CellToWorld(gridPosition) : new Vector3(gridPosition.x, gridPosition.y);
            GameObject newElement = Instantiate(naturalElementPrefab, worldPosition, Quaternion.identity, parent);

            newElement.name =
                $"{_icones.GetElementIcon(elementData.Type.ToString())}{elementData.Type}_{buildingCounter++}";

            NaturalElementInstance instance = newElement.GetComponent<NaturalElementInstance>();
            if (instance != null)
            {
                int randomYield = UnityEngine.Random.Range(elementData.minYield, elementData.maxYield);
                instance.Init(elementData, gridPosition);
                naturalElementManager.AddNaturalElement(instance);

                // Appel de l'action associée au type d'élément
                if (elementTypeActions.TryGetValue(elementData.Type, out var action))
                {
                    action.Invoke(gridPosition, grid, elementData, instance, randomYield);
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
    
    public void PlaceNaturalElementMineral(Vector3Int gridPosition, NaturalElement elementData, Tilemap grid)
{
    int yield = 0;
    
    switch (elementData.name)
    {
        case "Iron":
            yield = elementData.ironYield ;
            break;
        case "Gold":
            yield = elementData.goldYield;
            break;
        case "Diamond":
            yield = elementData.diamondYield;
            break;
        default:
            Debug.LogError($"Aucun parent trouvé pour l'élément {elementData.name} !");
            return;
    }

    
    Vector2 worldPosition = grid.CellToWorld(gridPosition);
    GameObject newElement = Instantiate(naturalElementPrefab, worldPosition, Quaternion.identity);
    newElement.name = $"{_icones.GetElementIcon(elementData.Type.ToString())}{elementData.Type}_{buildingCounter++}";

    NaturalElementInstance instance = newElement.GetComponent<NaturalElementInstance>();
    if (instance == null)
    {
        Debug.LogError("Le prefab n'a pas de composant NaturalElementInstance !");
        return;
    }
    instance.Init(elementData, gridPosition);
    naturalElementManager.AddNaturalElement(instance);

    // Action spécifique selon le type
    if (elementTypeActions.TryGetValue(elementData.Type, out var action))
    {
        action.Invoke(gridPosition, grid, elementData, instance, yield);
    }
    else
    {
        Debug.LogError($"Type d'élément naturel '{elementData.Type}' non pris en charge !");
    }
}

}


