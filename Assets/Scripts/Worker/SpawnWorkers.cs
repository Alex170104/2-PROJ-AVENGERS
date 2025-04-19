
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

    private void Start()
    {
        InvokeRepeating(nameof(CheckAvailableHouses), 0f, 1f);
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
                    
                    worker.OnArrivalAction = (w) =>
                    {
                        w.state = WorkerState.Idle;
                        w.assignedHouse = availableHouse;
                        availableHouse.assignedWorkers.Add(worker);
                        availableHouse.currentPopulation += 1;
                    };
                    
                    Debug.Log($"Worker {worker.name} assigné à la maison {availableHouse.name}");
                }
                else
                {
                    Debug.Log($"Aucune maison disponible pour le worker {worker.name}");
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
        
        GameObject newWorker = Instantiate(workerPrefab, possiblePositions[0], Quaternion.identity, parent);
        WorkerInstance instance = newWorker.GetComponent<WorkerInstance>();

        newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{workerManager.workers.Count}";
        
        if (instance != null)
        {
            instance.Init(workerData, Vector3Int.zero, null);
            workerManager.AddWorker(instance);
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