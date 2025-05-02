
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ResourcesManagement;
using Scripts.Natural_Element;
using Worker;
using Scripts;
using Scripts.PRODUCTION_Buildings;

public class JobWoodCutter : MonoBehaviour, IJobBehaviour
{
    private NaturalElementManager naturalElementManager;
    private BuildingManager buildingManager;
    private MapManager mapManager;

    private void Start()
    {
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        buildingManager = FindObjectOfType<BuildingManager>();
        mapManager = FindObjectOfType<MapManager>();
    }

    public void HandleJob(WorkerInstance worker)
    {
        var inventories = buildingManager.buildings
            .Where(b => b.building.type == BuildingType.Inventory)
            .ToList();

        var trees = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == NaturalElementType.Tree)
            .ToList();

        var targetedTrees = worker.assignedBuilding.assignedWorkers
            .Where(w => w.currentNaturalElementTarget != null)
            .Select(w => w.currentNaturalElementTarget)
            .ToList();

        var availableTrees = trees
            .Where(tree => Vector3.Distance(worker.assignedBuilding.transform.position + new Vector3(2, 2, 0), tree.transform.position) <= 8f)
            .Except(targetedTrees)
            .ToList();

        switch (worker.state)
        {
            case WorkerState.Working:
                CutTree(worker, availableTrees);
                break;

            case WorkerState.Transporting:
                if (worker.assignedBuilding.InventoryStorage[ResourceType.Wood] > 0 && inventories.Count > 0)
                {
                    JobUtils.HandleTransport(worker, inventories, ResourceType.Wood,
                        worker.assignedBuilding.InventoryStorage[ResourceType.Wood],
                        (w, amount) => worker.assignedBuilding.InventoryStorage[ResourceType.Wood] -= amount);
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
                if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isWorker)
                    worker.state = WorkerState.Working;
                else if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isTransporter)
                    worker.state = WorkerState.Transporting;
                else
                    worker.state = WorkerState.Returning;
                break;

            case WorkerState.Returning:
                JobUtils.ReturnToBuilding(worker, (w) =>
                {
                    WorkerManager.Instance.StartWait(DepositAtCutter(w));
                });
                break;
        }
    }

    private void CutTree(WorkerInstance worker, List<NaturalElementInstance> availableTrees)
    {
        if (availableTrees.Count == 0)
            return;

        var tree = availableTrees.OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position)).First();

        worker.targetPosition = tree.transform.position;
        worker.state = WorkerState.Moving;
        worker.currentNaturalElementTarget = tree;

        worker.OnArrivalAction = (w) =>
        {
            WorkerManager.Instance.StartWait(WaitAfterCut(w));
        };
    }

    private IEnumerator WaitAfterCut(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;

        int wood = w.currentNaturalElementTarget.naturalElement.woodYield;
        w.resourceStorage[ResourceType.Wood] = wood;
        buildingManager.AddXP(w.assignedBuilding, wood);

        naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
        Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
        mapManager.surfaceTilemap.SetTile(Vector3Int.FloorToInt(w.currentNaturalElementTarget.positions[0]), null);
        Destroy(w.currentNaturalElementTarget.gameObject);

        w.currentNaturalElementTarget = null;
    }

    private IEnumerator DepositAtCutter(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;

        w.assignedBuilding.InventoryStorage[ResourceType.Wood] += w.resourceStorage[ResourceType.Wood];
        w.resourceStorage[ResourceType.Wood] = 0;
    }
}
