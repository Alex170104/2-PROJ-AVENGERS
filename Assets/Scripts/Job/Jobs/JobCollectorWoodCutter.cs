using System.Collections.Generic;
using Scripts.Natural_Element;
using ResourcesManagement;
using Scripts;

// public class JobCollectorWoodCutter : BaseJobCollectorBehaviour
// {
//     protected override NaturalElementType TargetResourceType => NaturalElementType.Tree;
//     protected override ResourceType HarvestedResourceType => ResourceType.Wood;
//
//     protected override int GetResourceYield(NaturalElementInstance instance)
//     {
//         return instance.naturalElement.woodYield;
//     }
// }

using ResourcesManagement;

public class JobCollectorWoodCutter : BaseJobGeneratorBehaviour
{
    protected override ResourceType GeneratedResourceType => ResourceType.Wood;
    protected override float GenerationInterval => 1f;
    protected override int GenerationAmount => 1;
    protected override Dictionary<ResourceType, int> InputCosts => new()
    {
        { ResourceType.Wood, 2 }
    };
}