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
        { BuildingType.House, typeof(JobHouse) },
        { BuildingType.MarketPlace, typeof(MarketImporterBehaviour) },
        { BuildingType.Forgery, typeof(JobGeneratorForge) }
        // Ajoute ici d’autres mappings
    };
}