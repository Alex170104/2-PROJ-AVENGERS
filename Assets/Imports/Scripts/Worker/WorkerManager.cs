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
        private WorkerManager workerManager;
        
        private void Update()
        {
            MoveTowardsTarget();
        }
        
        public void MoveTowardsTarget()
        {
            if (Time.time % 3 < Time.deltaTime)
            {
                targetPosition = new Vector3Int(UnityEngine.Random.Range(0, 10), UnityEngine.Random.Range(0, 10), 0);
            }
            Vector3 targetWorldPosition = new Vector3(targetPosition.x, targetPosition.y, -1);
            transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, speed * Time.deltaTime);
        }
        
        public void SetTargetPosition(Vector3Int newPosition)
        {
            targetPosition = newPosition;
        }
        
        public void AddWorker(WorkerInstance workerInstance)
        {
            workers.Add(workerInstance);
        }
        
        public void MoveWorkerToPosition(Vector3Int targetPosition)
        {
            workerManager.SetTargetPosition(targetPosition);
        }
        
    }
}