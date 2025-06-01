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
                return ResourceType.ToolAdamantium;
            default:
                return ResourceType.ToolWood;
        }
    }
    
    public Dictionary<ResourceType, int> GetInputCostsForBuilding(BuildingInstance building)
    {
        Dictionary<ResourceType, int> result = new Dictionary<ResourceType, int>();

        ResourceType toolType = GetToolTypeForBuilding(building);
        var key = Tuple.Create(building.level, toolType);

        Debug.Log($"Recherche des coûts pour la clé: ({key.Item1}, {key.Item2})");

        if (toolCostsDict.TryGetValue(key, out List<ResourceCost> costs))
        {
            foreach (var cost in costs)
            {
                if (result.ContainsKey(cost.Resource))
                    result[cost.Resource] += cost.Amount;
                else
                    result[cost.Resource] = cost.Amount;
            }
        }
        else
        {
            Debug.LogWarning($"Aucun coût trouvé pour la clé: ({building.level}, {toolType})");
        }

        // Debug du résultat
        foreach (var kvp in result)
        {
            Debug.Log($"Ressource: {kvp.Key} => Quantité: {kvp.Value}");
        }
        return result;
    }
    
    public Dictionary<ResourceType, int> GetToolBonuses()
    {
        Dictionary<ResourceType, int> toolBonuses = new Dictionary<ResourceType, int>
        {
            { ResourceType.ToolWood, 2 },
            { ResourceType.ToolStone, 3 },
            { ResourceType.ToolIron, 4 },
            { ResourceType.ToolGold, 5 },
            { ResourceType.ToolDiamond, 6 },
            { ResourceType.ToolAdamantium, 10 }
        };
        return toolBonuses;
    }




}