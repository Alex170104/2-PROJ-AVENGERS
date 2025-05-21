using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using UnityEngine;

[System.Serializable]
public class ToolCost
{
    public ResourceType ToolType;
    public int Level;
    public Dictionary<ResourceType, int> InputCosts;
}

public class ToolManager : MonoBehaviour
{
    [SerializeField]
    private List<ToolCost> toolCosts = new List<ToolCost>();
    
    public ResourceType GetToolTypeForBuilding(BuildingInstance building)
    {
        switch (building.level)
        {
            case 1:
                return ResourceType.ToolWood;
            case 2:
                return ResourceType.ToolStone;
            case 3:
                return ResourceType.ToolIron;
            case 4:
                return ResourceType.ToolGold;
            case 5:
                return ResourceType.ToolDiamond;
            default:
                return ResourceType.ToolWood;
        }
    }
    
    public Dictionary<ResourceType, int> GetInputCostsForBuilding(BuildingInstance building, ResourceType toolType)
    {
        var toolCost = toolCosts.FirstOrDefault(tc => tc.Level == building.level && tc.ToolType == toolType);
        return toolCost != null ? toolCost.InputCosts : new Dictionary<ResourceType, int>();
    }
}