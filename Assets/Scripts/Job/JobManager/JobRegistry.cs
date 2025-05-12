using System;
using System.Collections.Generic;
using Scripts.PRODUCTION_Buildings;

public static class JobRegistry
{
    public static readonly Dictionary<BuildingType, Type> JobBehavioursByType = new()
    {
        { BuildingType.WoodCutter, typeof(JobWoodCutter) },
        { BuildingType.StoneQuarry, typeof(JobStoneQuarry) },
        { BuildingType.FarmBerry, typeof(JobBerryFarm) },
        { BuildingType.House, typeof(JobHouse) },
        { BuildingType.WaterCollector, typeof(JobWaterCollector) },
        { BuildingType.MarketPlace, typeof(JobMarketPlace) },
        { BuildingType.Forge, typeof(JobForge) }
        // Ajoute ici d’autres mappings
    };
}