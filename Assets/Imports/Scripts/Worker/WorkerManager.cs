using System;
using System.Collections.Generic;
using UnityEngine;


namespace Imports.Scripts
{
    public class WorkerManager : MonoBehaviour
    {
        public Vector3Int targetPosition;
        public float speed = 2.0f;
        
        public GameObject workerPrefab;
        private List<WorkerInstance> workers = new List<WorkerInstance>();
        
        private void Update()
        {
            MoveTowardsTarget();
        }

        private void MoveTowardsTarget()
        {
            Vector3 targetWorldPosition = new Vector3(targetPosition.x, transform.position.y, -1);
            transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, speed * Time.deltaTime);
            
            if (transform.position == targetWorldPosition)
            {
                Debug.Log("Worker arrived at target position!");
            }
        }
        
        public void SetTargetPosition(Vector3Int newPosition)
        {
            targetPosition = newPosition;
        }
        
        public void AddWorker(WorkerInstance workerInstance)
        {
            workers.Add(workerInstance);
        }

        public void MoveWorkerToPosition(WorkerManager workerManager, Vector3Int targetPosition)
        {
            workerManager.SetTargetPosition(targetPosition);
        }
    }
}