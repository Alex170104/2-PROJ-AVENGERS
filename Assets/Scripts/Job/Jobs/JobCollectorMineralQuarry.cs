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
        protected override NaturalElementType TargetResourceType => GetNaturalElementTypeForLevel();

        protected override ResourceType HarvestedResourceType => GetResourceTypeForLevel();


        protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
        {
            var building = worker?.assignedBuilding;
            int bonus = 0;
            int multiplier = 1;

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

                switch (building.level)
                {
                    case 1: return (instance.naturalElement.ironYield + bonus) * multiplier;
                    case 2: return (instance.naturalElement.goldYield + bonus) * multiplier;
                    case 3: return (instance.naturalElement.diamondYield + bonus) * multiplier;
                    default: return 0;
                }
            }
            return 0;
        }

        private BuildingInstance workerBuilding;

        public override void Start()
        {
            base.Start();
            // On suppose que tous les workers de cette job sont assignés au même bâtiment
            workerBuilding = FindObjectsOfType<WorkerInstance>().FirstOrDefault(w => w.assignedBuilding != null)?.assignedBuilding;
        }
        
        private NaturalElementType GetNaturalElementTypeForLevel()
        {
            if (workerBuilding == null)
            {
                Debug.LogWarning("No worker building assigned, defaulting to Iron.");
                return NaturalElementType.Iron;
            }

            switch (workerBuilding.level)
            {
                case 1: return NaturalElementType.Iron;
                case 2: return NaturalElementType.Gold;
                case 3: return NaturalElementType.Diamond;
                default: return NaturalElementType.Iron;
            }
        }

        private ResourceType GetResourceTypeForLevel()
        {
            if (workerBuilding == null)
            {
                Debug.LogWarning("No worker building assigned, defaulting to Iron.");
                return ResourceType.Iron;
            }

            switch (workerBuilding.level)
            {
                case 1: return ResourceType.Iron;
                case 2: return ResourceType.Gold;
                case 3: return ResourceType.Diamond;
                default: return ResourceType.Iron;
            }
        }
    }
}





