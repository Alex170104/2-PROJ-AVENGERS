using System;
using System.Collections;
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
        
        private JobWoodCutter jobWoodCutter;
        private JobStoneQuarry jobStoneQuarry;

        private void Start()
        {
            if (workerManager == null)
            {
                workerManager = FindObjectOfType<WorkerManager>();
            }

            if (jobWoodCutter == null)
            {
                jobWoodCutter = FindObjectOfType<JobWoodCutter>();
            }
            
            if (jobStoneQuarry == null)
            {
                jobStoneQuarry = FindObjectOfType<JobStoneQuarry>();
            }
        }
        
        private void Update()
        {
            CheckAllWorkersJobs();
        }


        public int requiredWorker(BuildingInstance buildingInstance)
        {
            switch (buildingInstance.building.Type)
            {
                case BuildingType.WoodCutter:
                    return buildingInstance.workerWoodCutterRequired;
                case BuildingType.StoneQuarry:
                    return buildingInstance.workerStoneQuarryRequired;
                case BuildingType.Inventory:
                    return 0;
                case BuildingType.FarmBerry:
                    return buildingInstance.workerFarmBerryRequired;
                case BuildingType.House:
                    return 0;
                default:
                    return 0;
            }
        }
        
        public void AssignWorkersToBuilding(BuildingInstance buildingInstance)
        {
            
            if (buildingInstance.building.Type == BuildingType.House || buildingInstance.building.Type == BuildingType.Inventory)
            {
                return;
            }
            int requiredWorkers = requiredWorker(buildingInstance);
            int assignedWorkers = 0;
            bool assignAsWorker = true; // Variable pour alterner entre Cutter et Transporter

            foreach (var worker in workerManager.workers)
            {
                if (worker.job == null)
                {
                    // Assign the worker to the building
                    worker.job = buildingInstance;
                    worker.assignedBuilding = buildingInstance;
                    worker.targetPosition = buildingInstance.position;
                    
                    if (buildingInstance.building.Type == BuildingType.WoodCutter || 
                        buildingInstance.building.Type == BuildingType.StoneQuarry)
                    {
                        worker.isWorker = assignAsWorker;
                        worker.isTransporter = !assignAsWorker;
                        assignAsWorker = !assignAsWorker; // Alterne pour le prochain worker

                        worker.state = WorkerState.Moving;
                    }
                    else
                    {
                        worker.isWorker = false;
                        worker.isTransporter = false;
                    }

                    buildingInstance.assignedWorkers.Add(worker);
                    assignedWorkers++;

                    if (assignedWorkers >= requiredWorkers)
                    {
                        break;
                    }
                }
            }
            if (assignedWorkers < requiredWorkers)
            {
                Debug.LogWarning($"❌ Pas assez de travailleurs disponibles. Assignés : {assignedWorkers} / {requiredWorkers}.");
            }
        }

        
        public void CheckAllWorkersJobs()
        {
            foreach (var worker in workerManager.workers)
            {
                if (worker.job != null)
                {
                    HandleWorkerJob(worker);
                }
            }
        }
        
        public void HandleWorkerJob(WorkerInstance worker)
        {
            switch (worker.job.building.Type)
            {
                case BuildingType.WoodCutter:
                    jobWoodCutter.HandleWoodcutterJob(worker);
                    break;
                case BuildingType.StoneQuarry:
                    jobStoneQuarry.HandleStoneQuarryJob(worker);
                    break;
                case BuildingType.FarmBerry:
                    HandleFarmerJob(worker);
                    break;
            }
        }
        private void HandleFarmerJob(WorkerInstance worker)
        {
            Debug.Log($"Worker {worker.name} effectue le job de Farmer.");
            // Logique spécifique au Farmer
        }
    }
}