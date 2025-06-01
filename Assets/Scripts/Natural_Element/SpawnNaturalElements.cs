using System;
using System.Collections.Generic;
using Scripts;
using Scripts.GameTime;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnNaturalElements : MonoBehaviour
{
    private infoTiles infoTiles;
    private placementNaturalElement placementNaturalElement;
    private MapManager mapManager;
    private GameTimeManager gameTimeManager;
    private NaturalElementManager naturalElementManager;
    
    private void Awake()
    {
        placementNaturalElement = FindObjectOfType<placementNaturalElement>();
        mapManager = FindObjectOfType<MapManager>();
        infoTiles = FindObjectOfType<infoTiles>();
        gameTimeManager = FindObjectOfType<GameTimeManager>();
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
    }

    private void Update()
    {
        if (gameTimeManager != null && gameTimeManager.hours == 4)
        {
            RegrowElements();
        }
    }
    
    private void RegrowElements()
    {
        var elementsToRegrow = new List<NaturalElementInstance>(naturalElementManager.naturalElementsDestroyed);
        foreach (var cutElement in elementsToRegrow)
        {
            naturalElementManager.Regrow(cutElement);
        }
        naturalElementManager.naturalElementsDestroyed.Clear();
    }
   

    public void SpawnNaturalElement(int xCentre, int yCentre, int rayon, int numberOfTrees, int numberOfBerryBush, int numberOfRocks, int numberOfWell)
    {
        List<Vector3Int> possiblePositions = new List<Vector3Int>();
        for (int x = -rayon; x <= rayon; x++)
        {
            for (int y = -rayon; y <= rayon; y++)
            {
                Vector3Int position = new Vector3Int(x + xCentre, y + yCentre, 0);
                if (infoTiles.AvailableZone(position))
                {
                    possiblePositions.Add(position);
                }
            }
        }
        for (int i = 0; i < numberOfTrees && possiblePositions.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, possiblePositions.Count);
            Vector3Int treePosition = possiblePositions[randomIndex];
            placementNaturalElement.PlaceNaturalElement(treePosition, mapManager.treeData, mapManager.surfaceTilemap);
            possiblePositions.RemoveAt(randomIndex);
        }
        for (int i = 0; i < numberOfBerryBush && possiblePositions.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, possiblePositions.Count);
            Vector3Int berryBushPosition = possiblePositions[randomIndex];
            placementNaturalElement.PlaceNaturalElement(berryBushPosition, mapManager.berryData, mapManager.surfaceTilemap);
            possiblePositions.RemoveAt(randomIndex);
        }
        for (int i = 0; i < numberOfRocks && possiblePositions.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, possiblePositions.Count);
            Vector3Int rockPosition = possiblePositions[randomIndex];
            placementNaturalElement.PlaceNaturalElement(rockPosition, mapManager.rockData, mapManager.surfaceTilemap);
            possiblePositions.RemoveAt(randomIndex);
        }
    }

    public void SpawnNaturalElementMineral()
    {
        Vector3Int positionIron1 = new Vector3Int(145, 30, 0);
        Vector3Int positionIron2 = new Vector3Int(140, 32, 0);
        Vector3Int positionIron3 = new Vector3Int(142, 35, 0);
        Vector3Int positionGold1 = new Vector3Int(150, 0, 0);
        Vector3Int positionGold2 = new Vector3Int(145, -3, 0);
        Vector3Int positionGold3 = new Vector3Int(148, 3, 0);
        Vector3Int positionDiamond1 = new Vector3Int(135, 0, 0);
        Vector3Int positionDiamond2 = new Vector3Int(139, 5, 0);
        Vector3Int positionDiamond3 = new Vector3Int(133, 3, 0);
        
        placementNaturalElement.PlaceNaturalElementMineral(positionIron1, mapManager.ironData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionGold1, mapManager.goldData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionDiamond1, mapManager.diamondData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionIron2, mapManager.ironData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionGold2, mapManager.goldData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionDiamond2, mapManager.diamondData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionIron3, mapManager.ironData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionGold3, mapManager.goldData, mapManager.surfaceTilemap);
        placementNaturalElement.PlaceNaturalElementMineral(positionDiamond3, mapManager.diamondData, mapManager.surfaceTilemap);
        
    }
}