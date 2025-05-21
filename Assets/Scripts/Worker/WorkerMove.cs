// using System;
// using System.Collections;
// using System.Collections.Generic;
// using Scripts;
// using UnityEngine;
//
// namespace Worker
// {
//     public class WorkerMove : MonoBehaviour
//     {
//         private infoTiles infoTiles;
//         private WorkerManager workerManager;
//         private Pathfinder pathfinder;
//         private Dictionary<WorkerInstance, List<Vector3Int>> workerPaths = new Dictionary<WorkerInstance, List<Vector3Int>>();
//         public int speed=1;
//         
//         public void setSpeed(int newSpeed) {
//             speed = newSpeed;
//         }
//         
//         private void Start()
//         {
//             workerManager = FindObjectOfType<WorkerManager>();
//             infoTiles = FindObjectOfType<infoTiles>();
//             pathfinder = FindObjectOfType<Pathfinder>();
//         }
//         
//         public void Update()
//         {
//             foreach (var worker in workerManager.GetWorkers())
//             {
//                 MoveWorker(worker);
//             }
//         }
//         
//         private void MoveWorker(WorkerInstance worker)
//         {
//             // Gestion du déplacement
//             // float moveDistance = Vector3.Distance(worker.transform.position, worker.targetPosition);
//
//             if (!workerPaths.ContainsKey(worker) || workerPaths[worker] == null || workerPaths[worker].Count == 0)
//             {
//                 if (worker.state == WorkerState.Idle)
//                 {
//                     Vector3 randomTarget = GetRandomTarget();
//                     
//                     GeneratePath(worker);
//                     worker.targetPosition = randomTarget;
//                     worker.state = WorkerState.Idle;
//                 }
//                 
//                 if (worker.state == WorkerState.Moving)
//                 {
//                     worker.state = WorkerState.Pending;
//                         
//                     if (worker.OnArrivalAction != null)
//                     {
//                         Debug.Log($"✅ {worker.name} est arrivé, exécution de l’action !");
//                         worker.OnArrivalAction.Invoke(worker);
//                         worker.OnArrivalAction = null;
//                     }
//                 }
//             }
//             else
//             {
//                 FollowPath(worker);
//             }
//         }
//         
//         private void GeneratePath(WorkerInstance worker)
//         {
//             Vector3Int start = Vector3Int.FloorToInt(worker.transform.position);
//             Vector3Int target = Vector3Int.FloorToInt(worker.targetPosition);
//
//             var path = pathfinder.FindPath(start, target, infoTiles);
//
//             if (path != null)
//             {
//                 workerPaths[worker] = path;
//             }
//             else
//             {
//                 Debug.LogWarning($"⚠️ Aucun chemin trouvé pour {worker.name}");
//                 workerPaths[worker] = new List<Vector3Int>();
//             }
//         }
//         
//         private void FollowPath(WorkerInstance worker)
//         {
//             if (workerPaths[worker] == null || workerPaths[worker].Count == 0)
//                 return;
//
//             Vector3 targetPos = workerPaths[worker][0] + new Vector3(0.5f, 0.5f, 0f); 
//
//             if (HasArrived(worker.transform.position, targetPos))
//             {
//                 worker.transform.position = targetPos;
//                 workerPaths[worker].RemoveAt(0);
//             }
//             else
//             {
//                 Vector3 direction = (targetPos - worker.transform.position).normalized;
//                 worker.transform.position += direction * worker.speed * Time.deltaTime * 2 * speed;
//
//                 Debug.DrawLine(worker.transform.position, targetPos, Color.green);
//             }
//         }
//         
//         private Vector3 GetRandomTarget()
//         {
//             Vector3 randomTarget = new Vector3(
//                 UnityEngine.Random.Range(-9f - 30f, -9f + 30f),
//                 UnityEngine.Random.Range(17f - 30f, 17f + 30f),
//                 0
//             );
//
//             while (!infoTiles.AvailableZone(Vector3Int.RoundToInt(randomTarget)))
//             {
//                 randomTarget = new Vector3(
//                     UnityEngine.Random.Range(-9f - 30f, -9f + 30f),
//                     UnityEngine.Random.Range(17f - 30f, 17f + 30f),
//                     0
//                 );
//             }
//
//             return randomTarget;
//         }
//         
//         
//         private bool HasArrived(Vector3 current, Vector3 target, float threshold = 0.1f)
//         {
//             return Vector3.Distance(current, target) <= threshold;
//         }
//     }
// }
//
//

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
        private infoTiles infoTiles;
        public int speed=100;
        
        public void setSpeed(int newSpeed) {
            speed = newSpeed;
        }
        
        private void Start()
        {
            workerManager = FindObjectOfType<WorkerManager>();
            infoTiles = FindObjectOfType<infoTiles>();
        }
        
        // public void Update()
        // {
        //     foreach (var worker in workerManager.GetWorkers())
        //     {
        //         MoveWorker(worker);
        //     }
        // }
        
        private void MoveWorker(WorkerInstance worker)
        {
            // Gestion du déplacement
            float moveDistance = Vector3.Distance(worker.transform.position, worker.targetPosition);
            if (HasArrived(worker.transform.position, worker.targetPosition))
            {
                worker.transform.position = worker.targetPosition;
                // if (worker.state == WorkerState.Idle)
                // {
                //     // Vector3 randomTarget = GetRandomTarget();
                //     // worker.targetPosition = randomTarget;
                //     // worker.state = WorkerState.Idle;
                // }
                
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
                worker.transform.position += direction * worker.speed * Time.deltaTime * 2 * speed;
                
                Debug.DrawLine(worker.transform.position, worker.targetPosition, Color.green);
            }
        }
        
        private Vector3 GetRandomTarget()
         {
             Vector3 randomTarget = new Vector3(
                 UnityEngine.Random.Range(-9f - 30f, -9f + 30f),
                 UnityEngine.Random.Range(17f - 30f, 17f + 30f),
                 0
             );

             while (!infoTiles.AvailableZone(Vector3Int.RoundToInt(randomTarget)))
             {
                 randomTarget = new Vector3(
                     UnityEngine.Random.Range(-9f - 30f, -9f + 30f),
                     UnityEngine.Random.Range(17f - 30f, 17f + 30f),
                     0
                 );
             }

             return randomTarget;
         }
        
        private bool HasArrived(Vector3 current, Vector3 target, float threshold = 0.1f)
        {
            return Vector3.Distance(current, target) <= threshold;
        }
    }
}
