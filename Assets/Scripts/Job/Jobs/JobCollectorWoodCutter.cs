using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class JobCollectorWoodCutter : BaseJobCollectorBehaviour
{
    protected override NaturalElementType TargetResourceType => NaturalElementType.Tree;
    protected override ResourceType HarvestedResourceType => ResourceType.Wood;

    protected override int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker)
    {
        var building = worker?.assignedBuilding;
        int bonus = 0;
        if (building != null && building.building.type == BuildingType.WoodCutter)
            bonus = building.ResourcesPerSecond;
        Debug.Log(instance.naturalElement.woodYield + " + " + bonus);
        return instance.naturalElement.woodYield + bonus ;
    }
}
