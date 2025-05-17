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

        protected override int GetResourceYield(NaturalElementInstance instance)
        {
            if (workerBuilding == null)
            {
                Debug.LogError("Worker building is null!");
                return 0;
            }

            var level = workerBuilding.level;
            switch (level)
            {
                case 1: return instance.naturalElement.ironYield;
                case 2: return instance.naturalElement.goldYield;
                case 3: return instance.naturalElement.diamondYield;
                default: return 0;
            }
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