using System;
using System.Collections.Generic;
using UnityEngine;


namespace Imports.Scripts
{
    public class WorkerManager : MonoBehaviour
    {
        public GameObject workerPrefab;
        private List<WorkerInstance> workers = new List<WorkerInstance>();
        private WorkerManager workerManager;

        private void Update()
        {
            foreach (var worker in workers)
            {
                Debug.Log(worker.name);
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
            worker.transform.position = Vector3.MoveTowards(worker.transform.position, worker.targetPosition, worker.moveSpeed * Time.deltaTime);

            if (Vector3.Distance(worker.transform.position, worker.targetPosition) < 0.1f)
            {
                SetRandomTargetPosition(worker);
            }
        }

        public void AddWorker(WorkerInstance workerInstance)
        {
            workers.Add(workerInstance);
            SetRandomTargetPosition(workerInstance);
        }
    }
}