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
        Debug.Log("JobCycle démarré pour " + worker.name);
        workerStates[worker] = true;
        
        var toolTypesByLevel = new Dictionary<int, ResourceType[]>
        {
            { 1, new[] { ResourceType.ToolWood } },
            { 2, new[] { ResourceType.ToolStone } },
            { 3, new[] { ResourceType.ToolIron } },
            { 4, new[] { ResourceType.ToolGold } },
            { 5, new[] { ResourceType.ToolDiamond } },
            { 6, new[] { ResourceType.ToolAdamantium } }
        };
        
        if (priorityWorkersCount < MaxPriorityWorkers)
        {
            var productionBuildings = buildingManager.buildings
                .Where(b => b != market &&
                            b.building.type != BuildingType.House &&
                            b.building.type != BuildingType.MarketPlace &&
                            b.building.type != BuildingType.Inventory &&
                            b.building.type != BuildingType.Forgery &&
                            b.InventoryStorage
                                .Where(kvp => toolTypesByLevel.ContainsKey(b.level) && toolTypesByLevel[b.level].Contains(kvp.Key))
                                .Sum(kvp => kvp.Value) < b.assignedWorkers.Count)
                .OrderBy(b => Vector3.Distance(worker.transform.position, b.transform.position))
                .ToList();

            foreach (var targetBuilding in productionBuildings)
            {
                int buildingLevel = targetBuilding.level;
                if (toolTypesByLevel.TryGetValue(buildingLevel, out var validToolTypes))
                {
                    var toolsInStock = market.InventoryStorage
                        .Where(kvp => validToolTypes.Contains(kvp.Key) && kvp.Value > 0)
                        .ToList();

                    if (toolsInStock.Count > 0)
                    {
                        var selectedTool = toolsInStock.First();

                        // Prend l'outil correspondant
                        market.InventoryStorage[selectedTool.Key]--;
                        worker.resourceStorage[selectedTool.Key] = 1;

                        // Va vers le bâtiment
                        worker.target = targetBuilding.positions[0];
                        worker.isArrived = false;

                        priorityWorkersCount++; // Incrémente le compteur

                        worker.OnArrivalAction = (w) =>
                        {
                            w.OnArrivalAction = null;

                            // Dépose l'outil
                            targetBuilding.InventoryStorage[selectedTool.Key] += w.resourceStorage[selectedTool.Key];
                            w.resourceStorage[selectedTool.Key] = 0;

                            workerStates[w] = false;
                            priorityWorkersCount--; // Décrémente le compteur

                            // Restart job cycle
                            HandleJob(w);
                        };

                        yield return null;
                        yield break;
                    }
                }
            }
        }

        // Cherche un inventaire qui a des ressources
        var inventories = buildingManager.buildings
            .Where(b => b != market &&
                        b.building.type == BuildingType.Inventory &&
                        b.InventoryStorage.Any(r => r.Value > 0) &&
                          !targetedInventories.Contains(b))
            .OrderBy(b => Vector3.Distance(worker.transform.position, b.transform.position))
            .ToList();

        if (inventories.Count == 0)
        {
            Debug.Log("Aucun inventaire avec des ressources.");
            workerStates[worker] = false;
            yield break;
        }

        var targetInventory = inventories.First();
        targetedInventories.Add(targetInventory);

        // Va vers l'inventaire
        worker.target = targetInventory.positions[0];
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
            
            targetedInventories.Remove(targetInventory);

            // Aller vers le MarketPlace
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

                workerStates[w2] = false;

                // Restart job cycle
                HandleJob(w2);
            };
        };

        yield return null;
    }
}
