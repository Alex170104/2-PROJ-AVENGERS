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
                StartCoroutine(MoveWorkerTowardsTarget(worker));
            }
        }

        private void SetRandomTargetPosition(WorkerInstance worker)
        {
            float randomX = UnityEngine.Random.Range(-5, 5);
            float randomY = UnityEngine.Random.Range(-5, 5);
            worker.targetPosition = new Vector3(randomX, randomY, 0);
        }
        
        public IEnumerator MoveWorkerTowardsTarget(WorkerInstance worker)
        {
            if (worker.assignedBuilding != null)
            {
                worker.targetPosition = new Vector3 (worker.assignedBuilding.position.x + 0.5f, worker.assignedBuilding.position.y + 0.5f, 0);
            }
            
            worker.transform.position = Vector3.MoveTowards(worker.transform.position, worker.targetPosition, worker.moveSpeed * Time.deltaTime);

            while (Vector3.Distance(worker.transform.position, worker.targetPosition) > 0.1f)
            {
                yield return null;
            }
            
            if (worker.assignedBuilding != null)
            {
                EntranceBuilding(worker);
            }
            else
            {
                SetRandomTargetPosition(worker);
            }
            
        }

        public void AddWorker(WorkerInstance workerInstance)
        {
            workers.Add(workerInstance);
            SetRandomTargetPosition(workerInstance);
        }
        
        public void EntranceBuilding(WorkerInstance worker)
        {
            worker.assignedBuilding.workersArrived = true;
            if (worker.assignedBuilding.building.Type == BuildingType.Inventory)
            {
                worker.assignedBuilding.productionWorkersArrived = true;
            }
        }
        
        public void ExitBuilding(WorkerInstance worker)
        {
            worker.assignedBuilding.workersArrived = false;
        }
        
        private IEnumerator WaitAndProceed(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
        }
    }
}