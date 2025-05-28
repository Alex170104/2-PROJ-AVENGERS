using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Scripts;
using Scripts.Natural_Element;
using Scripts.Population;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.AI;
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
        
        [SerializeField] public float minX = -10f;
        [SerializeField] public float maxX = 10f;
        [SerializeField] public float minY = -5f;
        [SerializeField] public float maxY = 5f;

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
        }

        public void SetRandomTargetPosition(WorkerInstance worker)
        {
            Vector3 randomPos = GetRandomPosition(); // génère une nouvelle pos aléatoire
            worker.target = randomPos;

            worker.OnArrivalAction = (w) =>
            {
                w.target = GetRandomPosition(); // Génère une nouvelle position aléatoire
                w.isArrived = false; // Réinitialise l'état d'arrivée
            };
        }
        

        private Vector3 GetRandomPosition()
        {
            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);
            return new Vector3(x, y, 0f); // Z = 0 pour la 2D
        }

        public void StartWait(IEnumerator coroutine)
        {
            StartCoroutine(coroutine);
        }
    }
}
