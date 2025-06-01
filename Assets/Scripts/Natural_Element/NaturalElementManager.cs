using System;
using System.Collections.Generic;
using System.Linq;
using ScriptableObjects.Natural_Elements;
using Scripts;
using Scripts.GameTime;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NaturalElementManager : MonoBehaviour
{
    public List<NaturalElementInstance> naturalElements = new List<NaturalElementInstance>();
    public List<NaturalElementInstance> naturalElementsDestroyed = new List<NaturalElementInstance>();
    private Tilemap surfaceBelow;
    public Tilemap surface;
    private Tilemap surfaceTop;
    private Tilemap surfaceTop2;
    
    private NaturalElementInstance naturalElementInstance;
    [SerializeField] private GameTimeManager gameTimeManager;
    private placementNaturalElement placementNaturalElement;

    public void Start()
    {
        surfaceBelow = GameObject.Find("SurfaceBelow")?.GetComponent<Tilemap>();
        surface = GameObject.Find("Surface")?.GetComponent<Tilemap>();
        surfaceTop = GameObject.Find("SurfaceTop")?.GetComponent<Tilemap>();
        surfaceTop2 = GameObject.Find("SurfaceTop2")?.GetComponent<Tilemap>();
        
        naturalElementInstance = FindObjectOfType<NaturalElementInstance>();
        placementNaturalElement = FindObjectOfType<placementNaturalElement>();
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
    
     
    public void Regrow(NaturalElementInstance instance)
    {
        AddNaturalElement(instance);
        naturalElementsDestroyed.Remove(instance);
        
        switch (instance.naturalElement.Type)
        {
            case NaturalElementType.Tree:
                surfaceBelow.SetTile(instance.positions[0], null);
                surface.SetTile(instance.positions[0], instance.naturalElement.treeSprite[1]);
                surfaceTop.SetTile(instance.positions[0] + Vector3Int.up, instance.naturalElement.treeSprite[2]);
                surfaceTop2.SetTile(instance.positions[0] + Vector3Int.up * 2, instance.naturalElement.treeSprite[3]);
                break;
            case NaturalElementType.Rock:
                surface.SetTile(instance.positions[0], instance.naturalElement.rockSprite[1]);
                break;
            case NaturalElementType.BerryBush:
                surface.SetTile(instance.positions[0], instance.naturalElement.berrySprite[1]);
                break;
            case NaturalElementType.Wheat:
                surfaceBelow.SetTile(instance.positions[0], instance.naturalElement.treeSprite[0]);
                surface.SetTile(instance.positions[0], instance.naturalElement.treeSprite[1]);
                surfaceTop.SetTile(instance.positions[0] + Vector3Int.up, instance.naturalElement.treeSprite[2]);
                break;
            default:
                Debug.LogError($"Type d'élément naturel '{instance.naturalElement.Type}' non pris en charge pour la destruction !");
                break;
        }
    }
    
    
}