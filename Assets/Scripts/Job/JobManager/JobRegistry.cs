using System;
using System.Collections.Generic;
using Scripts.PRODUCTION_Buildings;

public static class JobRegistry
{
    public static readonly Dictionary<BuildingType, Type> JobBehavioursByType = new()
    {
        { BuildingType.WoodCutter, typeof(JobCollectorWoodCutter) },
        { BuildingType.StoneQuarry, typeof(JobCollectorStoneQuarry) },
        { BuildingType.FarmBerry, typeof(JobCollectorBerryFarm) },
        { BuildingType.MarketPlace, typeof(MarketImporterBehaviour) },
        { BuildingType.Forgery, typeof(JobGeneratorForge) },
        // { BuildingType.FishingHut, typeof(JobCollectorFishingHut) },
        
        // Ajoute ici d’autres mappings
    };
}