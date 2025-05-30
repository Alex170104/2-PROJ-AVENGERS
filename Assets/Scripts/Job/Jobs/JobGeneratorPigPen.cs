using System.Collections.Generic;
using ResourcesManagement;

namespace Job.Jobs
{
    public class JobGeneratorPigPen : BaseJobGeneratorBehaviour
    {
        protected override ResourceType GeneratedResourceType => ResourceType.Baccon;
        protected override float GenerationInterval => 2f;
        protected override int GenerationAmount => 1;
        protected override Dictionary<ResourceType, int> breadCosts => new()
        {
            { ResourceType.Wheat, 1 } // Consomme 1 unité de blé
        };
    }
}