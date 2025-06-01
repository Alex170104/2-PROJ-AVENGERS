using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class JobCollectorWoodCutter : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.Tree;
    protected override ResourceType HarvestedResourceType => ResourceType.Wood;

    
    protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
    {
        var building = worker?.assignedBuilding;
        int bonus = 0;
        int multiplier = 1;

        // Ordre de puissance des outils (du moins bon au meilleur)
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

        if (building != null && building.building.type == BuildingType.WoodCutter)
        {
            bonus = building.ResourcesPerSecond;

            // Cherche le meilleur outil dispo dans l'inventaire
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
        return (instance.naturalElement.woodYield + bonus) * multiplier;
    }
}