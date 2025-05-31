using System;
using System.Collections.Generic;
using System.Linq;
using ScriptableObjects.Natural_Elements;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NaturalElementManager : MonoBehaviour
{
    public List<NaturalElementInstance> naturalElements = new List<NaturalElementInstance>();
    private Tilemap surfaceBelow;
    private Tilemap surface;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;
    private NaturalElementInstance naturalElementInstance;

    public void Start()
    {
        surfaceBelow = GameObject.Find("SurfaceBelow")?.GetComponent<Tilemap>();
        surface = GameObject.Find("Surface")?.GetComponent<Tilemap>();
        surfaceTop = GameObject.Find("SurfaceTop")?.GetComponent<Tilemap>();
        surfaceTop2 = GameObject.Find("SurfaceTop2")?.GetComponent<Tilemap>();
        
        naturalElementInstance = FindObjectOfType<NaturalElementInstance>();
    }

    public void AddNaturalElement(NaturalElementInstance element)
    {
        naturalElements.Add(element);
    }
    
    public List<NaturalElementInstance> GetNaturalElementsByType(NaturalElementType type)
    {
        var listElements = naturalElements
            .Where(b => b.naturalElement.Type == type)
            .ToList();
        return listElements;
    }
    
    public void DestroyNaturalElement(Vector3Int gridPosition, NaturalElement elementData)
    {
        if (elementData == null)
        {
            Debug.LogError("Aucun élément naturel fourni pour la destruction !");
            return;
        }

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
                surfaceBelow.SetTile(gridPosition, null);
                surface.SetTile(gridPosition + Vector3Int.up, null);
                break;
            case NaturalElementType.Well:
                foreach (Vector3Int position in naturalElementInstance.positions)
                {
                    surface.SetTile(position, null);
                }
                break;
            case NaturalElementType.Wheat:
                surface.SetTile(gridPosition, null);
                surfaceBelow.SetTile(gridPosition + Vector3Int.up, null);
                break;
            default:
                Debug.LogError($"Type d'élément naturel '{elementData.Type}' non pris en charge pour la destruction !");
                break;
        }
        naturalElements.Remove(naturalElementInstance);
        Destroy(gameObject);
    }
}