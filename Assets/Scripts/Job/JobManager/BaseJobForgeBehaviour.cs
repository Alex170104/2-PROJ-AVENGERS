using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Job.JobManager
{
    public abstract class BaseJobForgeBehaviour : MonoBehaviour, IJobBehaviour
    {
        protected abstract float GenerationInterval { get; }
        protected abstract int GenerationAmount { get; }

        protected BuildingManager buildingManager;
        private ToolManager toolManager;
        private List<WorkerInstance> activeWorkers = new();
        private bool productionStarted = false;
        private BuildingInstance marketplace;
        private ResourceType ResourceType;
        private Dictionary<ResourceType, int> InputCosts = new();

        public virtual void Start()
        {
            buildingManager = FindObjectOfType<BuildingManager>();
            toolManager = FindObjectOfType<ToolManager>();
            marketplace = buildingManager.buildings
                .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
            InputCosts = Enum.GetValues(typeof(ResourceType))
                .Cast<ResourceType>()
                .ToDictionary(resourceType => resourceType, resourceType => 0);
        }

        public void HandleJob(WorkerInstance worker)
        {
            if (worker == null || activeWorkers.Contains(worker)) return;

            activeWorkers.Add(worker);
            ResourceType = toolManager.GetToolTypeForBuilding(worker.assignedBuilding);
            InputCosts = toolManager.GetInputCostsForBuilding(worker.assignedBuilding);
            
            Debug.Log($"InputCosts: {string.Join(", ", InputCosts.Select(kv => $"{kv.Key}={kv.Value}"))}");

            // Démarrer la production passive si ce n'est pas encore fait
            if (!productionStarted)
            {
                productionStarted = true;
                StartCoroutine(ProductionLoop(worker));
            }

            // Lancer la coroutine de surveillance/dépôt
            StartCoroutine(WorkerMonitor(worker));
        }

        private IEnumerator ProductionLoop(WorkerInstance worker)
        {
            while (true)
            {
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
                if (InputCosts.Count == 0)
                {
                    Debug.Log("Pas de ressources d'entrée, production libre !");
                    worker.assignedBuilding.InventoryStorage[ResourceType] += GenerationAmount;
                    continue;
                }

                // Vérifie si la marketplace a assez de ressources
                bool hasAll = InputCosts.All(entry =>
                    marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

                Debug.Log("HAS ALL" + hasAll);
                
                if (!hasAll)
                {
                    Debug.Log("Pas assez de ressources dans le marketplace pour produire !");
                    continue;
                }

                // Déduire les ressources d’entrée
                foreach (var entry in InputCosts)
                {
                    Debug.Log($"Ressources restantes AVANT dans le marketplace: {entry.Key} = {marketplace.InventoryStorage[entry.Key]}");
                    marketplace.InventoryStorage[entry.Key] -= entry.Value;
                    Debug.Log($"Ressources restantes APRES dans le marketplace: {entry.Key} = {marketplace.InventoryStorage[entry.Key]}");
                }

                // Produire
                worker.assignedBuilding.InventoryStorage[ResourceType] += GenerationAmount;
                buildingManager.AddXP(worker.assignedBuilding, 5);
                Debug.Log($"Production de {GenerationAmount} de {ResourceType} dans le bâtiment {worker.assignedBuilding.name}");
            }
        }


        private IEnumerator WorkerMonitor(WorkerInstance worker)
        {
            // Le worker doit d'abord aller au bâtiment pour activer la prod (déjà fait via HandleJob)
            if (!worker.isArrived)
            {
                worker.target = transform.position;
                worker.OnArrivalAction = (w) =>
                {
                    w.OnArrivalAction = null;
                    StartCoroutine(WorkerMonitor(w));
                };
                yield break;
            }

            while (true)
            {
                // Attendre qu’il y ait des ressources à déposer
                yield return new WaitUntil(() => worker.assignedBuilding.InventoryStorage[ResourceType] > 0);

                int toTransfer = worker.assignedBuilding.InventoryStorage[ResourceType];
                worker.assignedBuilding.InventoryStorage[ResourceType] = 0;
                worker.resourceStorage[ResourceType] += toTransfer;

                // 🔁 Attendre dynamiquement qu’un inventaire existe
                BuildingInstance inventory = null;
                yield return new WaitUntil(() =>
                {
                    inventory = buildingManager.buildings
                        .FirstOrDefault(b => b.building.type == BuildingType.Inventory);
                    return inventory != null;
                });

                // Aller à l’inventaire
                int workerIndex = activeWorkers.IndexOf(worker);
                yield return new WaitForSeconds(5f * workerIndex);
                worker.target = inventory.positions[0];
                worker.isArrived = false;

                worker.OnArrivalAction = (w) =>
                {
                    w.OnArrivalAction = null;
                    inventory.InventoryStorage[ResourceType] += w.resourceStorage[ResourceType];
                    w.resourceStorage[ResourceType] = 0;

                    // Revenir au bâtiment
                    w.target = transform.position;
                    w.isArrived = false;
                    w.OnArrivalAction = (w2) =>
                    {
                        w2.OnArrivalAction = null;
                        StartCoroutine(WorkerMonitor(w2)); // Restart propre
                    };
                };

                yield break; // Fin de la boucle actuelle
            }
        }
    }
}

