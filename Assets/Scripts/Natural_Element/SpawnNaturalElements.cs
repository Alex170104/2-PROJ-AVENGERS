
using ScriptableObjects.Natural_Elements;
using UnityEngine;

public class SpawnNaturalElements : MonoBehaviour
{
    private placementNaturalElement placementNaturalElement;
    private MapManager mapManager;
    
    private void Awake()
    {
        // Initialisation ou récupération des références si nécessaire
        placementNaturalElement = FindObjectOfType<placementNaturalElement>();
        mapManager = FindObjectOfType<MapManager>();
    }
    
    public void SpawnTrees(int numberOfTrees)
    {
        for (int i = 0; i < numberOfTrees; i++)
        {
            int randomX = Random.Range(-10, 10);
            int randomY = Random.Range(-10, 10);
            Vector3Int treePosition = new Vector3Int(randomX, randomY, 0);
            placementNaturalElement.PlaceNaturalElement(treePosition, mapManager.treeData, mapManager.surfaceTilemap);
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