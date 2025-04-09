using System;
using System.Collections;
using System.Collections.Generic;
using Scripts;
using UnityEngine;

namespace Worker
{
    public class WorkerMove : MonoBehaviour
    {
        // public static event Action<WorkerInstance> OnWorkerEnteredBuilding;

        private List<WorkerInstance> workers;
        private WorkerManager workerManager;
        
        private void Start()
        {
            workerManager = FindObjectOfType<WorkerManager>();
        }

        // private void Awake()
        // {
        //     workerManager = FindObjectOfType<WorkerManager>();
        // }
        
        // private void OnEnable()
        // {
        //     WorkerManager.OnWorkerAdded += StartWorkerMovement;
        // }
        //
        // private void OnDisable()
        // {
        //     WorkerManager.OnWorkerAdded -= StartWorkerMovement;
        // }

        // private void StartWorkerMovement(WorkerInstance worker)
        // {
        //     Debug.Log("Routine lancée pour " + worker.name);
        //     StartCoroutine(HandleWorkerRoutine(worker));
        // }

        // public IEnumerator HandleWorkerRoutine(WorkerInstance worker)
        // {
        //     while (true)
        //     {
        //         yield return StartCoroutine(MoveWorkerTowardsTarget(worker));
        //         yield return new WaitForSeconds(worker.stayDuration);
        //
        //         if (worker.assignedBuilding == null)
        //         {
        //             workerManager.SetRandomTargetPosition(worker);
        //         }
        //     }
        // }

        // public IEnumerator MoveWorkerTowardsTarget(WorkerInstance worker)
        // {
        //     if (worker.assignedBuilding != null)
        //     {
        //         worker.targetPosition = new Vector3(
        //             worker.assignedBuilding.position.x + 0.5f,
        //             worker.assignedBuilding.position.y + 0.5f,
        //             0
        //         );
        //         Debug.Log("Target pos: " + worker.targetPosition);
        //     }
        //
        //     while (Vector3.Distance(worker.transform.position, worker.targetPosition) > 0.1f)
        //     {
        //         worker.transform.position = Vector3.MoveTowards(
        //             worker.transform.position,
        //             worker.targetPosition,
        //             worker.moveSpeed * Time.deltaTime
        //         );
        //         yield return null;
        //     }
        //
        //     if (worker.assignedBuilding != null)
        //     {
        //         OnWorkerEnteredBuilding?.Invoke(worker);
        //     }
        // }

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

            if (worker.isOnPurpose)
            {
                yield return new WaitForSeconds(worker.stayDuration);
                worker.isOnPurpose = false;
            }
            else
            {
                workerManager.SetRandomTargetPosition(worker);
            }
        }
        
        private bool IsMoving(WorkerInstance worker)
        {
            return Vector3.Distance(worker.transform.position, worker.targetPosition) > 0.1f;
        }
    }
}
