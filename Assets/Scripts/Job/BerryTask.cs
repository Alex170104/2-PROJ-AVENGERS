using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Scripts;
using Scripts.Natural_Element;
using UnityEngine;
using Worker;

public class BerryTask : MonoBehaviour
{
    private NaturalElementManager naturalElementManager;
    private BuildingManager buildingManager;
    private WorkerManager workerManager;
    private MapManager mapManager;
    
    public HashSet<WorkerInstance> startedRoutines = new();
    private HashSet<NaturalElementInstance> reservedBushes = new HashSet<NaturalElementInstance>();

    
    private void Start()
    {
        if (naturalElementManager == null)
        {
            naturalElementManager = FindObjectOfType<NaturalElementManager>();
        }

        if (buildingManager == null)
        {
            buildingManager = FindObjectOfType<BuildingManager>();
        }
        
        if (workerManager == null)
        {
            workerManager = FindObjectOfType<WorkerManager>();
        }
        
        if (mapManager == null)
        {
            mapManager = FindObjectOfType<MapManager>();
        }
    }
    
    // public void StartWorkerRoutine(WorkerInstance worker)
    // {
    //     if (!startedRoutines.Contains(worker))
    //     {
    //         startedRoutines.Add(worker);
    //         StartCoroutine(WorkerRoutine(worker));
    //     }
    // }
    //
    // private IEnumerator WorkerRoutine(WorkerInstance worker)
    // {
    //     yield return new WaitForSeconds(Random.Range(5f, 10f));
    //
    //     while (worker.job == null)
    //     {
    //         AssignTemporaryBerryTask(worker);
    //         yield return new WaitForSeconds(Random.Range(20f, 30f));
    //     }
    // }
    //
    // public void AssignTemporaryBerryTask(WorkerInstance worker)
    // {
    //     Debug.Log("WorkerSTATE: " + worker.state);
    //     switch (worker.state)
    //     {
    //         case WorkerState.Idle:
    //             worker.state = WorkerState.Working;
    //             break;
    //         case WorkerState.Working:
    //             TemporaryBerryTask(worker);
    //             break;
    //         case WorkerState.Pending:
    //             Debug.Log("Worker is pending, waiting for berry bush.");
    //             GoToHouse(worker);
    //             break;
    //     }
    // }
    
    public void StartWorkerRoutine(WorkerInstance worker)
    {
        if (!startedRoutines.Contains(worker))
        {
            startedRoutines.Add(worker);
            StartCoroutine(WorkerRoutine(worker));
        }
    }

    private IEnumerator WorkerRoutine(WorkerInstance worker)
    {
        while (worker.job == null)
        {
            yield return AssignAndHandleBerryTask(worker);
            yield return new WaitForSeconds(Random.Range(20f, 30f)); // Attente APRES la tâche complète
        }
    }

    private IEnumerator AssignAndHandleBerryTask(WorkerInstance worker)
    {
        if (worker.state != WorkerState.Idle) yield break;

        worker.state = WorkerState.Working;

        // 🔎 On cherche le bush le plus proche qui n’est pas réservé
        var availableBushes = naturalElementManager.naturalElements
            .Where(n => n.naturalElement.Type == NaturalElementType.BerryBush && n.naturalElement.berryYield > 0)
            .Where(n => !reservedBushes.Contains(n))
            .OrderBy(n => Vector3.Distance(worker.transform.position, n.transform.position))
            .ToList();

        if (availableBushes.Count == 0)
        {
            worker.state = WorkerState.Idle;
            yield break;
        }

        var berryBush = availableBushes[0];
        reservedBushes.Add(berryBush); // ✅ Réservation
        
        yield return new WaitForSeconds(5f);

        worker.targetPosition = berryBush.position;
        worker.currentNaturalElementTarget = berryBush;
        worker.state = WorkerState.Moving;

        bool arrivedAtBush = false;
        worker.OnArrivalAction = (w) =>
        {
            arrivedAtBush = true;
            WorkerManager.Instance.StartWait(WaitAfterPick(w));
        };

        yield return new WaitUntil(() => worker.state == WorkerState.Pending);

        GoToHouse(worker);

        yield return new WaitUntil(() => worker.state == WorkerState.Idle);

        // 🧹 Nettoyage du bush dans la liste (il a été récolté + destroy)
        reservedBushes.Remove(berryBush);
    }
    
    private void GoToHouse(WorkerInstance worker)
    {
        if (worker.assignedHouse != null)
        {
            worker.targetPosition = worker.assignedHouse.position;
            worker.state = WorkerState.Moving;
            worker.OnArrivalAction = (w) =>
            {
                WorkerManager.Instance.StartWait(WaitAfterDeposit(w));
            };
        }
    }

    public IEnumerator WaitAfterPick(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;
        int berryCollected = w.currentNaturalElementTarget.naturalElement.berryYield;
        w.capacityResource = berryCollected;
        
        naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
        Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
        Vector3Int gridPos = Vector3Int.FloorToInt(w.currentNaturalElementTarget.position);
        mapManager.surfaceTilemap.SetTile(gridPos, null);
        reservedBushes.Remove(w.currentNaturalElementTarget);
        Destroy(w.currentNaturalElementTarget.gameObject);
        w.currentNaturalElementTarget = null;
    }
    
    public IEnumerator WaitAfterDeposit(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Idle;
        w.assignedHouse.berryStorageHouse += w.capacityResource;
        w.capacityResource = 0;
    }
}