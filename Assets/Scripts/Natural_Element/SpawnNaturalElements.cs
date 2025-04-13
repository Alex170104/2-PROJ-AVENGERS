using UnityEngine;

public class SpawnNaturalElements : MonoBehaviour
{
    private tilesType tilesType;
    private placementNaturalElement placementNaturalElement;
    private MapManager mapManager;
    
    private void Awake()
    {
        // Initialisation ou récupération des références si nécessaire
        placementNaturalElement = FindObjectOfType<placementNaturalElement>();
        mapManager = FindObjectOfType<MapManager>();
        tilesType = FindObjectOfType<tilesType>();
        if (tilesType == null) 
        {
            Debug.LogError("tilesType not found in the scene.");
        }
    }
    
    public void SpawnTrees(int numberOfTrees)
    {
        
        for (int i = 0; i < numberOfTrees; i++)
        {
            int randomX = Random.Range(-20, 20);
            int randomY = Random.Range(-20, 20);
            Vector3Int treePosition = new Vector3Int(randomX-4, randomY, 0);
            if (tilesType.getGroundTile(treePosition) != null)
            {
                placementNaturalElement.PlaceNaturalElement(treePosition, mapManager.treeData, mapManager.surfaceTilemap);
            }
        }
    }
}