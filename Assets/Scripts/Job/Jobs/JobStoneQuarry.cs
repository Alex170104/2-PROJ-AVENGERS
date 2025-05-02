
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ResourcesManagement;
using Scripts.Natural_Element;
using Worker;
using Scripts;
using Scripts.PRODUCTION_Buildings;

public class JobStoneQuarry : MonoBehaviour, IJobBehaviour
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

        var rocks = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == NaturalElementType.Rock)
            .ToList();

        var targetedRocks = worker.assignedBuilding.assignedWorkers
            .Where(w => w.currentNaturalElementTarget != null)
            .Select(w => w.currentNaturalElementTarget)
            .ToList();

        var availableRocks = rocks
            .Where(rock => Vector3.Distance(worker.assignedBuilding.transform.position + new Vector3(2, 2, 0), rock.transform.position) <= 8f)
            .Except(targetedRocks)
            .ToList();

        switch (worker.state)
        {
            case WorkerState.Working:
                MineStone(worker, availableRocks);
                break;

            case WorkerState.Transporting:
                if (worker.assignedBuilding.InventoryStorage[ResourceType.Stone] > 0 && inventories.Count != 0)
                {
                    JobUtils.HandleTransport(worker, inventories, ResourceType.Stone,
                        worker.assignedBuilding.InventoryStorage[ResourceType.Stone],
                        (w, amount) => worker.assignedBuilding.InventoryStorage[ResourceType.Stone] -= amount);
                }
                else if (availableRocks.Count > 0)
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
                    WorkerManager.Instance.StartWait(DepositAtMine(w));
                });
                break;
        }
    }

    private void MineStone(WorkerInstance worker, List<NaturalElementInstance> availableRocks)
    {
        if (availableRocks.Count == 0)
            return;

        var rock = availableRocks.OrderBy(r => Vector3.Distance(worker.assignedBuilding.transform.position, r.transform.position)).First();

        worker.targetPosition = rock.transform.position;
        worker.state = WorkerState.Moving;
        worker.currentNaturalElementTarget = rock;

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

        int stone = w.currentNaturalElementTarget.naturalElement.stoneYield;
        w.resourceStorage[ResourceType.Stone] = stone;
        buildingManager.AddXP(w.assignedBuilding, stone);

        naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
        Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
        mapManager.surfaceTilemap.SetTile(Vector3Int.FloorToInt(w.currentNaturalElementTarget.positions[0]), null);
        Destroy(w.currentNaturalElementTarget.gameObject);

        w.currentNaturalElementTarget = null;
    }

    private IEnumerator DepositAtMine(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;

        w.assignedBuilding.InventoryStorage[ResourceType.Stone] += w.resourceStorage[ResourceType.Stone];
        w.resourceStorage[ResourceType.Stone] = 0;
    }
}
