using ResourcesManagement;
using Scripts;

public class JobGeneratorWell : BaseJobGeneratorBehaviour
{
    private BuildingInstance buildingInstance;

    public override void Start()
    {
        base.Start();
        buildingInstance = GetComponent<BuildingInstance>();
    }

    protected override ResourceType GeneratedResourceType => ResourceType.Water;
    protected override float GenerationInterval => 1f;
    protected override int GenerationAmount => buildingInstance != null ? buildingInstance.ResourcesPerSecond : 1;
}