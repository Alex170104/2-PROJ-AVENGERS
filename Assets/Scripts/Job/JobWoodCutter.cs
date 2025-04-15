using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;
using Worker;

public class JobWoodCutter : MonoBehaviour
{
    private BuildingManager buildingManager;
    private NaturalElementManager naturalElementManager;
    private MapManager mapManager;

    private void Start()
    {
        if (naturalElementManager == null)
            naturalElementManager = FindObjectOfType<NaturalElementManager>();

        if (mapManager == null)
            mapManager = FindObjectOfType<MapManager>();

        if (buildingManager == null)
            buildingManager = FindObjectOfType<BuildingManager>();
    }

    public void HandleWoodcutterJob(WorkerInstance worker)
    {
        // Ne rien faire si le worker est en déplacement ou occupé
        if (worker.state == WorkerState.Moving || worker.state == WorkerState.Busy)
            return;

        var inventories = buildingManager.buildings
            .Where(b => b.building.Type == BuildingType.Inventory)
            .ToList();

        var trees = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == NaturalElementType.Tree)
            .ToList();

        var targetedTrees = worker.assignedBuilding.assignedWorkers
            .Where(w => w.currentNaturalElementTarget != null)
            .Select(w => w.currentNaturalElementTarget)
            .ToList();

        var availableTrees = trees
            .Where(tree => Vector3.Distance(worker.assignedBuilding.transform.position, tree.transform.position) <= 4f)
            .Except(targetedTrees)
            .ToList();

        switch (worker.state)
        {
            case WorkerState.Working:
                CutTrees(worker, trees, availableTrees);
                break;

            case WorkerState.Transporting:
                if (worker.assignedBuilding.woodStorage > 0 && inventories.Count > 0)
                {
                    TransportWood(worker, inventories);
                }
                else if (availableTrees.Count > 0)
                {
                    worker.state = WorkerState.Working;
                }
                else
                {
                    worker.state = WorkerState.Returning;
                }
                break;

            case WorkerState.Pending:
                if (worker.isWorker)
                    worker.state = WorkerState.Working;
                else if (worker.isTransporter)
                    worker.state = WorkerState.Transporting;
                break;

            case WorkerState.Returning:
                BackToWoodCutter(worker);
                break;
        }
    }

    public void TransportWood(WorkerInstance worker, List<BuildingInstance> inventories)
    {
        if (worker.assignedBuilding == null || worker.assignedBuilding.building.Type != BuildingType.WoodCutter)
            return;

        if (inventories.Count == 0)
            return;

        var inventory = inventories
            .OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position))
            .First();

        int woodToTransport = Mathf.Min(worker.maxCapacityResource, worker.assignedBuilding.woodStorage);
        worker.assignedBuilding.woodStorage -= woodToTransport;
        worker.capacityResource += woodToTransport;

        worker.state = WorkerState.Transporting;
        worker.targetPosition = inventory.position;
        worker.OnArrivalAction = (w) =>
        {
            WorkerManager.Instance.StartWait(WaitAfterDepositInInventory(w, inventory, () =>
            {
                w.targetPosition = w.assignedBuilding.transform.position;
                w.OnArrivalAction = (w2) =>
                {
                    w2.state = WorkerState.Pending;
                };
            }));
        };
    }

    public void CutTrees(WorkerInstance worker, List<NaturalElementInstance> trees, List<NaturalElementInstance> availableTrees)
    {
        if (trees.Count == 0 || availableTrees.Count == 0)
            return;

        var tree = availableTrees
            .OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position))
            .First();

        worker.targetPosition = tree.transform.position;
        worker.state = WorkerState.Moving;
        worker.currentNaturalElementTarget = tree;

        worker.OnArrivalAction = (w) =>
        {
            WorkerManager.Instance.StartWait(WaitAfterCut(w));
        };
    }

    private void BackToWoodCutter(WorkerInstance worker)
    {
        worker.targetPosition = worker.assignedBuilding.transform.position;
        worker.state = WorkerState.Moving;

        worker.OnArrivalAction = (w) =>
        {
            if (worker.isWorker)
            {
                WorkerManager.Instance.StartWait(WaitAfterDepositWoodCutter(w));
            }
            else if (worker.isTransporter)
            {
                WorkerManager.Instance.StartWait(WaitBeforeTransporting(w));
            }
        };
    }

    private IEnumerator WaitAfterCut(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;
        int woodCollected = w.currentNaturalElementTarget.naturalElement.woodYield;
        w.capacityResource = woodCollected;

        naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
        Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
        Vector3Int gridPos = Vector3Int.FloorToInt(w.currentNaturalElementTarget.position);
        mapManager.surfaceTilemap.SetTile(gridPos, null);
        Destroy(w.currentNaturalElementTarget.gameObject);
        w.currentNaturalElementTarget = null;
    }

    private IEnumerator WaitAfterDepositWoodCutter(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.assignedBuilding.woodStorage += w.capacityResource;
        w.capacityResource = 0;
        w.state = WorkerState.Pending;
    }

    private IEnumerator WaitAfterDepositInInventory(WorkerInstance w, BuildingInstance inventory, Action callback)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        inventory.inventoryStorageWOOD += w.capacityResource;
        w.capacityResource = 0;
        w.state = WorkerState.Transporting;
        callback?.Invoke();
    }

    private IEnumerator WaitBeforeTransporting(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;
    }

    private void OnDrawGizmos()
    {
        if (buildingManager == null) return;

        var woodCutterBuildings = buildingManager.buildings
            .Where(b => b.building.Type == BuildingType.WoodCutter)
            .ToList();

        Gizmos.color = Color.green;

        foreach (var woodCutter in woodCutterBuildings)
        {
            Gizmos.DrawWireSphere(woodCutter.transform.position, 4f);
        }
    }
}
