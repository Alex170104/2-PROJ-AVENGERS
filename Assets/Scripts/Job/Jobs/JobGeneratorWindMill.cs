using System.Collections.Generic;
using ResourcesManagement;

public class JobGeneratorWindMill : BaseJobGeneratorBehaviour
{
    protected override ResourceType GeneratedResourceType => ResourceType.Bread;
    protected override float GenerationInterval => 2f;
    protected override int GenerationAmount => 1;

    protected override Dictionary<ResourceType, int> resourceCosts => new()
    {
        { ResourceType.Wheat, 1 }
    };

    protected override Dictionary<int, ExtraProductionRule> ExtraProductions => new()
    {
        {
            2, new ExtraProductionRule
            {
                ResourceToGenerate = ResourceType.BaconCake,
                Amount = 1,
                InputCosts = new Dictionary<ResourceType, int>
                {
                    { ResourceType.Milk, 1 },
                    { ResourceType.Egg, 2 }
                }
            }
        }
    };
}
