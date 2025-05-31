using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Job.Jobs;
using Scripts;
using ResourcesManagement;
using Scripts.PRODUCTION_Buildings;

public abstract class BaseJobGeneratorBehaviour : MonoBehaviour, IJobBehaviour
{
    protected abstract ResourceType GeneratedResourceType { get; }
    protected abstract float GenerationInterval { get; } // ex: 1f pour 1 ressource/sec
    protected abstract int GenerationAmount { get; } // ex: 1
    protected virtual Dictionary<ResourceType, int> breadCosts => new();
    
    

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

        // Démarrer la production passive si ce n'est pas encore fait
        if (!productionStarted)
        {
            productionStarted = true;
            StartCoroutine(ProductionLoop(worker));
        }

        // Lancer la coroutine de surveillance/dépôt
        StartCoroutine(WorkerMonitor(worker));
    }
    
    protected virtual void TryExtraProduction(BuildingInstance building, BuildingInstance marketplace)
    {
        // Par défaut : rien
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
            if (breadCosts.Count == 0)
            {
                worker.assignedBuilding.InventoryStorage[GeneratedResourceType] += GenerationAmount;
                
                continue;
            }

            // Vérifie si la marketplace a assez de ressources
            bool hasAll = breadCosts.All(entry =>
                marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

            if (!hasAll)
            {
                Debug.Log("Pas assez de ressources dans le marketplace pour produire !");
                continue;
            }

            // Déduire les ressources d’entrée
            foreach (var entry in breadCosts)
            {
                marketplace.InventoryStorage[entry.Key] -= entry.Value;
            }

            // Produire
            worker.assignedBuilding.InventoryStorage[GeneratedResourceType] += GenerationAmount;
            buildingManager.AddXP(worker.assignedBuilding,1);
            
            TryExtraProduction(worker.assignedBuilding, marketplace);
        }
    }


    // private IEnumerator WorkerMonitor(WorkerInstance worker)
    // {
    //     // Le worker doit d'abord aller au bâtiment pour activer la prod (déjà fait via HandleJob)
    //     if (!worker.isArrived)
    //     {
    //         worker.target = transform;
    //         worker.OnArrivalAction = (w) =>
    //         {
    //             w.OnArrivalAction = null;
    //             StartCoroutine(WorkerMonitor(w));
    //         };
    //         yield break;
    //     }
    //
    //     while (true)
    //     {
    //         // Attendre qu’il y ait des ressources à déposer
    //         yield return new WaitUntil(() => worker.assignedBuilding.InventoryStorage[GeneratedResourceType] > 0);
    //
    //         int toTransfer = worker.assignedBuilding.InventoryStorage[GeneratedResourceType];
    //         worker.assignedBuilding.InventoryStorage[GeneratedResourceType] = 0;
    //         worker.resourceStorage[GeneratedResourceType] += toTransfer;
    //
    //         // 🔁 Attendre dynamiquement qu’un inventaire existe
    //         BuildingInstance inventory = null;
    //         yield return new WaitUntil(() =>
    //         {
    //             inventory = buildingManager.buildings
    //                 .FirstOrDefault(b => b.building.type == BuildingType.Inventory);
    //             return inventory != null;
    //         });
    //
    //         // Aller à l’inventaire
    //         int workerIndex = activeWorkers.IndexOf(worker);
    //         yield return new WaitForSeconds(5f * workerIndex);
    //         worker.target = inventory.transform;
    //         worker.isArrived = false;
    //
    //         worker.OnArrivalAction = (w) =>
    //         {
    //             w.OnArrivalAction = null;
    //             inventory.InventoryStorage[GeneratedResourceType] += w.resourceStorage[GeneratedResourceType];
    //             w.resourceStorage[GeneratedResourceType] = 0;
    //
    //             // Revenir au bâtiment
    //             w.target = transform;
    //             w.isArrived = false;
    //             w.OnArrivalAction = (w2) =>
    //             {
    //                 w2.OnArrivalAction = null;
    //                 StartCoroutine(WorkerMonitor(w2)); // Restart propre
    //             };
    //         };
    //
    //         yield break; // Fin de la boucle actuelle
    //     }
    // }

    private IEnumerator WorkerMonitor(WorkerInstance worker)
    {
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

        // Liste des ressources à surveiller : produit principal + potentiels bonus
        List<ResourceType> resourcesToCheck = new() { GeneratedResourceType };

        // Ajoute dynamiquement les ressources bonus si l’enfant de la classe les a définies
        if (this is JobGeneratorWindMill)
        {
            resourcesToCheck.Add(ResourceType.Bread); // ou lis dynamiquement depuis un champ si tu préfères
            resourcesToCheck.Add(ResourceType.BaconCake); // ou lis dynamiquement depuis un champ si tu préfères
        }

        // ... (début de la méthode WorkerMonitor)

        while (true)
        {
            // Attente qu'au moins une des ressources soit dispo dans le bâtiment
            yield return new WaitUntil(() =>
                resourcesToCheck.Any(r =>
                    worker.assignedBuilding.InventoryStorage.TryGetValue(r, out int qty) && qty > 0)
                    
            );

            // *** TRANSFERT DU BÂTIMENT VERS LE WORKER ***
            foreach (var res in resourcesToCheck)
            {
                if (worker.assignedBuilding.InventoryStorage.TryGetValue(res, out int amount) && amount > 0)
                {
                    worker.assignedBuilding.InventoryStorage[res] = 0;
                    if (!worker.resourceStorage.ContainsKey(res))
                        worker.resourceStorage[res] = 0;
                    worker.resourceStorage[res] += amount;
                }
            }

            // Attendre qu’un inventaire existe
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

                // Déposer toutes les ressources transportées par le worker dans l'inventaire cible
                foreach (var res in worker.resourceStorage.Keys.ToList())
                {
                    if (worker.resourceStorage[res] > 0)
                    {
                        if (!inventory.InventoryStorage.ContainsKey(res))
                            inventory.InventoryStorage[res] = 0;
                        inventory.InventoryStorage[res] += worker.resourceStorage[res];
                        worker.resourceStorage[res] = 0;
                    }
                }

                // Retour au bâtiment
                w.target = transform.position;
                w.isArrived = false;
                w.OnArrivalAction = (w2) =>
                {
                    w2.OnArrivalAction = null;
                    StartCoroutine(WorkerMonitor(w2)); // Redémarre la boucle
                };
            };

            yield break;
        }
    }
    


}
