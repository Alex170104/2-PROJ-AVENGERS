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
    protected abstract float GenerationInterval { get; }
    protected abstract int GenerationAmount { get; }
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
        Debug.Log("[JobGenerator] Start() appelé. Marketplace trouvée : " + (marketplace != null));
    }

    public void HandleJob(WorkerInstance worker)
    {
        if (worker == null)
        {
            Debug.LogWarning("[JobGenerator] HandleJob appelé avec worker null");
            return;
        }
        if (activeWorkers.Contains(worker))
        {
            Debug.Log("[JobGenerator] Worker déjà actif : " + worker.name);
            return;
        }

        activeWorkers.Add(worker);
        Debug.Log("[JobGenerator] Worker ajouté à activeWorkers : " + worker.name);

        var gameTime = WorkerManager.Instance?.gameTimeManager;
        if (gameTime == null)
        {
            Debug.LogWarning("[JobGenerator] gameTimeManager null");
            workerStates[worker] = false;
            return;
        }
        if (gameTime.hours < gameTime.dayBegin || gameTime.hours >= gameTime.dayEnd)
        {
            Debug.Log("[JobGenerator] Pas l'heure de travail pour " + worker.name);
            workerStates[worker] = false;
            return;
        }

        if (!workerStates.ContainsKey(worker))
        {
            workerStates[worker] = false;
        }

        if (workerStates[worker])
        {
            Debug.Log("[JobGenerator] workerStates déjà true pour " + worker.name);
            return;
        }

        if (!productionStarted)
        {
            productionStarted = true;
            Debug.Log("[JobGenerator] Lancement de ProductionLoop pour " + worker.name);
            StartCoroutine(ProductionLoop(worker));
        }

        Debug.Log("[JobGenerator] Lancement de JobCycle pour " + worker.name);
        StartCoroutine(JobCycle(worker));
    }

    private IEnumerator ProductionLoop(WorkerInstance worker)
    {
        Debug.Log("[JobGenerator] ProductionLoop démarrée pour " + worker.name);
        while (true)
        {
            var gameTime = WorkerManager.Instance?.gameTimeManager;
            if (gameTime != null)
            {
                while (gameTime.hours < gameTime.dayBegin || gameTime.hours >= gameTime.dayEnd)
                {
                    Debug.Log("[JobGenerator] Worker " + worker.name + " attend le début de la journée");
                    yield return new WaitForSeconds(1f);
                    gameTime = WorkerManager.Instance?.gameTimeManager;
                }
            }

            Debug.Log("[JobGenerator] Attente intervalle de génération (" + GenerationInterval + "s) pour " + worker.name);
            yield return new WaitForSeconds(GenerationInterval);

            if (marketplace == null)
            {
                marketplace = buildingManager.buildings
                    .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
                Debug.LogWarning("[JobGenerator] Marketplace recherchée à nouveau : " + (marketplace != null));
                if (marketplace == null)
                {
                    Debug.LogWarning("[JobGenerator] Toujours pas de marketplace !");
                    continue;
                }
            }

            if (resourceCosts.Count == 0)
            {
                Debug.Log("[JobGenerator] Production libre (pas de coût) pour " + worker.name);
                worker.assignedBuilding.InventoryStorage[GeneratedResourceType] += GenerationAmount;
                buildingManager.AddXP(worker.assignedBuilding, 1);
                continue;
            }

            bool hasAll = resourceCosts.All(entry =>
                marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

            if (!hasAll)
            {
                Debug.Log("[JobGenerator] Pas assez de ressources dans le marketplace pour produire " + GeneratedResourceType + " pour " + worker.name);
                continue;
            }

            foreach (var entry in resourceCosts)
            {
                Debug.Log("[JobGenerator] Consommation de " + entry.Value + " " + entry.Key + " pour " + worker.name);
                marketplace.InventoryStorage[entry.Key] -= entry.Value;
            }

            Debug.Log("[JobGenerator] Production de " + GenerationAmount + " " + GeneratedResourceType + " pour " + worker.name);
            worker.assignedBuilding.InventoryStorage[GeneratedResourceType] += GenerationAmount;
            buildingManager.AddXP(worker.assignedBuilding, 1);

            int level = worker.assignedBuilding.level;
            if (ExtraProductions.TryGetValue(level, out var extraProd))
            {
                bool canProduceExtra = extraProd.InputCosts.All(entry =>
                    marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

                if (canProduceExtra)
                {
                    foreach (var entry in extraProd.InputCosts)
                    {
                        Debug.Log("[JobGenerator] Consommation bonus de " + entry.Value + " " + entry.Key + " pour " + worker.name);
                        marketplace.InventoryStorage[entry.Key] -= entry.Value;
                    }

                    if (!worker.assignedBuilding.InventoryStorage.ContainsKey(extraProd.ResourceToGenerate))
                        worker.assignedBuilding.InventoryStorage[extraProd.ResourceToGenerate] = 0;

                    worker.assignedBuilding.InventoryStorage[extraProd.ResourceToGenerate] += extraProd.Amount;

                    Debug.Log("[JobGenerator] 🎉 Ressource bonus produite : " + extraProd.ResourceToGenerate + " pour " + worker.name);
                }
                else
                {
                    Debug.Log("[JobGenerator] Pas assez de ressources pour la production bonus pour " + worker.name);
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
        Debug.Log("[JobGenerator] JobCycle démarrée pour " + worker.name);

        workerStates[worker] = true;
        yield return new WaitForSeconds(worker.stayDuration);

        Debug.Log("[JobGenerator] Envoi du worker " + worker.name + " à son bâtiment");
        worker.target = worker.assignedBuilding.positions[0];
        worker.isArrived = false;

        worker.OnArrivalAction = (w) =>
        {
            Debug.Log("[JobGenerator] Worker " + w.name + " arrivé à son bâtiment, lancement de WorkerMonitor");
            w.OnArrivalAction = null;
            StartCoroutine(WorkerMonitor(w));
        };
        yield return null;
    }

    private IEnumerator WorkerMonitor(WorkerInstance worker)
    {
        Debug.Log("[JobGenerator] WorkerMonitor démarré pour " + worker.name);

        if (WorkerManager.Instance != null && WorkerManager.Instance.gameTimeManager != null)
        {
            int hour = WorkerManager.Instance.gameTimeManager.hours;
            int workStart = WorkerManager.Instance.gameTimeManager.dayBegin;
            int workEnd = WorkerManager.Instance.gameTimeManager.dayEnd;
            if (hour < workStart || hour >= workEnd)
            {
                Debug.Log("[JobGenerator] Worker " + worker.name + " hors horaires de travail");
                workerStates[worker] = false;
                yield break;
            }
        }

        yield return new WaitForSeconds(worker.stayDuration);

        if (worker.assignedBuilding.InventoryStorage.Any(kv => kv.Value > 0))
        {
            Debug.Log("[JobGenerator] Le bâtiment de " + worker.name + " contient encore des ressources, arrêt du cycle");
            workerStates[worker] = false;
            yield break;
        }

        bool isForge = worker.assignedBuilding.building.type == BuildingType.Forgery;

        foreach (var kvp in worker.assignedBuilding.InventoryStorage.ToList())
        {
            if (!isForge && IsTool(kvp.Key))
            {
                Debug.Log("[JobGenerator] Outil ignoré pour " + worker.name + " : " + kvp.Key);
                continue;
            }

            if (kvp.Value > 0)
            {
                Debug.Log("[JobGenerator] Transfert de " + kvp.Value + " " + kvp.Key + " du bâtiment vers le worker " + worker.name);
                worker.assignedBuilding.InventoryStorage[kvp.Key] -= kvp.Value;
                if (!worker.resourceStorage.ContainsKey(kvp.Key))
                    worker.resourceStorage[kvp.Key] = 0;
                worker.resourceStorage[kvp.Key] += kvp.Value;
            }
        }

        BuildingInstance inventory = buildingManager.buildings
            .Where(b => b.building.type == BuildingType.Inventory)
            .OrderBy(b => Vector3.Distance(worker.transform.position, b.transform.position))
            .FirstOrDefault();

        if (inventory == null)
        {
            Debug.LogWarning("[JobGenerator] Aucun bâtiment d'inventaire trouvé, le worker " + worker.name + " reste à son bâtiment.");
            inventory = worker.assignedBuilding;
        }
        else
        {
            Debug.Log("[JobGenerator] Inventaire trouvé pour " + worker.name + " : " + inventory.name);
        }

        worker.target = inventory.positions[0];
        worker.isArrived = false;
        worker.OnArrivalAction = (w) =>
        {
            Debug.Log("[JobGenerator] Worker " + w.name + " arrivé à l'inventaire, dépôt des ressources");
            w.OnArrivalAction = null;
            foreach (var res in w.resourceStorage.Keys.ToList())
            {
                Debug.Log("[JobGenerator] Dépôt de " + w.resourceStorage[res] + " " + res + " dans l'inventaire");
                if (!inventory.InventoryStorage.ContainsKey(res))
                    inventory.InventoryStorage[res] = 0;
                inventory.InventoryStorage[res] += w.resourceStorage[res];
                w.resourceStorage[res] = 0;
            }

            Debug.Log("[JobGenerator] Retour du worker " + w.name + " à son bâtiment d'origine");
            w.target = w.assignedBuilding.transform.position;
            w.isArrived = false;
            w.OnArrivalAction = (w2) =>
            {
                Debug.Log("[JobGenerator] Worker " + w2.name + " revenu à son bâtiment, relance du job");
                workerStates[w] = false;

                var gameTime = WorkerManager.Instance?.gameTimeManager;
                if (gameTime != null && gameTime.hours >= gameTime.dayBegin && gameTime.hours < gameTime.dayEnd)
                {
                    HandleJob(w2);
                }
            };
        };
    }
}