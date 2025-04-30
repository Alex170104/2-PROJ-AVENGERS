using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using Worker;
using ResourcesManagement;

public class JobMarketPlace : MonoBehaviour
{
    private BuildingManager buildingManager;
    private bool isWorkerBusy = false;
    private Queue<WorkerInstance> workerQueue = new Queue<WorkerInstance>();

    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
    }
    
    public void AssignTaskToWorker(WorkerInstance worker)
    {
        // if (worker.isWorker)
        // {
        //     BringResourcesToBuild();
        // }
        
        
        var inventory = buildingManager.buildings
            .Where(b => b.building.type == BuildingType.Inventory)
            .OrderBy(b => Vector3.Distance(transform.position, b.positions[0]))
            .FirstOrDefault();
        
        if (worker.isTransporter)
        {
            if (inventory != null)
            {
                CollectResourcesFromInventory(worker, inventory);
            }
        }

        switch (worker.state)
        {
            case WorkerState.Working:
                BringResourcesToBuild();
                break;

            case WorkerState.Transporting:
                if (inventory != null)
                {
                    CollectResourcesFromInventory(worker, inventory);
                }
                else
                {
                    worker.state = WorkerState.Working;
                }

                break;
            
            case WorkerState.Returning:
                BackToMarketPlace(worker);
                break;
        }
    }
    
    public void CollectResourcesFromInventory(WorkerInstance worker, BuildingInstance inventory)
    {
        if (inventory.inventoryStorage != null && inventory.inventoryStorage.Any(resource => resource.Value > 0) && !worker.resourceStorage.Any(ressource => ressource.Value > 0))
        {
            isWorkerBusy = true;
            worker.targetPosition = inventory.positions[0];
            worker.state = WorkerState.Moving;
            
            worker.OnArrivalAction = (w) =>
            {
                Debug.Log($"📦 {w.name} dépose le bois dans l'inventory {inventory.name}");
                WorkerManager.Instance.StartWait(WaitBeforeRecupResources(w, inventory));
            };
        }
    }
    
    public void BringResourcesToBuild()
    {
        
    }

    public void BackToMarketPlace(WorkerInstance w)
    {
        w.targetPosition = w.assignedBuilding.positions[0];
        w.state = WorkerState.Moving;
        
        w.OnArrivalAction = (worker) =>
        {
            Debug.Log($"📦 {worker.name} dépose le bois dans le marketPlace {worker.assignedBuilding.name}");
            WorkerManager.Instance.StartWait(WaitAfterDepositInMarketPlace(worker, worker.assignedBuilding));
        };
    }

    public IEnumerator WaitBeforeRecupResources(WorkerInstance w, BuildingInstance inventory)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        
        var resourceKeys = inventory.inventoryStorage.Keys.ToList();
        
        foreach (var resourceKey in resourceKeys)
        {
            int resourcesToTake = Mathf.Min(w.maxCapacityResource, inventory.inventoryStorage[resourceKey]);
            w.resourceStorage[resourceKey] += resourcesToTake;
            inventory.inventoryStorage[resourceKey] -= resourcesToTake;
        }
        Debug.Log("Recuperation des ressources");
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        
        w.state = WorkerState.Returning;
        isWorkerBusy = false;
        
        if (workerQueue.Count > 0)
        {
            var nextWorker = workerQueue.Dequeue();
            Debug.Log($"Worker {nextWorker.name} démarre sa tâche.");
            CollectResourcesFromInventory(nextWorker, inventory);
        }
    }
    
    public IEnumerator WaitAfterDepositInMarketPlace(WorkerInstance w, BuildingInstance inventory)
    {
        isWorkerBusy = false;
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        
        foreach (var resourceKey in w.resourceStorage.Keys.ToList())
        {
            inventory.inventoryStorage[resourceKey] += w.resourceStorage[resourceKey];
            w.resourceStorage[resourceKey] = 0;
        }
        Debug.Log("Depot des ressources");
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        
        w.state = WorkerState.Transporting;
    }
}