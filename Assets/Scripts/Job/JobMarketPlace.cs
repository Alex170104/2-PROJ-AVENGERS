using System;
using System.Collections;
using System.Linq;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using Worker;
using ResourcesManagement;

public class JobMarketPlace : MonoBehaviour
{
    private BuildingManager buildingManager;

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
        // else if (worker.isTransporter)
        // {
        //     CollectResourcesFromInventory();
        // }
        
        var inventory = buildingManager.buildings
            .Where(b => b.building.type == BuildingType.Inventory)
            .OrderBy(b => Vector3.Distance(transform.position, b.positions[0]))
            .FirstOrDefault();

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
        worker.targetPosition = inventory.positions[0];
        worker.state = WorkerState.Moving;
        
        worker.OnArrivalAction = (w) =>
        {
            Debug.Log($"📦 {w.name} dépose le bois dans l'inventory {inventory.name}");
            WorkerManager.Instance.StartWait(WaitBeforeRecupResources(w, inventory));
        };
    }
    
    public void BringResourcesToBuild()
    {
        
    }

    public void BackToMarketPlace(WorkerInstance worker)
    {
        worker.targetPosition = worker.assignedBuilding.positions[0];
    }

    public IEnumerator WaitBeforeRecupResources(WorkerInstance w, BuildingInstance inventory)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;
        
        foreach (var resource in inventory.inventoryStorage)
        {
            int resourcesToTake = Mathf.Min(w.maxCapacityResource, resource.Value);
            w.resourceStorage[resource.Key] += resourcesToTake;
            inventory.inventoryStorage[resource.Key] -= resourcesToTake;
        }
    }
}