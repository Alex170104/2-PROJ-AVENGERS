//
// using System;
// using System.Collections;
// using System.Linq;
// using Scripts;
// using Scripts.Natural_Element;
// using Scripts.PRODUCTION_Buildings;
// using UnityEngine;
// using UnityEngine.Tilemaps;
// using Worker;
//
// public class JobStoneQuarry : MonoBehaviour
// {
//     private BuildingManager buildingManager;
//     private NaturalElementManager naturalElementManager;
//     private MapManager mapManager;
//
//     private void Start()
//     {
//         if (naturalElementManager == null)
//         {
//             naturalElementManager = FindObjectOfType<NaturalElementManager>();
//         }
//
//         if (mapManager == null)
//         {
//             mapManager = FindObjectOfType<MapManager>();
//         }
//         
//         if (buildingManager == null)
//         {
//             buildingManager = FindObjectOfType<BuildingManager>();
//         }
//     }
//
//
//     public void HandleStoneQuarryJob(WorkerInstance worker)
//     {
//         var inventories = buildingManager.buildings
//             .Where(b => b.building.type == BuildingType.Inventory)
//             .ToList();
//
//         if (inventories.Count == 0)
//         {
//             foreach (var assignedWorker in worker.assignedBuilding.assignedWorkers)
//             {
//                 assignedWorker.isWorker = true;
//             }
//         }
//         else
//         {
//             foreach (var assignedWorker in worker.assignedBuilding.assignedWorkers)
//             {
//                 if (assignedWorker.isTransporter)
//                 {
//                     assignedWorker.isWorker = false;
//                 }
//             }
//         }
//         
//         switch (worker.state)
//         {
//             case WorkerState.Working:
//                 MineRock(worker);
//                 break;
//             
//             case WorkerState.Transporting:
//                 if (worker.assignedBuilding.stoneStorage > 0 && inventories.Count > 0)
//                 {
//                     TransportStone(worker);
//                 }else{worker.state = WorkerState.Working;}
//                 break;
//             
//             case WorkerState.Pending:
//                 if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isWorker)
//                 {
//                     worker.state = WorkerState.Working;
//                 }
//                 else if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isTransporter)
//                 {
//                     worker.state = WorkerState.Transporting;
//                 }
//                 else
//                 {
//                     worker.state = WorkerState.Returning;
//                 }
//                 break;
//             
//             case WorkerState.Returning:
//                 BackToStoneQuarry(worker);
//                 break;
//         }
//     }
//     
//     public void TransportStone(WorkerInstance worker)
//     {
//         // Vérifier si le worker a un bâtiment assigné et s'il s'agit d'un WoodCutter
//         if (worker.assignedBuilding != null && worker.assignedBuilding.building.type == BuildingType.StoneQuarry)
//         {
//             Debug.Log("Transporter le bois vers l'inventory");
//             // Trouver l'inventory le plus proche
//             var inventories = buildingManager.buildings
//                 .Where(b => b.building.type == BuildingType.Inventory)
//                 .ToList();
//
//             if (inventories.Count == 0)
//             {
//                 return;
//             }
//             
//             var inventory = inventories.OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position)).First();
//             worker.targetPosition = inventory.positions[0];
//             worker.state = WorkerState.Moving;
//             
//             int stoneToTransport = Mathf.Min(worker.maxCapacityResource, worker.assignedBuilding.stoneStorage);
//             worker.assignedBuilding.stoneStorage -= stoneToTransport;
//             worker.capacityResource += stoneToTransport;
//             
//             worker.OnArrivalAction = (w) =>
//             {
//                 Debug.Log($"📦 {w.name} dépose la stone dans l'inventory {inventory.name}");
//                 WorkerManager.Instance.StartWait(WaitAfterDepositInInventory(w, inventory));
//             };
//         }
//         else
//         {
//             Debug.Log($"Worker {worker.name} n'a pas de bâtiment assigné pour transporter le bois.");
//         }
//     }
//
//     public void MineRock(WorkerInstance worker)
//     {
//         // Récupérer la liste des arbres depuis le NaturalElementManager
//         
//
//         var rocks = naturalElementManager.naturalElements
//             .Where(e => e.naturalElement.Type == NaturalElementType.Rock)
//             .ToList();
//
//         if (rocks.Count == 0)
//         {
//             Debug.Log("Aucun rocher trouvé.");
//             return;
//         }
//         
//         var targetedRocks = worker.assignedBuilding.assignedWorkers
//             .Where(w => w.currentNaturalElementTarget != null)
//             .Select(w => w.currentNaturalElementTarget)
//             .ToList();
//
//         var availableRocks = rocks.Except(targetedRocks).ToList();
//
//         if (availableRocks.Count == 0)
//         {
//             Debug.Log("Tous les rochers sont déjà ciblés.");
//             return;
//         }
//
//         // Envoyer le worker vers le premier arbre trouvé
//         var rock = availableRocks.OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position)).First();
//         worker.targetPosition = rock.transform.position;
//         worker.state = WorkerState.Moving;
//         worker.currentNaturalElementTarget = rock;
//         
//         worker.OnArrivalAction = (w) =>
//         {
//             WorkerManager.Instance.StartWait(WaitAfterMine(w));
//         };
//     }
//
//     
//     private void BackToStoneQuarry(WorkerInstance worker)
//     {
//         worker.targetPosition = worker.assignedBuilding.transform.position;
//         worker.state = WorkerState.Moving;
//         
//         worker.OnArrivalAction = (w) =>
//         {
//             Debug.Log($"📦 {w.name} dépose la stone");
//             if (worker.isWorker)
//             {
//                 WorkerManager.Instance.StartWait(WaitAfterDepositStoneQuarry(w));
//             }
//             else if (worker.isTransporter)
//             {
//                 WorkerManager.Instance.StartWait(WaitBeforeTransporting(w));
//             }
//             
//         };
//     }
//     
//     private IEnumerator WaitAfterMine(WorkerInstance w)
//     {
//         w.state = WorkerState.Busy;
//         yield return new WaitForSeconds(2f);
//         w.state = WorkerState.Pending;
//         int stoneCollected = w.currentNaturalElementTarget.naturalElement.stoneYield;
//         w.capacityResource = stoneCollected;
//
//         naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
//         Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
//         Vector3Int gridPos = Vector3Int.FloorToInt(w.currentNaturalElementTarget.positions[0]);
//         mapManager.surfaceTilemap.SetTile(gridPos, null);
//         Destroy(w.currentNaturalElementTarget.gameObject);
//         w.currentNaturalElementTarget = null;
//     }
//     
//     private IEnumerator WaitAfterDepositStoneQuarry(WorkerInstance w)
//     {
//         Debug.Log("Coroutine lancée !");
//         w.state = WorkerState.Busy;
//         yield return new WaitForSeconds(2f);
//         w.state = WorkerState.Pending;
//         w.assignedBuilding.woodStorage += w.capacityResource;
//         w.capacityResource = 0;
//     }
//     
//     private IEnumerator WaitAfterDepositInInventory(WorkerInstance w, BuildingInstance closestInventory)
//     {
//         Debug.Log("Coroutine lancée !");
//         w.state = WorkerState.Busy;
//         yield return new WaitForSeconds(2f);
//         w.state = WorkerState.Pending;
//         closestInventory.inventoryStorageSTONE += w.capacityResource;
//         w.capacityResource = 0;
//     }
//     
//     private IEnumerator WaitBeforeTransporting(WorkerInstance w)
//     {
//         w.state = WorkerState.Busy;
//         yield return new WaitForSeconds(2f);
//         w.state = WorkerState.Pending;
//     }
//     
//     
// }