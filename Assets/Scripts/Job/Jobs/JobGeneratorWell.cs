using ResourcesManagement;
using Scripts;

public class JobGeneratorWell : BaseJobGeneratorBehaviour
{
    BuildingInstance buildingInstance;
    protected override ResourceType GeneratedResourceType => ResourceType.Water;
    protected override float GenerationInterval => 1f;
    protected override int GenerationAmount => buildingInstance.ResourcesPerSecond;
}