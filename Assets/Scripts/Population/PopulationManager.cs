using System.Collections;
using ScriptableObjects.Workers;
using Scripts.GameTime;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Scripts.Population
{
    public class PopulationManager : MonoBehaviour
    {
        private BuildingManager buildingManager;
        private WorkerManager workerManager;
        private GameTimeManager cachedGameTimeManager; // Mise en cache
        public GameObject workerPrefab;
        public Worker workerData;
        private Happiness happiness;

        private void Awake()
        {
            buildingManager = FindObjectOfType<BuildingManager>();
            workerManager = FindObjectOfType<WorkerManager>();
            cachedGameTimeManager = FindObjectOfType<GameTimeManager>(); // Initialisation
        }

        private void AddWorker(BuildingInstance house)
        {
            if (workerManager == null) return;

            Vector3 randomPosition = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), 0);
            GameObject newWorker = Instantiate(workerPrefab, randomPosition, Quaternion.identity);

            if (newWorker.TryGetComponent(out WorkerInstance instance))
            {
                newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{workerManager.workers.Count}";

                // Utilisation de la référence mise en cache
                instance.Init(workerData, Vector3Int.zero, null, cachedGameTimeManager);

                workerManager.AddWorker(instance);

                house.currentPopulation++;
                house.houseWorkers.Add(instance);
                instance.assignedHouse = house;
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
}