using System.Collections.Generic;
using UnityEngine;

public class SpawnNaturalElements : MonoBehaviour
{
    private infoTiles infoTiles;
    private placementNaturalElement placementNaturalElement;
    private MapManager mapManager;
    
    private void Awake()
    {
        placementNaturalElement = FindObjectOfType<placementNaturalElement>();
        mapManager = FindObjectOfType<MapManager>();
        infoTiles = FindObjectOfType<infoTiles>();
    }
    
    public void SpawnNaturalElement(int xCentre, int yCentre, int rayon, int numberOfTrees, int numberOfBerryBush)
    {
        
        List<Vector3Int> possiblePositions = new List<Vector3Int>();
        for (int x = -rayon; x <= rayon; x++)
        {
            for (int y = -rayon; y <= rayon; y++)
            {
                Vector3Int position = new Vector3Int(x + xCentre, y + yCentre, 0);
                if (infoTiles.GetWaterTile(position) == null && infoTiles.GetSurfaceTile(position) == null)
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
    }
    
    public void SpawnRocks(int numberOfRocks)
    {
        for (int i = 0; i < numberOfRocks; i++)
        {
            int randomX = Random.Range(-10, 10);
            int randomY = Random.Range(-10, 10);
            Vector3Int rockPosition = new Vector3Int(randomX, randomY, 0);
            placementNaturalElement.PlaceNaturalElement(rockPosition, mapManager.rockData, mapManager.surfaceTilemap);
        }
    }
}