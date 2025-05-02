using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Worker;
using Scripts;
using ResourcesManagement;

public static class JobUtils
{
    public static void HandleTransport(
        WorkerInstance worker, 
        List<BuildingInstance> inventories, 
        ResourceType resourceType,
        int buildingStorage,
        System.Action<WorkerInstance, int> onWithdraw)
    {
        if (worker.assignedBuilding == null || inventories.Count == 0)
            return;

        var closestInventory = inventories
            .OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position))
            .First();

        worker.targetPosition = closestInventory.positions[0];
        worker.state = WorkerState.Moving;

        int amount = Mathf.Min(worker.maxCapacityResource, buildingStorage);
        onWithdraw(worker, amount); // on retire les ressources du bâtiment
        worker.resourceStorage[resourceType] += amount;

        worker.OnArrivalAction = (w) =>
        {
            WorkerManager.Instance.StartWait(DepositToInventory(w, closestInventory, resourceType));
        };
    }

    public static void ReturnToBuilding(WorkerInstance worker, System.Action<WorkerInstance> onArrival)
    {
        worker.targetPosition = worker.assignedBuilding.transform.position;
        worker.state = WorkerState.Moving;
        worker.OnArrivalAction = onArrival;
    }

    public static IEnumerator DepositToInventory(WorkerInstance w, BuildingInstance inventory, ResourceType type)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;

        inventory.InventoryStorage[type] += w.resourceStorage[type];
        w.resourceStorage[type] = 0;
    }

    public static IEnumerator DefaultWait(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;
    }
}
