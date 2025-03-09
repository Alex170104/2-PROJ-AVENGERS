using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Imports.Scripts.PRODUCTION_Buildings;
using Mono.Cecil;
using UnityEngine;

namespace Imports.Scripts
{
    public class WorkerManager : MonoBehaviour
    {
        public GameObject workerPrefab;
        public List<WorkerInstance> workers = new List<WorkerInstance>();
        private WorkerManager workerManager;
        private BuildingManager buildingManager;
        
        private void Update()
        {
            foreach (var worker in workers)
            {
                MoveWorkerTowardsTarget(worker);
            }
        }

        private void SetRandomTargetPosition(WorkerInstance worker)
        {
            float randomX = UnityEngine.Random.Range(-5, 5);
            float randomY = UnityEngine.Random.Range(-5, 5);
            worker.targetPosition = new Vector3(randomX, randomY, 0);
        }
        
        public void MoveWorkerTowardsTarget(WorkerInstance worker)
        {
            if (worker.assignedBuilding != null)
            {
                worker.targetPosition = new Vector3 (worker.assignedBuilding.position.x + 0.5f, worker.assignedBuilding.position.y + 0.5f, 0);
            }
            
            worker.transform.position = Vector3.MoveTowards(worker.transform.position, worker.targetPosition, worker.moveSpeed * Time.deltaTime);

            if (Vector3.Distance(worker.transform.position, worker.targetPosition) < 0.1f)
            {
                if (worker.assignedBuilding != null)
                {
                    // Debug.Log("Worker arrived at building");
                    EntranceBuilding(worker);
                }
                else
                {
                    SetRandomTargetPosition(worker);
                }
            }
        }

        public void AddWorker(WorkerInstance workerInstance)
        {
            workers.Add(workerInstance);
            SetRandomTargetPosition(workerInstance);
        }
        
        public void EntranceBuilding(WorkerInstance worker)
        {
            // worker.GetComponent<SpriteRenderer>().enabled = false;
            worker.assignedBuilding.workersArrived = true;
        }
        
        public void ExitBuilding(WorkerInstance worker)
        {
            // worker.GetComponent<SpriteRenderer>().enabled = true;
            worker.assignedBuilding.workersArrived = false;
        }
        
        private void ForceVisibility(WorkerInstance worker)
        {
            
        }
        
        public void TransferResources(WorkerInstance worker)
        {
            if (worker.job.building.Type == BuildingType.WoodCutter && worker.assignedBuilding.building.Type == BuildingType.Inventory)
            {
                int availableSpace = worker.assignedBuilding.maxInventoryStorage - worker.assignedBuilding.inventoryStorageWOOD;
                int woodToTransfer = Mathf.Min(worker.capacityResource, availableSpace);
                
                worker.capacityResource -= woodToTransfer;
                worker.assignedBuilding.inventoryStorageWOOD += woodToTransfer;
                StartCoroutine(WaitAndProceed(woodToTransfer * 0.5f));
            }
            
            else if (worker.job.building.Type == BuildingType.StoneQuarry && worker.assignedBuilding.building.Type == BuildingType.Inventory)
            {
                int availableSpace = worker.assignedBuilding.maxInventoryStorage - worker.assignedBuilding.inventoryStorageSTONE;
                int stoneToTransfer = Mathf.Min(worker.capacityResource, availableSpace);

                worker.capacityResource -= stoneToTransfer;
                worker.assignedBuilding.inventoryStorageSTONE += stoneToTransfer;
                StartCoroutine(WaitAndProceed(stoneToTransfer * 0.5f));
            }
            
            else if (worker.job.building.Type == BuildingType.FarmBerry && worker.assignedBuilding.building.Type == BuildingType.Inventory)
            {
                int availableSpace = worker.assignedBuilding.maxInventoryStorage - worker.assignedBuilding.inventoryStorageBERRY;
                int berryToTransfer = Mathf.Min(worker.capacityResource, availableSpace);

                worker.capacityResource -= berryToTransfer;
                worker.assignedBuilding.inventoryStorageBERRY += berryToTransfer;
                StartCoroutine(WaitAndProceed(berryToTransfer * 0.5f));
            }
        }
        
        private IEnumerator WaitAndProceed(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
        }
    }
}