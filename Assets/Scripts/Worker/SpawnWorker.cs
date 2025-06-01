
using System;
using System.Collections.Generic;
using System.IO;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using Worker;
using System.Linq;
using UnityEngine.AI;

public class SpawnWorkers : MonoBehaviour
{
    
    private buildingPlacement buildingPlacement;
    private MapManager mapManager;
    private infoTiles infoTiles;
    public GameObject workerPrefab;
    public ScriptableObjects.Workers.Worker workerData;
    private WorkerManager workerManager;
    private NameData nameData;

    private void Update()
    {
        RandomMove();
        CheckAvailableHouses();
    }
    
    private void Awake()
    {
        mapManager = FindObjectOfType<MapManager>();
        infoTiles = FindObjectOfType<infoTiles>();
        workerManager = FindObjectOfType<WorkerManager>();
        nameData = FindObjectOfType<NameData>();
        
        if (nameData != null)
        {
            string filePath = Path.Combine(Application.streamingAssetsPath, "WorkerNames.json");
            nameData.LoadNamesFromJson(filePath);
        }
    }

    private void RandomMove()
    {
        foreach (var worker in workerManager.workers)
        {
            if (worker.job == null && worker.assignedBuilding == null && worker.target == null)
            {
                workerManager.SetRandomTargetPosition(worker);
                worker.state = WorkerState.Moving;
            }
        }
    }

    private void CheckAvailableHouses()
    {
        foreach (var worker in workerManager.workers)
        {
            if (worker.assignedHouse == null && worker.isDead != true)
            {
                BuildingInstance availableHouse = FindAvailableHouse();
                if (availableHouse != null)
                {
                    if (worker.job != null)
                    {
                        worker.assignedHouse = availableHouse;
                        availableHouse.assignedWorkers.Add(worker);
                        availableHouse.currentPopulation += 1;
                    }
                    else
                    {
                        worker.target = availableHouse.positions[0];
                        worker.assignedHouse = availableHouse;
                        availableHouse.assignedWorkers.Add(worker);
                        availableHouse.currentPopulation += 1;

                        worker.OnArrivalAction = (w) =>
                        {
                            //w.state = WorkerState.Idle;
                        };
                    }

                }
            }
        }
    }
    
    private BuildingInstance FindAvailableHouse()
    {
        foreach (var building in FindObjectOfType<BuildingManager>().buildings)
        {
            if (building.building.type == BuildingType.House && building.assignedWorkers.Count < building.maxPopulation)
            {
                return building;
            }
        }
        return null;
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
                if (infoTiles.AvailableZone(position))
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
            
            if (nameData != null)
            {
                string randomName = nameData.GetRandomName();
                newWorker.name = $"- {randomName}";
                instance.workerName = randomName;
            }
            
            if (instance != null)
            {
                instance.Init(workerData, Vector3Int.zero, null);

                // Récupère le SpriteRendererBody même s’il est privé
                var spriteRendererBodyField = typeof(WorkerInstance).GetField("spriteRendererBody", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var spriteRendererBody = spriteRendererBodyField?.GetValue(instance) as SpriteRenderer;
                if (instance.worker != null && instance.worker.workerSprite != null && instance.worker.workerSprite.Length > 0 && spriteRendererBody != null)
                {
                    spriteRendererBody.sprite = instance.worker.workerSprite[0];
                }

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