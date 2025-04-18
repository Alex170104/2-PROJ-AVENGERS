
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
        {
            naturalElementManager = FindObjectOfType<NaturalElementManager>();
        }

        if (mapManager == null)
        {
            mapManager = FindObjectOfType<MapManager>();
        }
        
        if (buildingManager == null)
        {
            buildingManager = FindObjectOfType<BuildingManager>();
        }
    }


    public void HandleWoodcutterJob(WorkerInstance worker)
    {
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
        
        // if (inventories.Count == 0)
        // {
        //     foreach (var assignedWorker in worker.assignedBuilding.assignedWorkers)
        //     {
        //         assignedWorker.isWorker = true;
        //     }
        // }
        // else
        // {
        //     foreach (var assignedWorker in worker.assignedBuilding.assignedWorkers)
        //     {
        //         if (assignedWorker.isTransporter)
        //         {
        //             assignedWorker.isWorker = false;
        //             assignedWorker.state = WorkerState.Transporting;
        //         }
        //     }
        // }
        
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
                if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isWorker)
                {
                    worker.state = WorkerState.Working;
                }
                else if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isTransporter)
                {
                    worker.state = WorkerState.Transporting;
                }
                else
                {
                    worker.state = WorkerState.Returning;
                }
                break;
            
            case WorkerState.Returning:
                BackToWoodCutter(worker);
                break;
        }
    }
    
    public void TransportWood(WorkerInstance worker, List<BuildingInstance> inventories)
    {
        // Vérifier si le worker a un bâtiment assigné et s'il s'agit d'un WoodCutter
        if (worker.assignedBuilding != null && worker.assignedBuilding.building.Type == BuildingType.WoodCutter)
        {
            Debug.Log("Transporter le bois vers l'inventory");
            // Trouver l'inventory le plus proche


            if (inventories.Count == 0)
            {
                return;
            }
            
            var inventory = inventories.OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position)).First();
            worker.targetPosition = inventory.position;
            worker.state = WorkerState.Moving;
            
            int woodToTransport = Mathf.Min(worker.maxCapacityResource, worker.assignedBuilding.woodStorage);
            worker.assignedBuilding.woodStorage -= woodToTransport;
            worker.capacityResource += woodToTransport;
            
            worker.OnArrivalAction = (w) =>
            {
                Debug.Log($"📦 {w.name} dépose le bois dans l'inventory {inventory.name}");
                WorkerManager.Instance.StartWait(WaitAfterDepositInInventory(w, inventory));
            };
        }
        else
        {
            Debug.Log($"Worker {worker.name} n'a pas de bâtiment assigné pour transporter le bois.");
        }
    }

    public void CutTrees(WorkerInstance worker, List<NaturalElementInstance> trees, List<NaturalElementInstance> availableTrees)
    {

        if (trees.Count == 0)
        {
            return;
        }

        if (availableTrees.Count == 0)
        {
            Debug.Log("Tous les arbres sont déjà ciblés.");
            return;
        }

        // Envoyer le worker vers le premier arbre trouvé
        var tree = availableTrees.OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position)).First();
        worker.targetPosition = tree.transform.position;
        worker.state = WorkerState.Moving;
        worker.currentNaturalElementTarget = tree;
        
        worker.OnArrivalAction = (w) =>
        {
            Debug.Log($"🪓 {w.name} coupe l’arbre");
            WorkerManager.Instance.StartWait(WaitAfterCut(w));
        };
        Debug.Log($"🌲 Worker {worker.name} se dirige vers l’arbre à {tree.transform.position}");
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
        Debug.Log("Coroutine lancée !");
        Debug.Log(w.state);
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(w.stayDuration);
        w.state = WorkerState.Pending;
        int woodCollected = w.currentNaturalElementTarget.naturalElement.woodYield;
        w.capacityResource = woodCollected;
        buildingManager.AddXP(w.assignedBuilding, w.capacityResource);

        naturalElementManager.naturalElements.Remove(w.currentNaturalElementTarget);
        Destroy(w.currentNaturalElementTarget.GetComponentInChildren<SpriteRenderer>());
        Vector3Int gridPos = Vector3Int.FloorToInt(w.currentNaturalElementTarget.position);
        mapManager.surfaceTilemap.SetTile(gridPos, null);
        Destroy(w.currentNaturalElementTarget.gameObject);
        w.currentNaturalElementTarget = null;
    }
    
    private IEnumerator WaitAfterDepositWoodCutter(WorkerInstance w)
    {
        Debug.Log("Coroutine lancée !");
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;
        w.assignedBuilding.woodStorage += w.capacityResource;
        w.capacityResource = 0;
    }
    
    private IEnumerator WaitAfterDepositInInventory(WorkerInstance w, BuildingInstance closestInventory)
    {
        Debug.Log("Coroutine lancée !");
        w.state = WorkerState.Busy;
        w.gameObject.SetActive(false);
        yield return new WaitForSeconds(w.stayDuration);
        w.gameObject.SetActive(true);
        w.state = WorkerState.Pending;
        closestInventory.inventoryStorageWOOD += w.capacityResource;
        w.capacityResource = 0;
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

        // Récupérer tous les bâtiments de type WoodCutter
        var woodCutterBuildings = buildingManager.buildings
            .Where(b => b.building.Type == BuildingType.WoodCutter)
            .ToList();

        Gizmos.color = Color.green;

        foreach (var woodCutter in woodCutterBuildings)
        {
            // Dessiner un cercle autour de chaque WoodCutter avec une portée de 4 unités
            Gizmos.DrawWireSphere(woodCutter.transform.position, 4f);
        }
    }
    
    
}