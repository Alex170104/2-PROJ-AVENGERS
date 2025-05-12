using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Worker
{
    public class WorkerJob : MonoBehaviour
    {
        private WorkerManager workerManager;
        private BuildingManager buildingManager;
        private Building building;
        
        private JobMarketPlace jobMarketPlace;
        private JobWoodCutter jobWoodCutter;
        // private JobStoneQuarry jobStoneQuarry;
        
        private JobHouse jobHouse;
        
        // private HashSet<WorkerInstance> startedRoutines = new HashSet<WorkerInstance>();

        private void Start()
        {
            if (workerManager == null)
            {
                workerManager = FindObjectOfType<WorkerManager>();
            }
            
            if (jobMarketPlace == null)
            {
                jobMarketPlace = FindObjectOfType<JobMarketPlace>();
            }

            if (jobWoodCutter == null)
            {
                jobWoodCutter = FindObjectOfType<JobWoodCutter>();
            }
            
            // if (jobStoneQuarry == null)
            // {
            //     jobStoneQuarry = FindObjectOfType<JobStoneQuarry>();
            // }
            
            if (jobHouse == null)
            {
                jobHouse = FindObjectOfType<JobHouse>();
            }
            
            // InvokeRepeating(nameof(AssignTemporaryTasksLoop), 0f, 5f);
        }
        
        private void Update()
        {
            CheckAllWorkersJobs();
        }


        public int requiredWorker(BuildingInstance buildingInstance)
        {
            switch (buildingInstance.building.type)
            {
                case BuildingType.MarketPlace:
                    return buildingInstance.workerMarketPlaceRequired;
                case BuildingType.WoodCutter:
                    return buildingInstance.workerWoodCutterRequired;
                case BuildingType.StoneQuarry:
                    return buildingInstance.workerStoneQuarryRequired;
                case BuildingType.Inventory:
                    return 0;
                case BuildingType.FarmBerry:
                    return buildingInstance.workerFarmBerryRequired;
                case BuildingType.Forge:
                    return buildingInstance.workerForgeRequired;
                case BuildingType.House:
                    return 0;
                default:
                    return 0;
            }
        }
        
        public void AssignWorkersToBuilding(BuildingInstance buildingInstance)
        {
            foreach (var worker in workerManager.workers)
            {
                if (worker.job != null)
                {
                    continue;
                }
                
                int currentWorkerCount = buildingInstance.assignedWorkers.Count;
                if (currentWorkerCount >= requiredWorker(buildingInstance))
                {
                    break;
                }
                if (worker.job == null && worker.state == WorkerState.Idle)
                {
                    worker.job = buildingInstance;
                    worker.assignedBuilding = buildingInstance;
                    worker.targetPosition = buildingInstance.positions[0];
                    
                    if (buildingInstance.building.type == BuildingType.WoodCutter || 
                        buildingInstance.building.type == BuildingType.StoneQuarry ||
                        buildingInstance.building.type == BuildingType.FarmBerry ||
                        buildingInstance.building.type == BuildingType.Forge ||
                        buildingInstance.building.type == BuildingType.WaterCollector ||
                        
                        buildingInstance.building.type == BuildingType.MarketPlace)
                    {
                        worker.isWorker = (currentWorkerCount % 2 == 0);
                        worker.isTransporter = !worker.isWorker;
                        currentWorkerCount++;

                        if (buildingInstance.building.type == BuildingType.MarketPlace)
                        {
                            worker.maxCapacityResource = 1000;
                        }

                        worker.state = WorkerState.Moving;
                    }
                    else
                    {
                        worker.isWorker = false;
                        worker.isTransporter = false;
                    }
                    buildingInstance.assignedWorkers.Add(worker);
                }
            }
        }
        
        // public void CheckAllWorkersJobs()
        // {
        //     foreach (var worker in workerManager.workers)
        //     {
        //         // if (worker.job != null)
        //         // {
        //         //     HandleWorkerJob(worker);
        //         // }
        //         var job = worker.assignedBuilding.GetComponent<IJobBehaviour>();
        //         if (job != null)
        //         {
        //             job.HandleJob(worker);
        //         }
        //     }
        // }
        
        public void CheckAllWorkersJobs()
        {
            if (workerManager == null || workerManager.workers == null)
            {
                Debug.LogError("WorkerManager ou sa liste de workers est null.");
                return;
            }
        
            foreach (var worker in workerManager.workers)
            {
                if (worker.assignedBuilding == null)
                {
                    Debug.LogWarning($"Le worker {worker.name} n'a pas de bâtiment assigné.");
                    continue;
                }
        
                var job = worker.assignedBuilding.GetComponent<IJobBehaviour>();
                if (job != null)
                {
                    job.HandleJob(worker);
                }
                else
                {
                    Debug.LogWarning($"Le bâtiment assigné au worker {worker.name} n'a pas de comportement de job.");
                }
            }
        }
        
        // public void HandleWorkerJob(WorkerInstance worker)
        // {
        //     switch (worker.job.building.type)
        //     {
        //         case BuildingType.MarketPlace:
        //             jobMarketPlace.AssignTaskToWorker(worker);
        //             break;
        //         case BuildingType.WoodCutter:
        //             jobWoodCutter.HandleWoodcutterJob(worker);
        //             break;
        //         // case BuildingType.StoneQuarry:
        //         //     jobStoneQuarry.HandleStoneQuarryJob(worker);
        //         //     break;
        //         case BuildingType.FarmBerry:
        //             HandleFarmerJob(worker);
        //             break;
        //     }
        // }
        
        private void AssignTemporaryTasksLoop()
        {
            foreach (var worker in workerManager.workers)
            {
                if (worker.job == null && worker.state == WorkerState.Idle && worker.assignedHouse != null)
                {
                    jobHouse.StartWorkerRoutine(worker);
                }
            }
        }
        
        private void HandleFarmerJob(WorkerInstance worker)
        {
            Debug.Log($"Worker {worker.name} effectue le job de Farmer.");
            // Logique spécifique au Farmer
        }
    }
}