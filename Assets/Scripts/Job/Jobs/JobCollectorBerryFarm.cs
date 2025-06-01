using System.Collections.Generic;
using Scripts.Natural_Element;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;

public class JobCollectorBerryFarm : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.BerryBush;
    protected override ResourceType HarvestedResourceType => ResourceType.Berry;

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

        if (building != null && building.building.type == BuildingType.FarmBerry)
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
        return (instance.naturalElement.berryYield + bonus) * multiplier;
    }
}
