using System;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using UnityEngine;

[System.Serializable]
public class ResourceCost
{
    public ResourceType Resource;
    public int Amount;
}

[System.Serializable]
public class ToolCost
{
    public ResourceType ToolType;
    public int Level;
    public List<ResourceCost> InputCosts;
}



public class ToolManager : MonoBehaviour
{
    [SerializeField]
    private List<ToolCost> toolCosts = new List<ToolCost>();
    
    private Dictionary<Tuple<int, ResourceType>, List<ResourceCost>> toolCostsDict;
    
    private void Awake()
    {
        // Initialisation du dictionnaire à partir de la liste
        toolCostsDict = toolCosts.ToDictionary(
            tc => Tuple.Create(tc.Level, tc.ToolType),
            tc => tc.InputCosts
        );
    }
    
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
            case 6:
                return ResourceType.ToolAvengers;
            default:
                return ResourceType.ToolWood;
        }
    }
    
    public Dictionary<ResourceType, int> GetInputCostsForBuilding(BuildingInstance building, ResourceType toolType)
    {
        var key = Tuple.Create(building.level, toolType);
        if (toolCostsDict.TryGetValue(key, out var inputCosts))
        {
            return inputCosts.ToDictionary(rc => rc.Resource, rc => rc.Amount);
        }
        return new Dictionary<ResourceType, int>();
    }
}