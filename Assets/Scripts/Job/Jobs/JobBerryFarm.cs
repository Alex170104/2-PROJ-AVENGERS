
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ResourcesManagement;
using Scripts.Natural_Element;
using Worker;
using Scripts;
using Scripts.PRODUCTION_Buildings;

public class JobBerryFarm : MonoBehaviour, IJobBehaviour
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

        var berries = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == NaturalElementType.BerryBush)
            .ToList();

        var targetedBerries = worker.assignedBuilding.assignedWorkers
            .Where(w => w.currentNaturalElementTarget != null)
            .Select(w => w.currentNaturalElementTarget)
            .ToList();

        var availableBerries = berries
            .Where(berry => Vector3.Distance(worker.assignedBuilding.transform.position + new Vector3(2, 2, 0), berry.transform.position) <= 8f)
            .Except(targetedBerries)
            .ToList();

        switch (worker.state)
        {
            case WorkerState.Working:
                CollectBerries(worker, availableBerries);
                break;

            case WorkerState.Transporting:
                if (worker.assignedBuilding.InventoryStorage[ResourceType.Berry] > 0 && inventories.Count == 0)
                {
                    JobUtils.HandleTransport(worker, inventories, ResourceType.Berry,
                        worker.assignedBuilding.InventoryStorage[ResourceType.Berry],
                        (w, amount) => worker.assignedBuilding.InventoryStorage[ResourceType.Berry] -= amount);
                }
                else if (availableBerries.Count > 0)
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
                    WorkerManager.Instance.StartWait(DepositAtBerryFarm(w));
                });
                break;
        }
    }

    private void CollectBerries(WorkerInstance worker, List<NaturalElementInstance> availableBerries)
    {
        if (availableBerries.Count == 0)
            return;

        var berry = availableBerries.OrderBy(b => Vector3.Distance(worker.assignedBuilding.transform.position, b.transform.position)).First();

        worker.targetPosition = berry.transform.position;
        worker.state = WorkerState.Moving;
        worker.currentNaturalElementTarget = berry;

        worker.OnArrivalAction = (w) =>
        {
            WorkerManager.Instance.StartWait(WaitAfterMine(w));
        };
    }

    private IEnumerator WaitAfterMine(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;

        int berry = w.currentNaturalElementTarget.naturalElement.berryYield;
        w.resourceStorage[ResourceType.Berry] = berry;
        buildingManager.AddXP(w.assignedBuilding, berry);

        naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
        Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
        mapManager.surfaceTilemap.SetTile(Vector3Int.FloorToInt(w.currentNaturalElementTarget.positions[0]), null);
        Destroy(w.currentNaturalElementTarget.gameObject);

        w.currentNaturalElementTarget = null;
    }

    private IEnumerator DepositAtBerryFarm(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;

        w.assignedBuilding.InventoryStorage[ResourceType.Berry] += w.resourceStorage[ResourceType.Berry];
        w.resourceStorage[ResourceType.Berry] = 0;
    }
}
