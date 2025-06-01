using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class JobGeneratorCowPen : BaseJobGeneratorBehaviour
{
    private BuildingInstance buildingInstance;

    public override void Start()
    {
        base.Start();
        buildingInstance = GetComponent<BuildingInstance>();
    }

    protected override ResourceType GeneratedResourceType => ResourceType.Milk;
    protected override float GenerationInterval => 2f;

    protected override int GenerationAmount
    {
        get
        {
            int baseAmount = 1;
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

            if (buildingInstance != null && buildingInstance.building.type == BuildingType.CowPen)
            {
                for (int i = toolOrder.Count - 1; i >= 0; i--)
                {
                    var tool = toolOrder[i];
                    if (buildingInstance.InventoryStorage.ContainsKey(tool) && buildingInstance.InventoryStorage[tool] > 0)
                    {
                        multiplier = toolMultipliers[tool];
                        break;
                    }
                }
            }

            return baseAmount * multiplier;
        }
    }

    protected override Dictionary<ResourceType, int> resourceCosts => new()
    {
        { ResourceType.Wheat, 1 }
    };
}