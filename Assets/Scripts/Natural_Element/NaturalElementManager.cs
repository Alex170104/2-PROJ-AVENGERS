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
    public Dictionary<Vector3Int, NaturalElement> naturalElementsDestroyed = new Dictionary<Vector3Int, NaturalElement>();
    private Tilemap surfaceBelow;
    private Tilemap surface;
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

    private void Update()
    {
        if (gameTimeManager != null && gameTimeManager.hours == 4)
        {
            Debug.Log("10h - Regrowing natural elements");
            RegrowElements();
        }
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
    
    private void RegrowElements()
    {
        foreach (var cutElement in naturalElementsDestroyed)
        {
            placementNaturalElement.PlaceNaturalElement(cutElement.Key, cutElement.Value, surface);
        }
        naturalElementsDestroyed.Clear();
    }
}