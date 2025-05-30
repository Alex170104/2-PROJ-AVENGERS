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
        private BuildingInstance buildingInstance;
        private Building building;
        
        private JobMarketPlace jobTransfertMarketPlace;
        private JobCollectorWoodCutter jobCollectorWoodCutter;
        // private JobStoneQuarry jobStoneQuarry;
        
        
        // private HashSet<WorkerInstance> startedRoutines = new HashSet<WorkerInstance>();

        private void Start()
        {
            if (workerManager == null)
            {
                workerManager = FindObjectOfType<WorkerManager>();
            }
            
            if (jobTransfertMarketPlace == null)
            {
                jobTransfertMarketPlace = FindObjectOfType<JobMarketPlace>();
            }

            if (jobCollectorWoodCutter == null)
            {
                jobCollectorWoodCutter = FindObjectOfType<JobCollectorWoodCutter>();
            }

            if (buildingInstance == null)
            {
                buildingInstance = FindObjectOfType<BuildingInstance>();
            }
            
            // if (jobStoneQuarry == null)
            // {
            //     jobStoneQuarry = FindObjectOfType<JobStoneQuarry>();
            // }
            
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
                case BuildingType.Forgery:
                    return buildingInstance.workerForgeRequired;
                case BuildingType.WindMill:
                    return buildingInstance.workerWindMillRequired;
                case BuildingType.CowPen:
                    return buildingInstance.workerCowPenRequired;
                case BuildingType.PigPen:
                    return buildingInstance.workerPigPenRequired;
                case BuildingType.MineralQuerry:
                    return buildingInstance.workerMineralQuarryRequired;
                case BuildingType.Well:
                    return buildingInstance.workerWellRequired;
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
                if (worker.job != null && !worker.isDead)
                {
                    continue;
                }
                
                int currentWorkerCount = buildingInstance.assignedWorkers.Count;
                if (currentWorkerCount >= requiredWorker(buildingInstance))
                {
                    break;
                }
                if (worker.job == null && !worker.isDead)
                {
                    worker.job = buildingInstance;
                    worker.assignedBuilding = buildingInstance;
                    worker.target = buildingInstance.positions[0];  
                    
                    buildingInstance.assignedWorkers.Add(worker);
                }
            }
        }
        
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
        
        // private void AssignTemporaryTasksLoop()
        // {
        //     foreach (var worker in workerManager.workers)
        //     {
        //         if (worker.job == null && worker.state == WorkerState.Idle && worker.assignedHouse != null)
        //         {
        //             jobHouse.StartWorkerRoutine(worker);
        //         }
        //     }
        // }
    }
}