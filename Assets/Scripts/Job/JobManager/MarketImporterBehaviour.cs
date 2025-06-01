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
    private const int MaxPriorityWorkers = 2;

    public override void Start()
    {
        base.Start();
        market = GetComponent<BuildingInstance>();
    }
    
protected override IEnumerator JobCycle(WorkerInstance worker)
{
    workerStates[worker] = true;
    try
    {
        // var toolTypesByLevel = new Dictionary<int, ResourceType[]>
        // {
        //     { 1, new[] { ResourceType.ToolWood } },
        //     { 2, new[] { ResourceType.ToolStone } },
        //     { 3, new[] { ResourceType.ToolIron } },
        //     { 4, new[] { ResourceType.ToolGold } },
        //     { 5, new[] { ResourceType.ToolDiamond } },
        //     { 6, new[] { ResourceType.ToolAdamantium } }
        // };

        while (true)
        {
            if (worker.isDead || worker.state != WorkerState.Working)
                yield break;

            // // --- Gestion des outils prioritaires (inchangé) ---
            // if (priorityWorkersCount < MaxPriorityWorkers)
            // {
            //     var productionBuildings = buildingManager.buildings
            //         .Where(b => b != market &&
            //                     b.building.type != BuildingType.House &&
            //                     b.building.type != BuildingType.MarketPlace &&
            //                     b.building.type != BuildingType.Inventory &&
            //                     b.building.type != BuildingType.Forgery &&
            //                     b.InventoryStorage
            //                         .Where(kvp =>
            //                             toolTypesByLevel.ContainsKey(b.level) &&
            //                             toolTypesByLevel[b.level].Contains(kvp.Key))
            //                         .Sum(kvp => kvp.Value) < b.assignedWorkers.Count)
            //         .OrderBy(b => Vector3.Distance(worker.transform.position, b.transform.position))
            //         .ToList();
            //
            //     foreach (var targetBuilding in productionBuildings)
            //     {
            //         int buildingLevel = targetBuilding.level;
            //         if (toolTypesByLevel.TryGetValue(buildingLevel, out var validToolTypes))
            //         {
            //             var toolsInStock = market.InventoryStorage
            //                 .Where(kvp => validToolTypes.Contains(kvp.Key) && kvp.Value > 0)
            //                 .ToList();
            //
            //             if (toolsInStock.Count > 0)
            //             {
            //                 var selectedTool = toolsInStock.First();
            //
            //                 market.InventoryStorage[selectedTool.Key]--;
            //                 worker.resourceStorage[selectedTool.Key] = 1;
            //
            //                 worker.target = targetBuilding.positions[0];
            //                 worker.isArrived = false;
            //
            //                 priorityWorkersCount++;
            //
            //                 bool finished = false;
            //                 worker.OnArrivalAction = (w) =>
            //                 {
            //                     w.OnArrivalAction = null;
            //                     targetBuilding.InventoryStorage[selectedTool.Key] += w.resourceStorage[selectedTool.Key];
            //                     w.resourceStorage[selectedTool.Key] = 0;
            //
            //                     priorityWorkersCount--;
            //                     finished = true;
            //                 };
            //
            //                 // Attendre l'arrivée et le dépôt
            //                 while (!finished && worker.state == WorkerState.Working && !worker.isDead)
            //                     yield return null;
            //
            //                 continue;
            //             }
            //         }
            //     }
            // }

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
}
