
using System.Linq;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;

public class JobWoodCutter : MonoBehaviour
{
    private BuildingManager buildingManager;
    
    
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
        var naturalElementManager = FindObjectOfType<NaturalElementManager>();
        if (naturalElementManager == null)
        {
            Debug.LogError("❌ NaturalElementManager introuvable !");
            return;
        }

        var trees = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == NaturalElementType.Tree)
            .ToList();

        if (trees.Count == 0)
        {
            Debug.LogWarning($"❌ Aucun arbre trouvé pour le worker {worker.name}.");
            return;
        }

        // Envoyer le worker vers le premier arbre trouvé
        var tree = trees.First();
        Debug.Log($"🌲 Arbre trouvé à la position {tree.transform.position}. Worker {worker.name} va le couper.");
        worker.targetPosition = tree.transform.position;
        worker.isOnPurpose = true;
        worker.stayDuration = 2f; // Temps pour couper l'arbre

        // Simule la coupe de l'arbre
        trees.Remove(tree); // Retirer l'arbre de la liste
        int woodCollected = tree.naturalElement.woodYield;
        worker.capacityResource += woodCollected;

        worker.targetPosition = worker.assignedBuilding.transform.position;
        worker.isOnPurpose = true;
        worker.stayDuration = 0.5f * woodCollected;

        Debug.Log($"✅ Worker {worker.name} a coupé l'arbre et récolté {woodCollected} bois.");
    }
}