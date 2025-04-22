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
        public int speed=1;
        
        public void setSpeed(int newSpeed) {
            speed = newSpeed;
        }
        
        private void Start()
        {
            workerManager = FindObjectOfType<WorkerManager>();
        }
        
        public void Update()
        {
            foreach (var worker in workerManager.GetWorkers())
            {
                MoveWorker(worker);
            }
        }
        
        private void MoveWorker(WorkerInstance worker)
        {
            // Gestion du déplacement
            float moveDistance = Vector3.Distance(worker.transform.position, worker.targetPosition);
            if (HasArrived(worker.transform.position, worker.targetPosition))
            {
                worker.transform.position = worker.targetPosition;
                if (worker.state == WorkerState.Idle)
                {
                    Vector3 randomTarget = new Vector3(
                        UnityEngine.Random.Range(-4f - 10f, -4f + 10f),
                        UnityEngine.Random.Range(0f - 10f, 0f + 10f),
                        worker.transform.position.z
                    );
                    worker.targetPosition = randomTarget;
                    worker.state = WorkerState.Idle;
                }
                
                if (worker.state == WorkerState.Moving)
                {
                    worker.state = WorkerState.Pending;
                        
                    if (worker.OnArrivalAction != null)
                    {
                        Debug.Log($"✅ {worker.name} est arrivé, exécution de l’action !");
                        worker.OnArrivalAction.Invoke(worker);
                        worker.OnArrivalAction = null;
                    }
                }
            }
            else
            {
                Vector3 direction = (worker.targetPosition - worker.transform.position).normalized;
                worker.transform.position += direction * worker.speed * Time.deltaTime * 2 *speed;
                
                Debug.DrawLine(worker.transform.position, worker.targetPosition, Color.green);
            }
        }
        
        private bool HasArrived(Vector3 current, Vector3 target, float threshold = 0.1f)
        {
            return Vector3.Distance(current, target) <= threshold;
        }
    }
}
