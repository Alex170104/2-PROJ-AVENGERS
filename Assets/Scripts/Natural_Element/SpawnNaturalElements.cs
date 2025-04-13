using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpawnNaturalElements : MonoBehaviour
{
    private tilesType tilesType;
    private placementNaturalElement placementNaturalElement;
    private MapManager mapManager;
    
    private void Awake()
    {
        placementNaturalElement = FindObjectOfType<placementNaturalElement>();
        mapManager = FindObjectOfType<MapManager>();
        tilesType = FindObjectOfType<tilesType>();
    }
    
    public void SpawnNaturalElement(int xCentre, int yCentre, int rayon, int numberOfTrees, int numberOfBerryBush)
    {
        List<Vector3Int> possiblePositions = new List<Vector3Int>();
        for (int x = -rayon; x <= rayon; x++)
        {
            for (int y = -rayon; y <= rayon; y++)
            {
                Vector3Int position = new Vector3Int(x + xCentre, y + yCentre, 0);
                if (tilesType.GetWaterTile(position) == null && tilesType.GetSurfaceTile(position) == null)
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
}