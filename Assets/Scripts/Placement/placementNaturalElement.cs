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

        // Initialisation du dictionnaire
        elementTypeActions = new Dictionary<NaturalElementType, Action<Vector3Int, Tilemap, NaturalElement, NaturalElementInstance, int>>
        {
            { NaturalElementType.Tree, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.woodYield = yield;
                    if (elementData.treeSprite != null && elementData.treeSprite.Length >= 3)
                    {
                        grid.SetTile(gridPosition, elementData.treeSprite[1]);
                        surfaceTop.SetTile(gridPosition + Vector3Int.up, elementData.treeSprite[2]);
                        surfaceTop2.SetTile(gridPosition + Vector3Int.up * 2, elementData.treeSprite[3]);
                    }
                }
            },
            { NaturalElementType.Rock, (gridPosition, grid, elementData, instance, yield) =>
                {
                    instance.naturalElement.stoneYield = yield;
                    if (elementData.rockSprite != null && elementData.rockSprite.Length > 0)
                    {
                        grid.SetTile(gridPosition, elementData.rockSprite[1]);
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
                    return;
                }
            }
            else if (elementData.name == "BerryBush")
            {
                parent = GameObject.Find("BerryBushes")?.transform;
                if (parent == null)
                {
                    return;
                }
            }
            else if (elementData.name == "Rock")
            {
                parent = GameObject.Find("Rocks")?.transform;
                if (parent == null)
                {
                    return;
                }
            }
            else if (elementData.name == "Wheat")
            {
                parent = GameObject.Find("Wheat")?.transform;
                if (parent == null)
                {
                    return;
                }
            }

            if (naturalElementPrefab == null)
            {
                return;
            }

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
    }

    
    Vector2 worldPosition = grid.CellToWorld(gridPosition);
    GameObject newElement = Instantiate(naturalElementPrefab, worldPosition, Quaternion.identity);
    newElement.name = $"{_icones.GetElementIcon(elementData.Type.ToString())}{elementData.Type}_{buildingCounter++}";

    NaturalElementInstance instance = newElement.GetComponent<NaturalElementInstance>();
    if (instance == null)
    {
        return;
    }
    instance.Init(elementData, gridPosition);
    naturalElementManager.AddNaturalElement(instance);

    // Action spécifique selon le type
    if (elementTypeActions.TryGetValue(elementData.Type, out var action))
    {
        action.Invoke(gridPosition, grid, elementData, instance, yield);
    }
}
    

}


