using System;
using System.Collections;
using System.Collections.Generic;
using Scripts;
using UnityEngine;

namespace Worker
{
    public class WorkerMove : MonoBehaviour
    {
        private WorkerManager workerManager;
        private bool isMoving;
        
        private void Start()
        {
            workerManager = FindObjectOfType<WorkerManager>();
        }
        
        public void Update()
        {
            foreach (var worker in workerManager.GetWorkers())
            {
                StartCoroutine(MoveWorker(worker));
            }
        }

        private IEnumerator MoveWorker(WorkerInstance worker)
        {
            worker.transform.position = Vector3.MoveTowards(
                worker.transform.position,
                worker.targetPosition,
                worker.moveSpeed * Time.deltaTime
            );
            while (Vector3.Distance(worker.transform.position, worker.targetPosition) > 0.1f)
            {
                yield return null;
            }
            
            if (worker.assignedBuilding == null)
            {
                workerManager.SetRandomTargetPosition(worker);
            }

            if (worker.isOnPurpose)
            {
                yield return new WaitForSeconds(worker.stayDuration);
                worker.isOnPurpose = false;
            }
            
            
            
            
        }
    }
}
