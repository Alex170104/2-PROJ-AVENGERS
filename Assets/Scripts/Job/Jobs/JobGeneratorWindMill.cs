using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using UnityEngine;

namespace Job.Jobs
{
    public class JobGeneratorWindMill : BaseJobGeneratorBehaviour
    {
        protected override ResourceType GeneratedResourceType => ResourceType.Bread;
        protected override float GenerationInterval => 2f;
        protected override int GenerationAmount => 1;
        protected override Dictionary<ResourceType, int> breadCosts => new()
        {
            { ResourceType.Wheat, 1 } // Consomme 1 unité de blé
        };
        
        private ResourceType specialProduct = ResourceType.BaconCake; // Ton cake aux lardons
        private Dictionary<ResourceType, int> specialInputCosts = new()
        {
            { ResourceType.Egg, 3},
            { ResourceType.Milk, 1 },
            { ResourceType.Baccon, 3 }
        };

        protected override void TryExtraProduction(BuildingInstance building, BuildingInstance marketplace)
        {
            
            bool hasAllForCake = specialInputCosts.All(entry =>
                marketplace.InventoryStorage.TryGetValue(entry.Key, out var amount) && amount >= entry.Value);

            if (building.level == 2)
            {
                if (!hasAllForCake)
                {
                    foreach (var entry in specialInputCosts)
                    {
                        marketplace.InventoryStorage[entry.Key] -= entry.Value;
                    }

                    building.InventoryStorage[specialProduct] += 1;
                    Debug.Log("🍰 Cake aux lardons produit !");
                }
            }
        }
    }
    
    
}