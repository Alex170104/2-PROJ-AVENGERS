using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using Worker;

public class JobHouse : MonoBehaviour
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
             yield return new WaitForSeconds(Random.Range(20f, 30f));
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
         
         var marketPlace = buildingManager.buildings
             .Where(b => b.building.type == BuildingType.MarketPlace)
             .OrderBy(b => Vector3.Distance(worker.transform.position, b.positions[0]))
             .FirstOrDefault();

         if (availableBushes.Count == 0)
         {
             // worker.state = WorkerState.Idle;
             yield break;
         }

         var berryBush = availableBushes[0];
         reservedBushes.Add(berryBush); // ✅ Réservation

         worker.targetPosition = berryBush.positions[0];
         worker.currentNaturalElementTarget = berryBush;
         worker.state = WorkerState.Moving;

         bool arrivedAtBush = false;
         worker.OnArrivalAction = (w) =>
         {
             arrivedAtBush = true;
             WorkerManager.Instance.StartWait(WaitAfterPick(w));
         };

         yield return new WaitUntil(() => worker.state == WorkerState.Pending);

         GoToMarketPlace(worker, marketPlace);

         // yield return new WaitUntil(() => worker.state == WorkerState.Idle);

         // 🧹 Nettoyage du bush dans la liste (il a été récolté + destroy)
         reservedBushes.Remove(berryBush);
     }
     
     private void GoToMarketPlace(WorkerInstance worker, BuildingInstance marketPlace)
     {
         worker.targetPosition = marketPlace.positions[0];
         worker.state = WorkerState.Moving;
         worker.OnArrivalAction = (w) =>
         {
             WorkerManager.Instance.StartWait(WaitAfterDeposit(w, marketPlace));
         };
     }

     public IEnumerator WaitAfterPick(WorkerInstance w)
     {
         w.state = WorkerState.Busy;
         yield return new WaitForSeconds(w.stayDuration);
         w.state = WorkerState.Pending;
         int berryCollected = w.currentNaturalElementTarget.naturalElement.berryYield;
         w.resourceStorage[ResourceType.Berry] = berryCollected;
         
         naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
         Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
         Vector3Int gridPos = Vector3Int.FloorToInt(w.currentNaturalElementTarget.positions[0]);
         mapManager.surfaceTilemap.SetTile(gridPos, null);
         reservedBushes.Remove(w.currentNaturalElementTarget);
         Destroy(w.currentNaturalElementTarget.gameObject);
         w.currentNaturalElementTarget = null;
     }
     
     public IEnumerator WaitAfterDeposit(WorkerInstance w, BuildingInstance marketPlace)
     {
         w.state = WorkerState.Busy;
         w.gameObject.SetActive(false);
         yield return new WaitForSeconds(w.stayDuration);
         w.gameObject.SetActive(true);
         // w.state = WorkerState.Idle;
         marketPlace.InventoryStorage[ResourceType.Berry] += w.resourceStorage[ResourceType.Berry];
         w.capacityResource = 0;
     }
}

