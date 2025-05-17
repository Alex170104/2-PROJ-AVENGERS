using Scripts.Natural_Element;
using ResourcesManagement;
using Scripts;

public class JobCollectorStoneQuarry : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.Rock;
    protected override ResourceType HarvestedResourceType => ResourceType.Stone;

    protected override int GetResourceYield(NaturalElementInstance instance)
    {
        return instance.naturalElement.stoneYield;
    }
}