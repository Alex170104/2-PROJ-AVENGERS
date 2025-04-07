using System.Collections;
using Imports.ScriptableObjects.Workers;
using Imports.Scripts.PRODUCTION_Buildings;
using UnityEngine;


namespace Imports.Scripts.Population
{
    public class PopulationManager : MonoBehaviour
    {
        private BuildingManager buildingManager;
        private WorkerManager workerManager;
        public GameObject workerPrefab;
        public Worker workerData;
        private Happiness happiness;

        private void Awake()
        {
            buildingManager = FindObjectOfType<BuildingManager>();
            workerManager = FindObjectOfType<WorkerManager>();
        }
        
        private void Start()
        {
            if (buildingManager != null && workerManager != null)
            {
                StartCoroutine(AdjustPopulationOverTime());
            }
        }
        
        public int CheckPopulation()
        {
            // if (buildingManager == null) return 0;
            
            int totalCurrentPopulation = workerManager.GetTotalWorkers();
            return totalCurrentPopulation;
        }
    
        public int CheckTotalAvailableHouseSpace()
        {
            // if (buildingManager == null) return 0;
            
            int totalAvailableSpace = 0;
            foreach (var buildingInstance in buildingManager.buildings)
            {
                if (buildingInstance.building.Type == BuildingType.House)
                {
                    totalAvailableSpace += buildingInstance.maxPopulation - buildingInstance.currentPopulation;
                }
            }
            return totalAvailableSpace;
        }
        
        private IEnumerator AdjustPopulationOverTime()
        {
            while (true)
            {
                AdjustPopulation();
                if (happiness.GetGlobalHappiness() <= 50)
                {
                    yield return new WaitForSeconds(1f); //a changer
                }
                else if (happiness.GetGlobalHappiness() <= 70)
                {
                    yield return new WaitForSeconds(1f); //a changer
                }
                else if (happiness.GetGlobalHappiness() <= 100)
                {
                    yield return new WaitForSeconds(1f); //a changer
                }
                
            }
        }
        
        private void AdjustPopulation()
        {
            int totalPopulation = CheckPopulation();
            int totalHouseSpace = CheckTotalAvailableHouseSpace();
            
            Debug.Log("Total Population: " + totalPopulation);
            Debug.Log("Total House Space: " + totalHouseSpace);
            
            if (0 < totalHouseSpace)
            {
                foreach (var buildingInstance in buildingManager.buildings)
                {
                    if (buildingInstance.building.Type == BuildingType.House && buildingInstance.currentPopulation < buildingInstance.maxPopulation)
                    {
                        AddWorker(buildingInstance);
                        break;
                    }
                }
            }
        }
        
        public void AddWorker(BuildingInstance house)
        {
            if (workerManager == null) return;

            Vector3 randomPosition = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), 0);
            GameObject newWorker = Instantiate(workerPrefab, randomPosition, Quaternion.identity);
            WorkerInstance instance = newWorker.GetComponent<WorkerInstance>();

            newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{workerManager.workers.Count}";

            if (instance != null)
            {
                instance.Init(workerData, Vector3Int.zero, null);
                workerManager.AddWorker(instance);
                
                house.currentPopulation++;
                house.houseWorkers.Add(instance);
                instance.assignedHouse = house;
            }
        }
        
        private void RemoveWorker()
        {
            if (workerManager == null || workerManager.workers.Count == 0) return;
            
            WorkerInstance workerToRemove = workerManager.workers[workerManager.workers.Count - 1];
            workerManager.RemoveWorker(workerToRemove);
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