using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using System.Linq;

namespace Job.Jobs
{
    public class JobCollectorMineralQuarry : BaseJobCollectorBehaviour
    {
        // Ces propriétés ne sont plus utilisées directement
        protected override NaturalElementType TargetResourceType => NaturalElementType.Iron;
        protected override ResourceType HarvestedResourceType => ResourceType.Iron;

        public new void HandleJob(WorkerInstance worker)
        {
            // On cherche un seul gisement (peu importe le type) à proximité
            var resources = naturalElementManager.naturalElements
                .Where(e => e != null && e.naturalElement != null && e.transform != null && e.positions != null && e.positions.Count > 0)
                .Where(e =>
                    (e.naturalElement.Type == NaturalElementType.Iron ||
                     e.naturalElement.Type == NaturalElementType.Gold ||
                     e.naturalElement.Type == NaturalElementType.Diamond) &&
                    Vector3.Distance(worker.assignedBuilding.positions[0], e.transform.position) <= 100f)
                .ToList();

            if (resources.Count == 0)
            {
                Debug.LogWarning("Aucune ressource minérale trouvée à proximité.");
                return;
            }

            var target = resources.OrderBy(t => Vector3.Distance(worker.transform.position, t.transform.position)).First();

            StartCoroutine(JobCycle(worker, target));
        }

        // Cette méthode n'est plus utilisée, mais doit rester pour l'abstraite
        protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
        {
            return 0;
        }

        // Calcule le yield de chaque ressource minière pour ce gisement
        protected Dictionary<ResourceType, int> GetAllResourceYields(NaturalElementInstance instance, WorkerInstance worker)
        {
            var building = worker?.assignedBuilding;
            int bonus = 0;
            int multiplier = 1;
            int level = building != null ? building.level : 1;

            var toolOrder = new List<ResourceType>
            {
                ResourceType.ToolWood,
                ResourceType.ToolStone,
                ResourceType.ToolIron,
                ResourceType.ToolGold,
                ResourceType.ToolDiamond,
                ResourceType.ToolAdamantium
            };

            var toolMultipliers = new Dictionary<ResourceType, int>
            {
                { ResourceType.ToolWood, 2 },
                { ResourceType.ToolStone, 3 },
                { ResourceType.ToolIron, 4 },
                { ResourceType.ToolGold, 5 },
                { ResourceType.ToolDiamond, 6 },
                { ResourceType.ToolAdamantium, 10 }
            };

            if (building != null && building.building.type == BuildingType.MineralQuerry)
            {
                bonus = building.ResourcesPerSecond;
                for (int i = toolOrder.Count - 1; i >= 0; i--)
                {
                    var tool = toolOrder[i];
                    if (building.InventoryStorage.ContainsKey(tool) && building.InventoryStorage[tool] > 0)
                    {
                        multiplier = toolMultipliers[tool];
                        break;
                    }
                }
            }

            var yields = new Dictionary<ResourceType, int>();

            // Niveau 1 : fer seulement
            if (level >= 1)
                yields[ResourceType.Iron] = (instance.naturalElement.ironYield + bonus) * multiplier;
            // Niveau 2 : or en plus
            if (level >= 2)
                yields[ResourceType.Gold] = (instance.naturalElement.goldYield + bonus) * multiplier;
            // Niveau 3 : diamant en plus
            if (level >= 3)
                yields[ResourceType.Diamond] = (instance.naturalElement.diamondYield + bonus) * multiplier;

            return yields;
        }
        // Surcharge la coroutine pour récolter plusieurs ressources d'un coup
        protected override System.Collections.IEnumerator HarvestCoroutine(WorkerInstance worker, NaturalElementInstance resource)
        {
            if (Worker.WorkerManager.Instance != null && Worker.WorkerManager.Instance.gameTimeManager != null)
            {
                int hour = Worker.WorkerManager.Instance.gameTimeManager.hours;
                int workStart = Worker.WorkerManager.Instance.gameTimeManager.dayBegin;
                int workEnd = Worker.WorkerManager.Instance.gameTimeManager.dayEnd;
                if (hour < workStart || hour >= workEnd)
                {
                    yield break;
                }
            }

            yield return new WaitForSeconds(worker.stayDuration);

            // Récupère le yield de chaque ressource
            var yields = GetAllResourceYields(resource, worker);

            foreach (var kvp in yields)
            {
                if (!worker.resourceStorage.ContainsKey(kvp.Key))
                    worker.resourceStorage[kvp.Key] = 0;
                worker.resourceStorage[kvp.Key] += kvp.Value;
            }

            // Aller déposer à l’inventaire
            var inventory = buildingManager.buildings
                .FirstOrDefault(b => b.building.type == BuildingType.Inventory) ?? worker.assignedBuilding;

            worker.target = inventory.positions[0];
            worker.isArrived = false;

            worker.OnArrivalAction = (w) =>
            {
                w.OnArrivalAction = null;
                foreach (var resType in new[] { ResourceType.Iron, ResourceType.Gold, ResourceType.Diamond })
                {
                    if (!inventory.InventoryStorage.ContainsKey(resType))
                        inventory.InventoryStorage[resType] = 0;
                    inventory.InventoryStorage[resType] += w.resourceStorage.ContainsKey(resType) ? w.resourceStorage[resType] : 0;
                    w.resourceStorage[resType] = 0;
                }
                buildingManager.AddXP(worker.assignedBuilding, 10000);

                // Relance le job si c’est encore l’heure de travail
                var gameTime = Worker.WorkerManager.Instance?.gameTimeManager;
                if (gameTime != null && gameTime.hours >= gameTime.dayBegin && gameTime.hours < gameTime.dayEnd)
                {
                    HandleJob(w);
                }
            };
        }
    }
}





