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

    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
    }
    
    public void AssignTaskToWorker(WorkerInstance worker)
    {
        var inventory = buildingManager.buildings
            .Where(b => b.building.type == BuildingType.Inventory)
            .OrderBy(b => Vector3.Distance(transform.position, b.positions[0]))
            .FirstOrDefault();

        var buildingsUnderConstruction = buildingManager.buildings
            .Where(b => b.isUnderConstruction)
            .OrderBy(b => Vector3.Distance(worker.transform.position, b.positions[0]))
            .ToList();
        
        
        
        if (worker.isWorker)
        {
            worker.state = WorkerState.Working;
        }
        
        if (worker.isTransporter)
        {
            worker.state = WorkerState.Transporting;
        }

        switch (worker.state)
        {
            case WorkerState.Working:
                var buildingToBuild = buildingsUnderConstruction.FirstOrDefault(b => !b.assignedWorkers.Contains(worker));
                BringResourcesToBuild(worker, buildingToBuild);
                break;

            case WorkerState.Transporting:
                if (inventory != null)
                {
                    CollectResourcesFromInventory(worker, inventory);
                }
                break;
            
            case WorkerState.Returning:
                BackToMarketPlace(worker);
                break;
        }
    }
    
    public void CollectResourcesFromInventory(WorkerInstance worker, BuildingInstance inventory)
    {
        if (inventory.InventoryStorage != null && inventory.InventoryStorage.Any(resource => resource.Value > 0) && !worker.resourceStorage.Any(ressource => ressource.Value > 0) && !isWorkerBusy)
        {
            Debug.Log($"📦 {worker.name} se dirige vers l'inventory {inventory.name}");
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
    
    public void BringResourcesToBuild(WorkerInstance worker, BuildingInstance building)
    {
        foreach (var resource in building.ResourcesRequiredForConstruction)
        {
            if (worker.resourceStorage.ContainsKey(resource.Key))
            {
                int amountNeeded = resource.Value;
                int amountToTake = Mathf.Min(worker.maxCapacityResource - worker.resourceStorage.Values.Sum(), amountNeeded);
        
                if (amountToTake > 0)
                {
                    worker.resourceStorage[resource.Key] += amountToTake;
                    worker.assignedBuilding.InventoryStorage[resource.Key] -= amountToTake;
                }
        
                if (worker.resourceStorage.Values.Sum() >= worker.maxCapacityResource)
                {
                    break; // Le worker ne peut plus transporter plus de ressources
                }
            }
        }
        Debug.Log($"📦 {worker.name} se dirige vers le bâtiment à construire {building.name}");
        worker.isBusy = true;
        isWorkerBusy = true;
        worker.targetPosition = building.positions[0];
        worker.state = WorkerState.Moving;
        
        worker.OnArrivalAction = (w) =>
        {
            Debug.Log($"📦 {w.name} dépose les ressources dans le bâtiment à construire {building.name}");
            WorkerManager.Instance.StartWait(GoToBuilding(w, building));
        };
    }

    public void BackToMarketPlace(WorkerInstance w)
    {
        w.targetPosition = w.assignedBuilding.positions[0];
        w.state = WorkerState.Moving;
        
        w.OnArrivalAction = (worker) =>
        {
            if (worker.isTransporter)
            {
                WorkerManager.Instance.StartWait(WaitAfterDepositInMarketPlace(worker, worker.assignedBuilding));
            }
            
        };
    }

    public IEnumerator WaitBeforeRecupResources(WorkerInstance w, BuildingInstance inventory)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        
        var resourceKeys = inventory.InventoryStorage.Keys.ToList();
        
        foreach (var resourceKey in resourceKeys)
        {
            int resourcesToTake = Mathf.Min(w.maxCapacityResource, inventory.InventoryStorage[resourceKey]);
            w.resourceStorage[resourceKey] += resourcesToTake;
            inventory.InventoryStorage[resourceKey] -= resourcesToTake;
        }
        Debug.Log("Recuperation des ressources");
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        
        w.state = WorkerState.Returning;
        isWorkerBusy = false;
    }
    
    public IEnumerator WaitAfterDepositInMarketPlace(WorkerInstance w, BuildingInstance inventory)
    {
        isWorkerBusy = false;
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        Debug.Log("Depot des ressources");
        yield return new WaitForSeconds(w.stayDuration);
        foreach (var resourceKey in w.resourceStorage.Keys.ToList())
        {
            inventory.InventoryStorage[resourceKey] += w.resourceStorage[resourceKey];
            w.resourceStorage[resourceKey] = 0;
        }
        w.gameObject.SetActive(true);
        w.state = WorkerState.Transporting;
    }
    
    public IEnumerator GoToBuilding(WorkerInstance w, BuildingInstance building)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        
        foreach (var resourceKey in w.resourceStorage.Keys.ToList())
        {
            building.ResourcesRequiredForConstruction[resourceKey] -= w.resourceStorage[resourceKey];
            w.resourceStorage[resourceKey] = 0;
            building.ResourcesRequiredForConstruction[resourceKey] = 0; // S'assurer qu'il n'y a pas de valeurs négatives
            if (building.ResourcesRequiredForConstruction.Values.All(value => value == 0))
            {
                Debug.Log($"✅ Toutes les ressources ont été livrées pour le bâtiment {building.name}.");
                building.isUnderConstruction = false; // Marquer la construction comme terminée
            }
        }
        w.state = WorkerState.Returning;
    }
}