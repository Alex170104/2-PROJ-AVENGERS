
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
    }


    public void HandleWoodcutterJob(WorkerInstance worker)
    {
        switch (worker.state)
        {
            case WorkerState.Cutting:
                CutTrees(worker);
                break;
            
            case WorkerState.Pending:
                if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isCutter)
                {
                    worker.state = WorkerState.Cutting;
                }
                else if (worker.isTransporter)
                {
                    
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
            // Trouver l'inventory le plus proche
            var closestInventory = buildingManager.buildings
                .Where(b => b.building.Type == BuildingType.Inventory)
                .OrderBy(b => Vector3.Distance(worker.assignedBuilding.position, b.position))
                .FirstOrDefault();

            if (closestInventory != null)
            {
                Debug.Log($"Worker {worker.name} transporte le bois vers l'inventory {closestInventory.name}.");
                worker.targetPosition = closestInventory.position;
                int woodToTransport = Mathf.Min(worker.maxCapacityResource, worker.assignedBuilding.inventoryStorageWOOD);
                worker.capacityResource = woodToTransport;
                worker.isOnPurpose = true;
                worker.stayDuration = 0.5f * woodToTransport;
                
                // DepositWood(worker, closestInventory);
            }
            else
            {
                Debug.LogWarning($"❌ Aucun inventory trouvé pour le worker {worker.name}.");
            }
        }
        else
        {
            Debug.Log($"Worker {worker.name} n'a pas de bâtiment assigné pour transporter le bois.");
        }
    }
    
    // private void DepositWood(WorkerInstance worker, BuildingInstance closestInventory)
    // {
    //     if (closestInventory != null)
    //     {
    //         // Vérifie si le worker transporte du bois
    //         if (worker.capacityResource > 0)
    //         {
    //             // Ajoute le bois transporté par le worker à l'inventaire
    //             closestInventory.inventoryStorageWOOD += worker.capacityResource;
    //
    //             Debug.Log($"✅ Worker {worker.name} a déposé {worker.capacityResource} bois dans l'inventory {closestInventory.name}.");
    //
    //             // Réinitialise la quantité de bois transportée par le worker
    //             worker.capacityResource = 0;
    //
    //             // Met à jour l'état du worker
    //             worker.isOnPurpose = false;
    //         }
    //         else
    //         {
    //             Debug.LogWarning($"❌ Worker {worker.name} n'a pas de bois à déposer.");
    //         }
    //     }
    //     else
    //     {
    //         Debug.LogError($"❌ Aucun inventory valide pour déposer le bois.");
    //     }
    // }


    public void CutTrees(WorkerInstance worker)
    {
        // Récupérer la liste des arbres depuis le NaturalElementManager
        

        var trees = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == NaturalElementType.Tree)
            .ToList();

        // Envoyer le worker vers le premier arbre trouvé
        var tree = trees.First();
        worker.targetPosition = tree.transform.position;
        worker.state = WorkerState.Moving;
        worker.currentNaturalElementTarget = tree;
        
        worker.OnArrivalAction = (w) =>
        {
            Debug.Log($"🪓 {w.name} coupe l’arbre");
            WorkerManager.Instance.StartWaitAfterCut(WaitAfterCut(w));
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
            WorkerManager.Instance.StartWaitAfterDeposit(WaitAfterDeposit(w));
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
    
    private IEnumerator WaitAfterDeposit(WorkerInstance w)
    {
        Debug.Log("Coroutine lancée !");
        w.state = WorkerState.Busy;
        yield return new WaitForSeconds(2f);
        w.state = WorkerState.Pending;
        w.assignedBuilding.woodStorage += w.capacityResource;
        w.capacityResource = 0;
    }
    
    
}