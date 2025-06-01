using Scripts.Natural_Element;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class JobCollectorStoneQuarry : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.Rock;
    protected override ResourceType HarvestedResourceType => ResourceType.Stone;

    protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
    {
        var building = worker?.assignedBuilding;
        int bonus = 0;
        if (building != null && building.building.type == BuildingType.StoneQuarry)
            bonus = building.ResourcesPerSecond;
        Debug.Log(instance.naturalElement.stoneYield + " + " + bonus);
        return instance.naturalElement.stoneYield + bonus ;
    }
}