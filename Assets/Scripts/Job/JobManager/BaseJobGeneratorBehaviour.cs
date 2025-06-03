using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Job.Jobs;
using Scripts;
using ResourcesManagement;
using Scripts.PRODUCTION_Buildings;
using Worker;

public abstract class BaseJobGeneratorBehaviour : MonoBehaviour, IJobBehaviour
{
    protected abstract ResourceType GeneratedResourceType { get; }
    protected abstract float GenerationInterval { get; } // ex: 1f pour 1 ressource/sec
    protected abstract int GenerationAmount { get; } // ex: 1
    protected virtual Dictionary<ResourceType, int> resourceCosts => new();
    protected virtual Dictionary<int, ExtraProductionRule> ExtraProductions => new();
    private Dictionary<WorkerInstance, bool> workerStates = new Dictionary<WorkerInstance, bool>();

    protected BuildingManager buildingManager;
    private List<WorkerInstance> activeWorkers = new();
    private bool productionStarted = false;
    private BuildingInstance marketplace;

    public virtual void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
        marketplace = buildingManager.buildings
            .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
    }

    public void HandleJob(WorkerInstance worker)
    {
        if (worker == null || activeWorkers.Contains(worker)) return;

        activeWorkers.Add(worker);
        
        var gameTime = WorkerManager.Instance?.gameTimeManager;
        if (gameTime == null || gameTime.hours < gameTime.dayBegin || gameTime.hours >= gameTime.dayEnd)
        {
            workerStates[worker] = false;
            return;
        }
        
        if (!workerStates.ContainsKey(worker))
        {
            workerStates[worker] = false;
        }
        
        if (workerStates[worker]) return;

        // Démarrer la production passive si ce n'est pas encore fait
        if (!productionStarted)
        {
            productionStarted = true;
            StartCoroutine(ProductionLoop(worker));
        }

        // Lancer la coroutine de surveillance/dépôt
        StartCoroutine(JobCycle(worker));
    }
    
    // protected virtual void TryExtraProduction(BuildingInstance building, BuildingInstance marketplace)
    // {
    //     // Par défaut : rien
    // }

    private IEnumerator ProductionLoop(WorkerInstance worker)
    {
        while (true)
        {
            // Vérifie l'heure de travail avant chaque production
            var gameTime = WorkerManager.Instance?.gameTimeManager;
            if (gameTime != null)
            {
                while (gameTime.hours < gameTime.dayBegin || gameTime.hours >= gameTime.dayEnd)
                {
                    // Le worker dort, on attend le début de la journée
                    yield return new WaitForSeconds(1f);
                    gameTime = WorkerManager.Instance?.gameTimeManager; // Re-vérifie à chaque tour
                }
            }
            
            yield return new WaitForSeconds(GenerationInterval);

            // Vérifie si une marketplace existe
            if (marketplace == null)
            {
                marketplace = buildingManager.buildings
                    .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
                if (marketplace == null)
                {
                    Debug.LogWarning("Pas de marketplace trouvée !");
                    continue;
                }
            }

            // Si pas de ressources en entrée, produire librement (ex : eau)
            if (resourceCosts.Count == 0)
            {
                worker.assignedBuilding.InventoryStorage[GeneratedResourceType] += GenerationAmount;
                buildingManager.AddXP(worker.assignedBuilding,1);
                continue;
            }

            // Vérifie si la marketplace a assez de ressources
            bool hasAll = resourceCosts.All(entry =>
                marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

            if (!hasAll)
            {
                Debug.Log("Pas assez de ressources dans le marketplace pour produire !");
                continue;
            }

            // Déduire les ressources d’entrée
            foreach (var entry in resourceCosts)
            {
                marketplace.InventoryStorage[entry.Key] -= entry.Value;
            }

            // Produire
            worker.assignedBuilding.InventoryStorage[GeneratedResourceType] += GenerationAmount;
            buildingManager.AddXP(worker.assignedBuilding,1);
            
            // TryExtraProduction(worker.assignedBuilding, marketplace);
            
            // Production supplémentaire en fonction du niveau
            int level = worker.assignedBuilding.level;
            if (ExtraProductions.TryGetValue(level, out var extraProd))
            {
                bool canProduceExtra = extraProd.InputCosts.All(entry =>
                    marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

                if (canProduceExtra)
                {
                    foreach (var entry in extraProd.InputCosts)
                    {
                        marketplace.InventoryStorage[entry.Key] -= entry.Value;
                    }

                    if (!worker.assignedBuilding.InventoryStorage.ContainsKey(extraProd.ResourceToGenerate))
                        worker.assignedBuilding.InventoryStorage[extraProd.ResourceToGenerate] = 0;

                    worker.assignedBuilding.InventoryStorage[extraProd.ResourceToGenerate] += extraProd.Amount;

                    Debug.Log($"🎉 Ressource bonus produite : {extraProd.ResourceToGenerate}");
                }
            }

        }
    }
    private bool IsTool(ResourceType type)
    {
        return type == ResourceType.ToolWood ||
               type == ResourceType.ToolStone ||
               type == ResourceType.ToolIron ||
               type == ResourceType.ToolGold ||
               type == ResourceType.ToolDiamond ||
               type == ResourceType.ToolAdamantium;
    }
    
    protected virtual IEnumerator JobCycle(WorkerInstance worker)
    {
        
        Debug.Log("JobCycle démarrée pour " + worker.name);
        
        workerStates[worker] = true;
        yield return new WaitForSeconds(worker.stayDuration);

        // Aller au resource
        worker.target = worker.assignedBuilding.positions[0];
        worker.isArrived = false;

        worker.OnArrivalAction = (w) =>
        {
            w.OnArrivalAction = null;
            StartCoroutine(WorkerMonitor(w));
        };
        yield return null;
    }

    private IEnumerator WorkerMonitor(WorkerInstance worker)
    {
        if (WorkerManager.Instance != null && WorkerManager.Instance.gameTimeManager != null)
        {
            int hour = WorkerManager.Instance.gameTimeManager.hours;
            int workStart = WorkerManager.Instance.gameTimeManager.dayBegin;
            int workEnd = WorkerManager.Instance.gameTimeManager.dayEnd;
            if (hour < workStart || hour >= workEnd)
            {
                workerStates[worker] = false;
                yield break;
            }
        }
        
        yield return new WaitForSeconds(worker.stayDuration);
        
        if (worker.assignedBuilding.InventoryStorage.Any(kv => kv.Value > 0))
        {
            workerStates[worker] = false;
            yield break;
        }

        // Vérifie si le bâtiment est une forge
        bool isForge = worker.assignedBuilding.building.type == BuildingType.Forgery;

        // 2. Transfert des ressources vers le worker
        foreach (var kvp in worker.assignedBuilding.InventoryStorage.ToList())
        {
            // Si ce n'est pas une forge, on saute les outils
            if (!isForge && IsTool(kvp.Key))
                continue;

            if (kvp.Value > 0)
            {
                worker.assignedBuilding.InventoryStorage[kvp.Key] -= kvp.Value;
                if (!worker.resourceStorage.ContainsKey(kvp.Key))
                    worker.resourceStorage[kvp.Key] = 0;
                worker.resourceStorage[kvp.Key] += kvp.Value;
            }
        }

        BuildingInstance inventory = buildingManager.buildings
        .Where(b => b.building.type == BuildingType.Inventory)
        .OrderBy(b => Vector3.Distance(worker.transform.position, b.transform.position))
        .FirstOrDefault() ?? worker.assignedBuilding;
        
        worker.target = inventory.positions[0];
        worker.isArrived = false;
        worker.OnArrivalAction = (w) =>
        {
            w.OnArrivalAction = null;
            foreach (var res in w.resourceStorage.Keys.ToList())
            {
                if (!inventory.InventoryStorage.ContainsKey(res))
                    inventory.InventoryStorage[res] = 0;
                inventory.InventoryStorage[res] += w.resourceStorage[res];
                w.resourceStorage[res] = 0;
            }
        
            // Retourne au bâtiment d'origine puis relance la surveillance
            w.target = w.assignedBuilding.transform.position;
            w.isArrived = false;
            w.OnArrivalAction = (w2) =>
            {
                workerStates[w] = false;
                
                var gameTime = WorkerManager.Instance?.gameTimeManager;
                if (gameTime != null && gameTime.hours >= gameTime.dayBegin && gameTime.hours < gameTime.dayEnd)
                {
                    HandleJob(w2);
                }
            };
        };
        
        // var inventory = buildingManager.buildings
        //     .FirstOrDefault(b => b.building.type == BuildingType.Inventory) ?? worker.assignedBuilding;

        // worker.target = inventory.positions[0];
        // worker.isArrived = false;
        //
        // worker.OnArrivalAction = (w) =>
        // {
        //     w.OnArrivalAction = null;
        //     inventory.InventoryStorage[HarvestedResourceType] += w.resourceStorage[HarvestedResourceType];
        //     buildingManager.AddXP(worker.assignedBuilding, w.resourceStorage[HarvestedResourceType]);
        //     
        //     // w.resourceStorage[HarvestedResourceType]
        //     w.resourceStorage[HarvestedResourceType] = 0;
        //
        //     workerStates[w] = false;
        //
        //     // Vérifie si c'est encore l'heure de travail avant de relancer le job
        //     var gameTime = Worker.WorkerManager.Instance?.gameTimeManager;
        //     if (gameTime != null && gameTime.hours >= gameTime.dayBegin && gameTime.hours < gameTime.dayEnd)
        //     {
        //         HandleJob(w);
        //     }
        // };
    }
}
