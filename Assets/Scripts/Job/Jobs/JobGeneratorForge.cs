using System.Collections.Generic;
using Job.JobManager;
using ResourcesManagement;

public class JobGeneratorForge : BaseJobForgeBehaviour, IJobBehaviour
{
    private ToolManager toolManager;
    protected override ResourceType GeneratedResourceType => ResourceType.ToolWood; // Valeur par défaut ou à adapter selon le niveau du bâtiment
    protected override float GenerationInterval => 1f; // 1 seconde
    protected override int GenerationAmount => 1; // 1 ressource par intervalle

    protected override Dictionary<ResourceType, int> InputCosts => new Dictionary<ResourceType, int>
    {
        { ResourceType.Wood, 1 },
        { ResourceType.Stone, 1 }
    };

    private void Start()
    {
        base.Start();
    }

    private void Update()
    {
        // Logique de mise à jour si nécessaire
    }
}
