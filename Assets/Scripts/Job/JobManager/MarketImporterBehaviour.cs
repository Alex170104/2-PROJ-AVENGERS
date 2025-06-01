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
    private HashSet<BuildingInstance> targetedInventories = new HashSet<BuildingInstance>();
    private int priorityWorkersCount = 0;

    public override void Start()
    {
        base.Start();
        market = GetComponent<BuildingInstance>();
        StartCoroutine(DistributeToolsCoroutine());
    }
    
    protected override IEnumerator JobCycle(WorkerInstance worker)
    {
        workerStates[worker] = true;
        try
        {
            while (true)
            {
                if (worker.isDead || worker.state != WorkerState.Working)
                    yield break;

                // --- Gestion des transferts Inventory -> MarketPlace ---
                var inventories = buildingManager.buildings
                    .Where(b => b.building.type == BuildingType.Inventory && !targetedInventories.Contains(b))
                    .OrderBy(b => Vector3.Distance(worker.transform.position, b.transform.position))
                    .ToList();

                if (inventories.Count == 0)
                {
                    yield return new WaitForSeconds(5f);
                    continue;
                }

                var targetInventory = inventories.First();
                targetedInventories.Add(targetInventory);

                worker.target = targetInventory.positions[0];
                worker.isArrived = false;

                bool inventoryArrived = false;
                worker.OnArrivalAction = (w) =>
                {
                    w.OnArrivalAction = null;

                    foreach (var kvp in targetInventory.InventoryStorage.ToList())
                    {
                        int amount = kvp.Value;
                        if (amount <= 0) continue;

                        w.resourceStorage[kvp.Key] += amount;
                        targetInventory.InventoryStorage[kvp.Key] = 0;
                    }

                    targetedInventories.Remove(targetInventory);

                    w.target = market.positions[0];
                    w.isArrived = false;

                    w.OnArrivalAction = (w2) =>
                    {
                        w2.OnArrivalAction = null;

                        foreach (var kvp in w2.resourceStorage.ToList())
                        {
                            market.InventoryStorage[kvp.Key] += kvp.Value;
                            w2.resourceStorage[kvp.Key] = 0;
                        }

                        inventoryArrived = true;
                    };
                };

                // Attendre que le worker ait fait l'aller-retour complet
                while (!inventoryArrived && worker.state == WorkerState.Working && !worker.isDead) 
                    yield return null;
            }
        }
        finally
        {
            workerStates[worker] = false;
        }
    }
    
    private IEnumerator DistributeToolsCoroutine()
    {
        ResourceType[] toolTypes = {
            ResourceType.ToolWood,
            ResourceType.ToolStone,
            ResourceType.ToolGold,
            ResourceType.ToolDiamond,
            ResourceType.ToolAdamantium
        };

        while (true)
        {
            foreach (var inventory in buildingManager.buildings
                         .Where(b => b.building.type == BuildingType.Inventory))
            {
                foreach (var tool in toolTypes)
                {
                    if (!inventory.InventoryStorage.ContainsKey(tool) || inventory.InventoryStorage[tool] <= 0)
                        continue;

                    var targetBuilding = buildingManager.buildings
                        .Where(b =>
                            b.building.type != BuildingType.Inventory &&
                            b.building.type != BuildingType.MarketPlace &&
                            b.building.type != BuildingType.Forgery &&
                            (!b.InventoryStorage.ContainsKey(tool) || b.InventoryStorage[tool] == 0))
                        .OrderBy(b => Vector3.Distance(inventory.transform.position, b.transform.position))
                        .FirstOrDefault();

                    if (targetBuilding == null)
                        continue;

                    // Transfert instantané
                    inventory.InventoryStorage[tool] -= 1;
                    if (!targetBuilding.InventoryStorage.ContainsKey(tool))
                        targetBuilding.InventoryStorage[tool] = 0;

                    targetBuilding.InventoryStorage[tool] += 1;
                }
            }

            yield return new WaitForSeconds(2f);
        }
    }
    
    public void OnNewDay()
    {
        targetedInventories.Clear();
    }
}
