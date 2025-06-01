using System.Collections.Generic;
using ResourcesManagement;

public class JobGeneratorForge : BaseJobGeneratorBehaviour
{
    protected override ResourceType GeneratedResourceType => ResourceType.ToolWood;
    protected override float GenerationInterval => 300f;
    protected override int GenerationAmount => 1;

    protected override Dictionary<ResourceType, int> resourceCosts => new()
    {
        { ResourceType.Wood, 100 },
    };

    protected override Dictionary<int, ExtraProductionRule> ExtraProductions => new()
    {
        {
            2, new ExtraProductionRule
            {
                ResourceToGenerate = ResourceType.ToolStone,
                Amount = 1,
                InputCosts = new Dictionary<ResourceType, int>
                {
                    { ResourceType.Wood, 30 },
                    { ResourceType.Stone, 70 }
                }
            }
        },
        {
            3, new ExtraProductionRule
            {
                ResourceToGenerate = ResourceType.ToolIron,
                Amount = 1,
                InputCosts = new Dictionary<ResourceType, int>
                {
                    { ResourceType.Wood, 30 },
                    { ResourceType.Stone, 70 }
                }
            }
        },
        {
            4, new ExtraProductionRule
            {
                ResourceToGenerate = ResourceType.ToolGold,
                Amount = 1,
                InputCosts = new Dictionary<ResourceType, int>
                {
                    { ResourceType.Wood, 30 },
                    { ResourceType.Gold, 70 }
                }
            }
        },
        {
            5, new ExtraProductionRule
            {
                ResourceToGenerate = ResourceType.ToolDiamond,
                Amount = 1,
                InputCosts = new Dictionary<ResourceType, int>
                {
                    { ResourceType.Wood, 30 },
                    { ResourceType.Diamond, 70 }
                }
            }
        },
        {
            6, new ExtraProductionRule
            {
                ResourceToGenerate = ResourceType.ToolAdamantium,
                Amount = 1,
                InputCosts = new Dictionary<ResourceType, int>
                {
                    { ResourceType.Wood, 30 },
                    { ResourceType.Stone, 100 },
                    { ResourceType.Iron, 100 },
                    { ResourceType.Gold, 100 },
                    { ResourceType.Diamond, 100 },
                }
            }
        }
    };
    
}