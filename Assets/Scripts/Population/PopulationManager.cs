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
        private Worker.WorkerManager workerManager;
        private Happiness happiness;
        public GameObject workerPrefab;
        public ScriptableObjects.Workers.Worker workerData;
        

        private void Awake()
        {
            buildingManager = FindObjectOfType<BuildingManager>();
            workerManager = FindObjectOfType<Worker.WorkerManager>();
            happiness = FindObjectOfType<Happiness>();
        }
        
        private void Start()
        {
            if (buildingManager != null && workerManager != null)
            {
                StartCoroutine(AdjustPopulationOverTime());
            }
            
        }

        // private void Update()
        // {
        //     GameTimeManager gameTimeManager = FindObjectOfType<GameTimeManager>();
        //     if (gameTimeManager != null && gameTimeManager.hours == 12 && gameTimeManager.minutes == 0)
        //     {
        //         SendWorkersHomeToEat();
        //     }
        //     else if (gameTimeManager != null && gameTimeManager.hours == 20 && gameTimeManager.minutes == 0)
        //     {
        //         SendWorkersHomeToSleep();
        //     }
        // }
        
        public int CheckPopulation()
        {
            int totalCurrentPopulation = workerManager.GetTotalWorkers();
            return totalCurrentPopulation;
        }
    
        public int CheckTotalAvailableHouseSpace()
        {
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
                happiness?.UpdateHappiness();
                yield return new WaitForSeconds(1f);
            }
        }
        
        private void AdjustPopulation()
        {
            int totalHouseSpace = CheckTotalAvailableHouseSpace();
            
            if (happiness != null && happiness.CurrentHappiness < 40)
            {
                Debug.Log("Le bonheur est trop élevé, aucun worker ne sera ajouté.");
                return;
            }
            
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
            Transform parent = null;
            {
                parent = GameObject.Find("Workers")?.transform;
                if (parent == null)
                {
                    Debug.LogError("Le GameObject 'Workers est introuvable dans la scène !");
                    return;
                }
            }
            
            if (workerManager == null) return;

            Vector3 randomPosition = house.transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0);
            GameObject newWorker = Instantiate(workerPrefab, randomPosition, Quaternion.identity, parent);
            WorkerInstance instance = newWorker.GetComponent<WorkerInstance>();

            newWorker.name = $"{GetWorkerIcon(workerData.name)}{workerData.name}_{workerManager.workers.Count}";

            if (instance != null)
            {
                instance.Init(workerData, Vector3Int.zero, null);
                workerManager.AddWorker(instance);
                
                house.currentPopulation++;
                house.houseWorkers.Add(instance);
                instance.assignedHouse = house;
                FindObjectOfType<BerryTask>().StartWorkerRoutine(instance);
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
        
        private void SendWorkersHomeToEat()
        {
            foreach (var worker in workerManager.workers)
            {
                if (worker.assignedHouse != null)
                {
                    worker.targetPosition = worker.assignedHouse.transform.position;
                    worker.isOnPurpose = true;
                    worker.stayDuration = 6f;
                    Debug.Log($"Worker {worker.name} retourne à la maison pour manger.");

                    if (worker.assignedHouse.berryStorageHouse > 0)
                    {
                        int berriesToEat = Mathf.Min(1, worker.assignedHouse.berryStorageHouse);
                        worker.assignedHouse.berryStorageHouse -= berriesToEat;
                        worker.hunger = Mathf.Max(0, worker.hunger - berriesToEat);
                        Debug.Log($"Worker {worker.name} a mangé {berriesToEat} baies. Faim restante : {worker.hunger}");
                    }
                    else
                    {
                        Debug.Log($"Worker {worker.name} n'a pas trouvé de baies à manger.");
                    }
                }
            }
        }
        
        private void SendWorkersHomeToSleep()
        {
            foreach (var worker in workerManager.workers)
            {
                if (worker.assignedHouse != null)
                {
                    worker.targetPosition = worker.assignedHouse.transform.position;
                    Debug.Log($"Worker {worker.name} retourne à la maison pour sleep.");
                }
            }
        }
    }
}