
using System;
using System.Collections;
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
        switch (worker.state)
        {
            case WorkerState.Cutting:
                CutTrees(worker);
                break;
            
            case WorkerState.Transporting:
                if (worker.assignedBuilding.woodStorage > 0)
                {
                    TransportWood(worker);
                }
                break;
            
            case WorkerState.Pending:
                if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isCutter)
                {
                    worker.state = WorkerState.Cutting;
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
    
    public void TransportWood(WorkerInstance worker)
    {
        // Vérifier si le worker a un bâtiment assigné et s'il s'agit d'un WoodCutter
        if (worker.assignedBuilding != null && worker.assignedBuilding.building.Type == BuildingType.WoodCutter)
        {
            Debug.Log("Transporter le bois vers l'inventory");
            // Trouver l'inventory le plus proche
            var inventories = buildingManager.buildings
                .Where(b => b.building.Type == BuildingType.Inventory)
                .ToList();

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

    public void CutTrees(WorkerInstance worker)
    {
        // Récupérer la liste des arbres depuis le NaturalElementManager
        

        var trees = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == NaturalElementType.Tree)
            .ToList();

        if (trees.Count == 0)
        {
            return;
        }

        // Envoyer le worker vers le premier arbre trouvé
        var tree = trees.OrderBy(t => Vector3.Distance(worker.assignedBuilding.transform.position, t.transform.position)).First();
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
            Debug.Log($"📦 {w.name} dépose le bois");
            if (worker.isCutter)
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
        yield return new WaitForSeconds(2f);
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
        Debug.Log("Coroutine lancée !");
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(2f);
        w.state = WorkerState.Pending;
        w.assignedBuilding.woodStorage += w.capacityResource;
        w.capacityResource = 0;
    }
    
    private IEnumerator WaitAfterDepositInInventory(WorkerInstance w, BuildingInstance closestInventory)
    {
        Debug.Log("Coroutine lancée !");
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(2f);
        w.state = WorkerState.Pending;
        closestInventory.inventoryStorageWOOD += w.capacityResource;
        w.capacityResource = 0;
    }
    
    private IEnumerator WaitBeforeTransporting(WorkerInstance w)
    {
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(2f);
        w.state = WorkerState.Pending;
    }
    
    
}