using Scripts.Natural_Element;
using ResourcesManagement;
using Scripts;

public class JobWoodCutter : BaseJobBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.Tree;
    protected override ResourceType HarvestedResourceType => ResourceType.Wood;

    protected override int GetResourceYield(NaturalElementInstance instance)
    {
        return instance.naturalElement.woodYield;
    }
}