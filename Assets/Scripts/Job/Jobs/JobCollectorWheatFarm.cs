using ResourcesManagement;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class JobCollectorWheatFarm : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.Wheat;
    protected override ResourceType HarvestedResourceType => ResourceType.Wheat;

    protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
    {
        var building = worker?.assignedBuilding;
        int bonus = 0;
        if (building != null && building.building.type == BuildingType.WheatFarm)
            bonus = building.ResourcesPerSecond;
        Debug.Log(instance.naturalElement.wheatYield + " + " + bonus);
        return instance.naturalElement.wheatYield + bonus ;
    }
}