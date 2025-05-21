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
        protected abstract ResourceType GeneratedResourceType { get; }
        protected abstract float GenerationInterval { get; } // ex: 1f pour 1 ressource/sec
        protected abstract int GenerationAmount { get; } // ex: 1
        protected virtual Dictionary<ResourceType, int> InputCosts => new();

        protected BuildingManager buildingManager;
        private ToolManager toolManager;
        private List<WorkerInstance> activeWorkers = new();
        private bool productionStarted = false;
        private BuildingInstance marketplace;

        public virtual void Start()
        {
            buildingManager = FindObjectOfType<BuildingManager>();
            toolManager = FindObjectOfType<ToolManager>();
            marketplace = buildingManager.buildings
                .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
        }

        public void HandleJob(WorkerInstance worker)
        {
            if (worker == null || activeWorkers.Contains(worker)) return;

            activeWorkers.Add(worker);
            
            var resourceType = GeneratedResourceType;
            Dictionary<ResourceType, int> inputCosts = new();

            if (worker.assignedBuilding.building.type == BuildingType.Forgery)
            {
                resourceType = toolManager.GetToolTypeForBuilding(worker.assignedBuilding);
                inputCosts = toolManager.GetInputCostsForBuilding(worker.assignedBuilding, resourceType);
            }

            // Démarrer la production passive si ce n'est pas encore fait
            if (!productionStarted)
            {
                productionStarted = true;
                StartCoroutine(ProductionLoop(worker, resourceType));
            }

            // Lancer la coroutine de surveillance/dépôt
            StartCoroutine(WorkerMonitor(worker, resourceType));
        }

        private IEnumerator ProductionLoop(WorkerInstance worker, ResourceType resourceType)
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
                    worker.assignedBuilding.InventoryStorage[resourceType] += GenerationAmount;
                    continue;
                }

                // Vérifie si la marketplace a assez de ressources
                bool hasAll = InputCosts.All(entry =>
                    marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

                if (!hasAll)
                {
                    Debug.Log("Pas assez de ressources dans le marketplace pour produire !");
                    continue;
                }

                // Déduire les ressources d’entrée
                foreach (var entry in InputCosts)
                {
                    marketplace.InventoryStorage[entry.Key] -= entry.Value;
                }

                // Produire
                worker.assignedBuilding.InventoryStorage[resourceType] += GenerationAmount;
            }
        }


        private IEnumerator WorkerMonitor(WorkerInstance worker, ResourceType resourceType)
        {
            // Le worker doit d'abord aller au bâtiment pour activer la prod (déjà fait via HandleJob)
            if (!worker.isArrived)
            {
                worker.target = transform;
                worker.OnArrivalAction = (w) =>
                {
                    w.OnArrivalAction = null;
                    StartCoroutine(WorkerMonitor(w, resourceType));
                };
                yield break;
            }

            while (true)
            {
                // Attendre qu’il y ait des ressources à déposer
                yield return new WaitUntil(() => worker.assignedBuilding.InventoryStorage[resourceType] > 0);

                int toTransfer = worker.assignedBuilding.InventoryStorage[resourceType];
                worker.assignedBuilding.InventoryStorage[resourceType] = 0;
                worker.resourceStorage[resourceType] += toTransfer;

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
                worker.target = inventory.transform;
                worker.isArrived = false;

                worker.OnArrivalAction = (w) =>
                {
                    w.OnArrivalAction = null;
                    inventory.InventoryStorage[resourceType] += w.resourceStorage[resourceType];
                    w.resourceStorage[resourceType] = 0;

                    // Revenir au bâtiment
                    w.target = transform;
                    w.isArrived = false;
                    w.OnArrivalAction = (w2) =>
                    {
                        w2.OnArrivalAction = null;
                        StartCoroutine(WorkerMonitor(w2, resourceType)); // Restart propre
                    };
                };

                yield break; // Fin de la boucle actuelle
            }
        }
    }
}

