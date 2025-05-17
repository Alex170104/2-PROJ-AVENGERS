using Scripts.Natural_Element;
using ResourcesManagement;
using Scripts;

public class JobCollectorBerryFarm : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.BerryBush;
    protected override ResourceType HarvestedResourceType => ResourceType.Berry;

    protected override int GetResourceYield(NaturalElementInstance instance)
    {
        return instance.naturalElement.berryYield;
    }
}