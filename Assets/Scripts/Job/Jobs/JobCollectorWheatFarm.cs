using ResourcesManagement;
using Scripts;
using Scripts.Natural_Element;

public class JobCollectorWheatFarm : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.WheatField;
    protected override ResourceType HarvestedResourceType => ResourceType.Wheat;

    protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
    {
        return instance.naturalElement.wheatYield;
    }
}