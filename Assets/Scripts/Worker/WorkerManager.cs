using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.GameTime;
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

        public GameTimeManager gameTimeManager;
        private int workStartHour ;
        private int workEndHour ;
        private int lunchTime;
        private int lastHour = -1;

        public RessourceManager ressourceManager; // Ajouté

        private bool isLunchTime = false;

        private void Awake()
        {
            Instance = this;
            workStartHour = gameTimeManager.dayBegin;
            workEndHour = gameTimeManager.dayEnd;
            lunchTime = gameTimeManager.lunchTime;
        }

        private void Update()
        {
            if (gameTimeManager == null) return;

            // Début du lunchTime
            if (!isLunchTime && gameTimeManager.hours == lunchTime)
            {
                isLunchTime = true;
                SendWorkersToLunch();
            }
            // Fin du lunchTime (1h après)
            if (isLunchTime && gameTimeManager.hours == lunchTime + 1)
            {
                isLunchTime = false;
                foreach (var worker in workers)
                {
                    if (worker.isDead) continue;
                    if (worker.state == WorkerState.Busy)
                        worker.state = WorkerState.Idle;
                }
            }

            if (isLunchTime) return; // Bloque toute autre logique
            // Logique normale (travail, balade, maison)
            foreach (var worker in workers)
            {
                if (worker.isDead) continue;

                if (gameTimeManager.hours >= workStartHour && gameTimeManager.hours < workEndHour)
                {
                    Debug.Log("Travail en cours !");
                    if (worker.job != null && worker.state != WorkerState.Working)
                    {
                        worker.target = worker.job.transform.position;
                        worker.state = WorkerState.Working;
                    }
                    else if (worker.job == null && worker.state != WorkerState.Moving && isLunchTime == false)
                    {
                        Debug.Log("Fin du lunchTime !");
                        SetRandomTargetPosition(worker);
                        worker.state = WorkerState.Moving;
                    }
                }
                else
                {
                    if (worker.assignedHouse != null && worker.state != WorkerState.Returning)
                    {
                        Debug.Log("Retour à la maison !");
                        worker.target = worker.assignedHouse.transform.position;
                        worker.state = WorkerState.Returning;
                    }
                }
            }
        }

        private void SendWorkersToLunch()
        {
            Vector3 marketPlacePosition = Vector3.zero;
            if (ressourceManager != null && ressourceManager.marketPlace != null && ressourceManager.marketPlace.Length > 0 && ressourceManager.marketPlace[0] != null)
            {
                marketPlacePosition = ressourceManager.marketPlace[0].transform.position;
            }
            else
            {
                Debug.LogWarning("MarketPlace introuvable dans RessourceManager !");
            }

            foreach (var worker in workers)
            {
                if (worker.isDead) continue;
                worker.target = marketPlacePosition;
                worker.state = WorkerState.Busy;
            }
            DistributeLunchRations();
        }

        private void DistributeLunchRations()
        {
            if (ressourceManager == null) return;

            foreach (var worker in workers)
            {
                if (worker.isDead) continue;

                while (worker.hunger < 100)
                {
                    bool ate = false;
                    if (ressourceManager.GetResourceCount(ResourceType.BaconCake) > 0)
                    {
                        var marketPlaceGO = ressourceManager.marketPlace[0];
                        var buildingInstance = marketPlaceGO.GetComponent<BuildingInstance>();
                        buildingInstance.RemoveResource(ResourceType.BaconCake, 1);
                        worker.hunger = Mathf.Min(worker.hunger + 30, 100);
                        ate = true;
                    }
                    else if (ressourceManager.GetResourceCount(ResourceType.Bread) > 0)
                    {
                        var marketPlaceGO = ressourceManager.marketPlace[0];
                        var buildingInstance = marketPlaceGO.GetComponent<BuildingInstance>();
                        buildingInstance.RemoveResource(ResourceType.Bread, 1);
                        worker.hunger = Mathf.Min(worker.hunger + 10, 100);
                        ate = true;
                    }
                    else if (ressourceManager.GetResourceCount(ResourceType.Berry) > 0)
                    {
                        var marketPlaceGO = ressourceManager.marketPlace[0];
                        var buildingInstance = marketPlaceGO.GetComponent<BuildingInstance>();
                        buildingInstance.RemoveResource(ResourceType.Berry, 1);
                        worker.hunger = Mathf.Min(worker.hunger + 1, 100);
                        ate = true;
                    }
                    else
                    {
                        Debug.Log("Plus de nourriture pour nourrir les workers !");
                        break;
                    }

                    if (!ate) break; // Si aucune nourriture n'a été trouvée, on arrête la boucle
                }
            }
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
            Vector3 center = worker.assignedHouse != null
                ? worker.assignedHouse.transform.position
                : Vector3.zero;

            float radius = 5f;
            Vector2 randomCircle = Random.insideUnitCircle * radius;
            Vector3 randomPos = center + new Vector3(randomCircle.x, randomCircle.y, 0f);

            worker.target = randomPos;

            worker.OnArrivalAction = (w) =>
            {
                Vector2 newCircle = Random.insideUnitCircle * radius;
                w.target = center + new Vector3(newCircle.x, newCircle.y, 0f);
                w.isArrived = false;
            };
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