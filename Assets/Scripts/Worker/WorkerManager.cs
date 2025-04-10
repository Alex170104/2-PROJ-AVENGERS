using System;
using System.Collections;
using System.Collections.Generic;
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
        // public static event Action<WorkerInstance> OnWorkerAdded;
        
        public GameObject workerPrefab;
        public List<WorkerInstance> workers = new List<WorkerInstance>();
        private BuildingManager buildingManager;
        private PopulationManager populationManager;
        
        [Header("Zone de déplacement random")]
        public float minX = -5f, maxX = 5f, minY = -5f, maxY = 5f;

        public List<WorkerInstance> GetWorkers()
        {
            return workers;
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

        // public void EntranceBuilding(WorkerInstance worker)
        // {
        //     worker.assignedBuilding.workersArrived = true;
        //     if (worker.assignedBuilding.building.Type == BuildingType.Inventory)
        //     {
        //         worker.assignedBuilding.productionWorkersArrived = true;
        //     }
        // }
        
        
        // public void CollectBerries()
        // {
        //     foreach (var buildingInstance in buildingManager.buildings)
        //     {
        //         if (buildingInstance.building.Type == BuildingType.House)
        //         {
        //             foreach (var naturalElementInstance in FindObjectsOfType<NaturalElementInstance>())
        //             {
        //                 if (naturalElementInstance.naturalElement.Type == NaturalElementType.BerryBush)
        //                 {
        //                     int berriesCollected = naturalElementInstance.naturalElement.berryYield;
        //                     naturalElementInstance.naturalElement.berryYield = 0;
        //                     buildingInstance.berryStorage += berriesCollected;
        //                     Debug.Log($"Collected {berriesCollected} berries and stored in house: {buildingInstance.name}");
        //                 }
        //             }
        //         }
        //     }
        // }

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
            worker.isOnPurpose = false;
        }
        
        private Vector3 GetRandomPosition()
        {
            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);
            return new Vector3(x, y, 0f);
        }
    }
}
