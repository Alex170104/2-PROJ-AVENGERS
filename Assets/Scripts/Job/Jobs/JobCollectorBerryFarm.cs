using Scripts.Natural_Element;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;

public class JobCollectorBerryFarm : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.BerryBush;
    protected override ResourceType HarvestedResourceType => ResourceType.Berry;

    protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
    {
        var building = worker?.assignedBuilding;
        int bonus = 0;
        if (building != null && building.building.type == BuildingType.WoodCutter)
            bonus = building.ResourcesPerSecond;
        return instance.naturalElement.berryYield + bonus ;
    }
}