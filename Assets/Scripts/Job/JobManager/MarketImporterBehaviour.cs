using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;

public class MarketImporterBehaviour : BaseJobMarketBehaviour
{
    private BuildingInstance market;

    public override void Start()
    {
        base.Start();
        market = GetComponent<BuildingInstance>();
    }

    protected override IEnumerator JobCycle(WorkerInstance worker)
    {
        workerStates[worker] = true;

        // Cherche un inventaire qui a des ressources
        var inventories = buildingManager.buildings
            .Where(b => b != market &&
                        b.building.type == BuildingType.Inventory &&
                        b.InventoryStorage.Any(r => r.Value > 0))
            .OrderBy(b => Vector3.Distance(worker.transform.position, b.transform.position))
            .ToList();

        if (inventories.Count == 0)
        {
            Debug.Log("Aucun inventaire avec des ressources.");
            workerStates[worker] = false;
            yield break;
        }

        var targetInventory = inventories.First();

        // Va vers l'inventaire
        worker.target = targetInventory.transform;
        worker.isArrived = false;

        worker.OnArrivalAction = (w) =>
        {
            w.OnArrivalAction = null;

            // Récupère toutes les ressources
            foreach (var kvp in targetInventory.InventoryStorage.ToList())
            {
                int amount = kvp.Value;
                if (amount <= 0) continue;

                w.resourceStorage[kvp.Key] += amount;
                targetInventory.InventoryStorage[kvp.Key] = 0;
            }

            // Aller vers le MarketPlace
            w.target = market.transform;
            w.isArrived = false;

            w.OnArrivalAction = (w2) =>
            {
                w2.OnArrivalAction = null;

                foreach (var kvp in w2.resourceStorage.ToList())
                {
                    market.InventoryStorage[kvp.Key] += kvp.Value;
                    w2.resourceStorage[kvp.Key] = 0;
                }

                workerStates[w2] = false;

                // Restart job cycle
                HandleJob(w2);
            };
        };

        yield return null;
    }
}
