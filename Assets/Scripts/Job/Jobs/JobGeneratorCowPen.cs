using System.Collections.Generic;
using ResourcesManagement;
using Scripts;

public class JobGeneratorCowPen : BaseJobGeneratorBehaviour
{
    protected override ResourceType GeneratedResourceType => ResourceType.Milk;
    protected override float GenerationInterval => 2f; // Intervalle de génération
    protected override int GenerationAmount => 1; // Quantité de lait générée
    protected override Dictionary<ResourceType, int> resourceCosts => new()
    {
        { ResourceType.Wheat, 1 } // Consomme 1 unité de blé
    };
}