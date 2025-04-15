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
            isMoving = true;
            worker.transform.position = Vector3.MoveTowards(
                worker.transform.position,
                worker.targetPosition,
                worker.moveSpeed * Time.deltaTime
            );
            while (Vector3.Distance(worker.transform.position, worker.targetPosition) > 0.1f)
            {
                yield return null;
            }
            isMoving = false;
            
            if (worker.assignedBuilding != null)
            {
                yield break;
            }

            if (worker.isOnPurpose)
            {
                yield return new WaitForSeconds(worker.stayDuration);
                worker.isOnPurpose = false;
            }
            workerManager.SetRandomTargetPosition(worker);
            
        }
    }
}
