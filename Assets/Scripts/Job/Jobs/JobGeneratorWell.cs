using ResourcesManagement;

public class JobGeneratorWell : BaseJobGeneratorBehaviour
{
    protected override ResourceType GeneratedResourceType => ResourceType.Water;
    protected override float GenerationInterval => 1f;
    protected override int GenerationAmount => 1;
}