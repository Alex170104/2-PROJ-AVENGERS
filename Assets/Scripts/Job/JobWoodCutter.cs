
using System.Linq;
using Scripts;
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
        Vector3Int woodCutterPos = Vector3Int.FloorToInt(worker.assignedBuilding.position);
        int searchRadius = 5; // Rayon de recherche des arbres
        var tilemap = FindObjectOfType<Tilemap>(); // Récupère la Tilemap contenant les arbres

        // Recherche des arbres dans le rayon
        for (int x = -searchRadius; x <= searchRadius; x++)
        {
            for (int y = -searchRadius; y <= searchRadius; y++)
            {
                Vector3Int tilePos = new Vector3Int(woodCutterPos.x + x, woodCutterPos.y + y, woodCutterPos.z);
                TileBase tile = tilemap.GetTile(tilePos);

                if (tile != null && tile.name.Contains("Tree")) // Vérifie si la tuile est un arbre
                {
                    Debug.Log($"🌲 Arbre trouvé à la position {tilePos}. Worker {worker.name} va le couper.");
                    worker.targetPosition = tilePos;
                    worker.isOnPurpose = true;
                    worker.stayDuration = 2f; // Temps pour couper l'arbre

                    // Simule la coupe de l'arbre
                    tilemap.SetTile(tilePos, null); // Supprime l'arbre de la Tilemap
                    int woodCollected = Random.Range(1, 5); // Bois récolté aléatoire
                    worker.assignedBuilding.inventoryStorageWOOD += woodCollected;

                    Debug.Log($"✅ Worker {worker.name} a coupé l'arbre et récolté {woodCollected} bois.");
                    return; // Arrête après avoir trouvé un arbre
                }
            }
        }

        Debug.LogWarning($"❌ Aucun arbre trouvé autour du WoodCutter pour le worker {worker.name}.");
    }
}