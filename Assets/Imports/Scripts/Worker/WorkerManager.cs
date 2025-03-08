using System;
using System.Collections.Generic;
using UnityEngine;

namespace Imports.Scripts
{
    public class WorkerManager : MonoBehaviour
    {
        public GameObject workerPrefab;
        public List<WorkerInstance> workers = new List<WorkerInstance>();
        private WorkerManager workerManager;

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
        
        private void MoveWorkerTowardsTarget(WorkerInstance worker)
        {
            if (worker.assignedBuilding != null)
            {
                worker.targetPosition = new Vector3 (worker.assignedBuilding.position.x, worker.assignedBuilding.position.y + 0.5f, 0);
            }
            
            worker.transform.position = Vector3.MoveTowards(worker.transform.position, worker.targetPosition, worker.moveSpeed * Time.deltaTime);

            if (Vector3.Distance(worker.transform.position, worker.targetPosition) < 0.1f)
            {
                if (worker.assignedBuilding != null)
                {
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
            worker.gameObject.SetActive(false);
            if (worker.assignedBuilding != null)
            {
                worker.assignedBuilding.workersArrived = true;
            }
        }
    }
}