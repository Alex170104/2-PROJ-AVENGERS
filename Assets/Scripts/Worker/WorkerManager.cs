using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Scripts;
using Scripts.Natural_Element;
using Scripts.Population;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using Worker;
using Random = UnityEngine.Random;

namespace Worker
{
    public class WorkerManager : MonoBehaviour
    {
        public static WorkerManager Instance;
        
        public GameObject workerPrefab;
        public List<WorkerInstance> workers = new List<WorkerInstance>();
        private BuildingManager buildingManager;
        private PopulationManager populationManager;
        
        [Header("Zone de déplacement random")]
        public float minX = -5f, maxX = 5f, minY = -5f, maxY = 5f;

        private void Awake()
        {
            Instance = this;
        }
        
        public List<WorkerInstance> GetWorkers()
        {
            return workers;
        }

        public WorkerInstance GetAvailableWorker()
        {
            return workers.FirstOrDefault(worker => worker.assignedBuilding == null && worker.job == null );
        }

        public int GetTotalWorkers()
        {
            return workers.Count;
        }
        
        public void RemoveWorker(WorkerInstance workerInstance)
        {
            workers.Remove(workerInstance);
            Destroy(workerInstance.gameObject);
        }

        public void AddWorker(WorkerInstance worker)
        {
            workers.Add(worker);
            if (worker.job == null)
            {
                Debug.Log("Assigning random target position to worker.");
                SetRandomTargetPosition(worker);
            }
        }

        public void SetRandomTargetPosition(WorkerInstance worker)
        {
            worker.targetPosition = GetRandomPosition();
        }
        
        private Vector3 GetRandomPosition()
        {
            float x = Random.Range(minX, maxX); 
            float y = Random.Range(minY, maxY);
            return new Vector3(x, y, 0f);
        }

        public void StartWait(IEnumerator coroutine)
        {
            StartCoroutine(coroutine);
        }
    }
}
