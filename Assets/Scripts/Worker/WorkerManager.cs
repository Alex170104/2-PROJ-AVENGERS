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
        }

        public void SetRandomTargetPosition(WorkerInstance worker)
        {
            worker.target = transform; // Crée un nouvel objet pour la cible
            worker.target.position = GetRandomPosition();

            worker.OnArrivalAction = (w) =>
            {
                Debug.Log($"Worker {w.workerName} a atteint la position {w.target.position}. Génération d'une nouvelle position.");
                w.target.position = GetRandomPosition(); // Génère une nouvelle position aléatoire
                w.isArrived = false; // Réinitialise l'état d'arrivée
            };
        }
        
        private Vector3 GetRandomPosition()
        {
            Terrain terrain = Terrain.activeTerrain; // Récupère le terrain actif
            if (terrain != null)
            {
                float terrainWidth = terrain.terrainData.size.x;
                float terrainLength = terrain.terrainData.size.y;

                float x = Random.Range(0, terrainWidth);
                float y = Random.Range(0, terrainLength);

                // Optionnel : ajuster la position pour qu'elle soit valide sur le NavMesh
                NavMeshHit hit;
                Vector3 randomPoint = new Vector3(x, y, 0);
                if (NavMesh.SamplePosition(randomPoint, out hit, 2.0f, NavMesh.AllAreas))
                {
                    return hit.position;
                }
                return randomPoint;
            }

            // Si aucun terrain n'est trouvé, retourne une position par défaut
            float defaultX = Random.Range(minX, maxX);
            float defaultY = Random.Range(minY, maxY);
            return new Vector3(defaultX, defaultY, 0);
        }

        public void StartWait(IEnumerator coroutine)
        {
            StartCoroutine(coroutine);
        }
    }
}
