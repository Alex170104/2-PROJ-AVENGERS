// using System;
// using System.Collections;
// using System.Collections.Generic;
// using System.Linq;
// using Scripts;
// using Scripts.PRODUCTION_Buildings;
// using UnityEngine;
// using Worker;
// using ResourcesManagement;
//
// public class JobMarketPlace : MonoBehaviour
// {
//     private BuildingManager buildingManager;
//     private bool isWorkerBusy = false;
//
//     private void Start()
//     {
//         buildingManager = FindObjectOfType<BuildingManager>();
//     }
//     
//     public void AssignTaskToWorker(WorkerInstance worker)
//     {
//         var inventory = buildingManager.buildings
//             .Where(b => b.building.type == BuildingType.Inventory)
//             .OrderBy(b => Vector3.Distance(transform.position, b.positions[0]))
//             .FirstOrDefault();
//
//         var buildingsUnderConstruction = buildingManager.buildings
//             .Where(b => b.isUnderConstruction)
//             .OrderBy(b => Vector3.Distance(worker.transform.position, b.positions[0]))
//             .ToList();
//         
//         
//         
//         if (worker.isWorker)
//         {
//             worker.state = WorkerState.Working;
//         }
//         
//         if (worker.isTransporter)
//         {
//             worker.state = WorkerState.Transporting;
//         }
//
//         switch (worker.state)
//         {
//             case WorkerState.Working:
//                 var buildingToBuild = buildingsUnderConstruction.FirstOrDefault(b => !b.assignedWorkers.Contains(worker));
//                 BringResourcesToBuild(worker, buildingToBuild);
//                 break;
//
//             case WorkerState.Transporting:
//                 if (inventory != null)
//                 {
//                     CollectResourcesFromInventory(worker, inventory);
//                 }
//                 break;
//             
//             case WorkerState.Returning:
//                 BackToMarketPlace(worker);
//                 break;
//         }
//     }
//     
//     public void CollectResourcesFromInventory(WorkerInstance worker, BuildingInstance inventory)
//     {
//         if (inventory.InventoryStorage != null && inventory.InventoryStorage.Any(resource => resource.Value > 0) && !worker.resourceStorage.Any(ressource => ressource.Value > 0) && !isWorkerBusy)
//         {
//             Debug.Log($"📦 {worker.name} se dirige vers l'inventory {inventory.name}");
//             isWorkerBusy = true;
//             worker.targetPosition = inventory.positions[0];
//             worker.state = WorkerState.Moving;
//             
//             worker.OnArrivalAction = (w) =>
//             {
//                 Debug.Log($"📦 {w.name} dépose le bois dans l'inventory {inventory.name}");
//                 WorkerManager.Instance.StartWait(WaitBeforeRecupResources(w, inventory));
//             };
//         }
//     }
//     
//     public void BringResourcesToBuild(WorkerInstance worker, BuildingInstance building)
//     {
//         foreach (var resource in building.ResourcesRequiredForConstruction)
//         {
//             if (worker.resourceStorage.ContainsKey(resource.Key))
//             {
//                 int amountNeeded = resource.Value;
//                 int amountToTake = Mathf.Min(worker.maxCapacityResource - worker.resourceStorage.Values.Sum(), amountNeeded);
//         
//                 if (amountToTake > 0)
//                 {
//                     worker.resourceStorage[resource.Key] += amountToTake;
//                     worker.assignedBuilding.InventoryStorage[resource.Key] -= amountToTake;
//                 }
//         
//                 if (worker.resourceStorage.Values.Sum() >= worker.maxCapacityResource)
//                 {
//                     break; // Le worker ne peut plus transporter plus de ressources
//                 }
//             }
//         }
//         Debug.Log($"📦 {worker.name} se dirige vers le bâtiment à construire {building.name}");
//         worker.isBusy = true;
//         isWorkerBusy = true;
//         worker.targetPosition = building.positions[0];
//         worker.state = WorkerState.Moving;
//         
//         worker.OnArrivalAction = (w) =>
//         {
//             Debug.Log($"📦 {w.name} dépose les ressources dans le bâtiment à construire {building.name}");
//             WorkerManager.Instance.StartWait(GoToBuilding(w, building));
//         };
//     }
//
//     public void BackToMarketPlace(WorkerInstance w)
//     {
//         w.targetPosition = w.assignedBuilding.positions[0];
//         w.state = WorkerState.Moving;
//         
//         w.OnArrivalAction = (worker) =>
//         {
//             if (worker.isTransporter)
//             {
//                 WorkerManager.Instance.StartWait(WaitAfterDepositInMarketPlace(worker, worker.assignedBuilding));
//             }
//             
//         };
//     }
//
//     public IEnumerator WaitBeforeRecupResources(WorkerInstance w, BuildingInstance inventory)
//     {
//         w.state = WorkerState.Busy;
//         w.gameObject.SetActive(false);
//         
//         var resourceKeys = inventory.InventoryStorage.Keys.ToList();
//         
//         foreach (var resourceKey in resourceKeys)
//         {
//             int resourcesToTake = Mathf.Min(w.maxCapacityResource, inventory.InventoryStorage[resourceKey]);
//             w.resourceStorage[resourceKey] += resourcesToTake;
//             inventory.InventoryStorage[resourceKey] -= resourcesToTake;
//         }
//         Debug.Log("Recuperation des ressources");
//         yield return new WaitForSeconds(w.stayDuration);
//         w.gameObject.SetActive(true);
//         
//         w.state = WorkerState.Returning;
//         isWorkerBusy = false;
//     }
//     
//     public IEnumerator WaitAfterDepositInMarketPlace(WorkerInstance w, BuildingInstance inventory)
//     {
//         isWorkerBusy = false;
//         w.state = WorkerState.Busy;
//         w.gameObject.SetActive(false);
//         Debug.Log("Depot des ressources");
//         yield return new WaitForSeconds(w.stayDuration);
//         foreach (var resourceKey in w.resourceStorage.Keys.ToList())
//         {
//             inventory.InventoryStorage[resourceKey] += w.resourceStorage[resourceKey];
//             w.resourceStorage[resourceKey] = 0;
//         }
//         w.gameObject.SetActive(true);
//         w.state = WorkerState.Transporting;
//     }
//     
//     public IEnumerator GoToBuilding(WorkerInstance w, BuildingInstance building)
//     {
//         w.state = WorkerState.Busy;
//         yield return new WaitForSeconds(w.stayDuration);
//         
//         foreach (var resourceKey in w.resourceStorage.Keys.ToList())
//         {
//             building.ResourcesRequiredForConstruction[resourceKey] -= w.resourceStorage[resourceKey];
//             w.resourceStorage[resourceKey] = 0;
//             building.ResourcesRequiredForConstruction[resourceKey] = 0; // S'assurer qu'il n'y a pas de valeurs négatives
//             if (building.ResourcesRequiredForConstruction.Values.All(value => value == 0))
//             {
//                 Debug.Log($"✅ Toutes les ressources ont été livrées pour le bâtiment {building.name}.");
//                 building.isUnderConstruction = false; // Marquer la construction comme terminée
//             }
//         }
//         w.state = WorkerState.Returning;
//     }
// }

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Worker;
using Scripts;
using Scripts.PRODUCTION_Buildings;

public class JobMarketPlace : MonoBehaviour, IJobBehaviour
{
    private BuildingManager buildingManager;

    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
    }
    
    public void HandleJob(WorkerInstance worker)
    {
        var inventories = buildingManager.buildings
            .Where(b => b.building.type == BuildingType.Inventory)
            .ToList();
        
        var constructionBuildings = buildingManager.buildings
            .Where(b => b.isUnderConstruction)
            .ToList();
        
        var targetedInventories = worker.assignedBuilding.assignedWorkers
            .Where(w => w.currentBuildingTarget != null)
            .Select(w => w.currentBuildingTarget)
            .ToList();
        
        var targetedConstructionBuildings = worker.assignedBuilding.assignedWorkers
            .Where(w => w.currentBuildingTarget != null)
            .Select(w => w.currentBuildingTarget)
            .ToList();
        
        var availableInventories = inventories
            .Except(targetedInventories)
            .ToList();
        
        var availableConstructionBuildings = constructionBuildings
            .Except(targetedConstructionBuildings)
            .ToList();

        
        
        switch (worker.state)
        {
            case WorkerState.Working: // === BUILDER ===
                if (constructionBuildings.Count > 0)
                {
                    StartBuilderRoutine(worker, availableConstructionBuildings);
                }
                break;

            case WorkerState.Transporting: // === TRANSPORTEUR ===
                if (inventories.Count > 0)
                {
                    StartTransporterRoutine(worker, availableInventories);
                }
                break;

            case WorkerState.Pending:
                if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isWorker)
                    worker.state = WorkerState.Working;
                else if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isTransporter)
                    worker.state = WorkerState.Transporting;
                else
                    worker.state = WorkerState.Returning;
                break;

            case WorkerState.Returning:
                ReturnToMarketPlace(worker);
                break;
        }
    }

    // === TRANSPORTEUR ===
    private void StartTransporterRoutine(WorkerInstance worker, List<BuildingInstance> availableInventories)
    {
        if (availableInventories.Count == 0) return;
        var distantInventory = availableInventories
            .OrderBy(b => Vector3.Distance(worker.transform.position, b.positions[0]))
            .FirstOrDefault();
        
        worker.targetPosition = distantInventory.positions[0];
        worker.state = WorkerState.Moving;
        worker.currentBuildingTarget = distantInventory;
        
        worker.OnArrivalAction = (w) =>
        {
            WorkerManager.Instance.StartWait(CollectResourcesFromInventory(w, distantInventory));
        };
    }

    private IEnumerator CollectResourcesFromInventory(WorkerInstance w, BuildingInstance inventory)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;
        
        foreach (var res in inventory.InventoryStorage.Keys.ToList())
        {
            int amount = Mathf.Min(w.maxCapacityResource, inventory.InventoryStorage[res]);
            inventory.InventoryStorage[res] -= amount;
            if (w.resourceStorage.TryGetValue(res, out int currentAmount))
            {
                w.resourceStorage[res] = currentAmount + amount;
            }
            else
            {
                w.resourceStorage[res] = amount;
            }
        }
        Debug.Log($"📦 {w.name} récupère les ressources depuis {inventory.name}");
        w.currentBuildingTarget = null;
    }
    
    private void ReturnToMarketPlace(WorkerInstance worker)
    {
        worker.targetPosition = worker.assignedBuilding.positions[0];
        worker.state = WorkerState.Moving;
        
        worker.OnArrivalAction = (w) =>
        {
            if (w.isTransporter)
            {
                WorkerManager.Instance.StartWait(DepositResourcesToMarketPlace(w));
            }
        };
    }

    private IEnumerator DepositResourcesToMarketPlace(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;
        
        int nbXPoints = 0;
        
        foreach (var res in w.resourceStorage.Keys.ToList())
        {
            int carriedAmount = w.resourceStorage[res];
            nbXPoints += carriedAmount;

            if (w.assignedBuilding.InventoryStorage.TryGetValue(res, out int currentInventory))
            {
                w.assignedBuilding.InventoryStorage[res] = currentInventory + carriedAmount;
            }
            else
            {
                w.assignedBuilding.InventoryStorage[res] = carriedAmount;
            }

            w.resourceStorage[res] = 0;
        }
        
        buildingManager.AddXP(w.assignedBuilding, nbXPoints);
        Debug.Log($"📦 {w.name} dépose les ressources au MarketPlace");
    }

    // === BUILDER ===
    private void StartBuilderRoutine(WorkerInstance worker, List<BuildingInstance> availableConstructionBuildings)
    {
        if (availableConstructionBuildings.Count == 0) return;
        var targetBuilding = availableConstructionBuildings
            .OrderBy(b => Vector3.Distance(worker.transform.position, b.positions[0]))
            .FirstOrDefault();
        
        TakeResourcesForConstruction(worker, targetBuilding);
        

        worker.targetPosition = targetBuilding.positions[0];
        worker.state = WorkerState.Moving;
        worker.currentBuildingTarget = targetBuilding;
        
        worker.OnArrivalAction = (w) =>
        {
            WorkerManager.Instance.StartWait(DeliverResourcesToBuilding(w, targetBuilding));
            
            
            // WorkerManager.Instance.StartWait(Wait(w.stayDuration, () =>
            // {
            //     w.targetPosition = targetBuilding.positions[0];
            //     w.OnArrivalAction = (w2) =>
            //     {
            //         DeliverResourcesToBuilding(w2, targetBuilding);
            //         w2.state = WorkerState.Busy;
            //
            //         WorkerManager.Instance.StartWait(Wait(w2.stayDuration, () =>
            //         {
            //             w2.targetPosition = transform.position;
            //             w2.OnArrivalAction = (w3) => { w3.state = WorkerState.Idle; };
            //             w2.state = WorkerState.Moving;
            //         }));
            //     };
            //     w.state = WorkerState.Moving;
            // }));
        };
        worker.state = WorkerState.Moving;
    }

    private void TakeResourcesForConstruction(WorkerInstance w, BuildingInstance building)
    {
        foreach (var resource in building.ResourcesRequiredForConstruction.Keys.ToList())
        {
            int needed = building.ResourcesRequiredForConstruction[resource];
            
            int available = 0;
            if (w.assignedBuilding.InventoryStorage.TryGetValue(resource, out int invValue))
                available = invValue;

            int currentWorkerLoad = w.resourceStorage.Values.Sum();
            int toTake = Mathf.Min(w.maxCapacityResource - currentWorkerLoad, Mathf.Min(needed, available));

            if (toTake > 0)
            {
                // Décrémenter l'inventaire du bâtiment
                w.assignedBuilding.InventoryStorage[resource] = available - toTake;

                // Ajouter à l'inventaire du worker (WORKER)
                if (w.resourceStorage.TryGetValue(resource, out int workerValue))
                {
                    w.resourceStorage[resource] = workerValue + toTake;
                }
                else
                {
                    w.resourceStorage[resource] = toTake;
                }
            }
        }

        Debug.Log($"🔨 {w.name} prend les ressources au MarketPlace pour {building.name}");
    }

    private IEnumerator DeliverResourcesToBuilding(WorkerInstance w, BuildingInstance building)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;
        int nbXPoints = 0;
        
        foreach (var resource in w.resourceStorage.Keys.ToList())
        {
            int delivered = w.resourceStorage[resource];
            nbXPoints += delivered;

            if (building.ResourcesRequiredForConstruction.TryGetValue(resource, out int remaining))
            {
                int newValue = Mathf.Max(0, remaining - delivered);
                building.ResourcesRequiredForConstruction[resource] = newValue;
            }
            else
            {
                // Optionnel : gérer le cas où le bâtiment ne demandait pas cette ressource
                Debug.LogWarning($"❗ {building.name} ne demandait pas la ressource {resource}, mais {w.name} en a livré.");
            }

            w.resourceStorage[resource] = 0;
        }


        if (building.ResourcesRequiredForConstruction.Values.All(v => v == 0))
        {
            building.isUnderConstruction = false;
            buildingManager.AddXP(w.assignedBuilding, nbXPoints);
            Debug.Log($"✅ Construction terminée : {building.name}");
            // ===CHANGEMENT DE SPRITE===
        }
        else
        {
            Debug.Log($"🔨 {w.name} a livré des ressources à {building.name}");
        }
        
        w.currentBuildingTarget = null;
    }
}
