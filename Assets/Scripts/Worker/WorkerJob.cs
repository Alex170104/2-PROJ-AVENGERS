using System;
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

        private void Start()
        {
            if (workerManager == null)
            {
                workerManager = FindObjectOfType<WorkerManager>();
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
                    return buildingInstance.workerInventoryRequired;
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
            int requiredWorkers = requiredWorker(buildingInstance);
            int assignedWorkers = 0;
            bool assignAsCutter = true; // Variable pour alterner entre Cutter et Transporter

            foreach (var worker in workerManager.workers)
            {
                if (worker.job == null)
                {
                    // Assign the worker to the building
                    worker.job = buildingInstance;
                    worker.assignedBuilding = buildingInstance;
                    worker.targetPosition = buildingInstance.position;
                    worker.isOnPurpose = true;
                    worker.stayDuration = 2f;
                    
                    if (buildingInstance.building.Type == BuildingType.WoodCutter)
                    {
                        worker.isCutter = assignAsCutter;
                        worker.isTransporter = !assignAsCutter;
                        assignAsCutter = !assignAsCutter; // Alterne pour le prochain worker
                    }
                    else
                    {
                        worker.isCutter = false;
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
                else
                {
                    Debug.Log($"Worker {worker.name} n'a pas de job assigné.");
                }
            }
        }
        
        public void HandleWorkerJob(WorkerInstance worker)
        {
            if (worker.job == null)
            {
                Debug.Log($"Worker {worker.name} n'a pas de job assigné.");
                return;
            }

            switch (worker.job.building.Type)
            {
                case BuildingType.WoodCutter:
                    HandleWoodcutterJob(worker);
                    break;
                case BuildingType.StoneQuarry:
                    HandleMinerJob(worker);
                    break;
                case BuildingType.FarmBerry:
                    HandleFarmerJob(worker);
                    break;
                default:
                    Debug.Log($"Job non reconnu pour le worker {worker.name} : {worker.job.building.Type}");
                    break;
            }
        }

        private void HandleWoodcutterJob(WorkerInstance worker)
        {
            switch (worker.state)
            {
                case WorkerState.Idle:
                    if (worker.isCutter)
                    {
                        Debug.Log($"Worker {worker.name} commence à couper du bois.");
                        worker.state = WorkerState.Cutting;
                        jobWoodCutter.CutTrees(worker);
                    }
                    break;

                case WorkerState.Cutting:
                    if (worker.isOnPurpose == false) // Arrivé à l'arbre
                    {
                        Debug.Log($"Worker {worker.name} retourne au bâtiment pour décharger le bois.");
                        worker.state = WorkerState.Returning;
                        worker.targetPosition = worker.assignedBuilding.position;
                        worker.isOnPurpose = true;
                    }
                    break;

                case WorkerState.Returning:
                    if (worker.isOnPurpose == false) // Arrivé au bâtiment
                    {
                        Debug.Log($"Worker {worker.name} décharge le bois au bâtiment.");
                        worker.assignedBuilding.inventoryStorageWOOD += worker.capacityResource;
                        worker.capacityResource = 0;

                        Debug.Log($"Worker {worker.name} repart couper du bois.");
                        worker.state = WorkerState.Cutting;
                        jobWoodCutter.CutTrees(worker);
                    }
                    break;
            }
        }
        
        
        
        
        
        private void HandleMinerJob(WorkerInstance worker)
        {
            Debug.Log($"Worker {worker.name} effectue le job de Miner.");
            // Logique spécifique au Miner
        }

        private void HandleFarmerJob(WorkerInstance worker)
        {
            Debug.Log($"Worker {worker.name} effectue le job de Farmer.");
            // Logique spécifique au Farmer
        }
    }
}