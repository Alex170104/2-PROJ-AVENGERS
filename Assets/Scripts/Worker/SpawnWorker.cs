
using System;
using System.Collections.Generic;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using Worker;

public class SpawnWorkers : MonoBehaviour
{
    private buildingPlacement buildingPlacement;
    private MapManager mapManager;
    private infoTiles infoTiles;
    public GameObject workerPrefab;
    public ScriptableObjects.Workers.Worker workerData;
    private WorkerManager workerManager;

    private void Update()
    {
        CheckAvailableHouses();
    }

    private void CheckAvailableHouses()
    {
        foreach (var worker in workerManager.workers)
        {
            if (worker.assignedHouse == null)
            {
                BuildingInstance availableHouse = FindAvailableHouse();
                if (availableHouse != null)
                {
                    worker.targetPosition = availableHouse.transform.position;
                    worker.state = WorkerState.Moving;
                    worker.assignedHouse = availableHouse;
                    availableHouse.assignedWorkers.Add(worker);
                    availableHouse.currentPopulation += 1;
                    
                    worker.OnArrivalAction = (w) =>
                    {
                        w.state = WorkerState.Idle;
                        
                    };
                }
            }
        }
    }
    
    private BuildingInstance FindAvailableHouse()
    {
        foreach (var building in FindObjectOfType<BuildingManager>().buildings)
        {
            if (building.building.Type == BuildingType.House && building.assignedWorkers.Count < building.maxPopulation)
            {
                return building;
            }
        }
        return null;
    }

    private void Awake()
    {
        mapManager = FindObjectOfType<MapManager>();
        infoTiles = FindObjectOfType<infoTiles>();
        workerManager = FindObjectOfType<WorkerManager>();
    }
    
    public void SpawnWorker(int xCentre, int yCentre, int rayon, int numberOfWorker)
    {
        Transform parent = null;
        {
            parent = GameObject.Find("Workers")?.transform;
            if (parent == null)
            {
                Debug.LogError("Le GameObject 'Workers est introuvable dans la scène !");
                return;
            }
        }
        
        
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
        
        System.Random random = new System.Random();
        
        for (int i = 0; i < numberOfWorker; i++)
        {
            if (possiblePositions.Count == 0)
            {
                Debug.LogWarning("Pas assez de positions disponibles pour tous les travailleurs.");
                break;
            }

            int randomIndex = random.Next(possiblePositions.Count);
            Vector3Int spawnPosition = possiblePositions[randomIndex];
            possiblePositions.RemoveAt(randomIndex);

            GameObject newWorker = Instantiate(workerPrefab, spawnPosition, Quaternion.identity, parent);
            WorkerInstance instance = newWorker.GetComponent<WorkerInstance>();

            newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{workerManager.workers.Count}";
        
            if (instance != null)
            {
                instance.Init(workerData, Vector3Int.zero, null);
                workerManager.AddWorker(instance);
            }
        }
    }
    
    private string GetWorkerIcon(string workerName)
    {
        switch (workerName)
        {
            case "Worker":
                return "👷 ";
            default:
                return string.Empty;
        }
    }
}