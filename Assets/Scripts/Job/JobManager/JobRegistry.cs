using System;
using System.Collections.Generic;
using Job.Jobs;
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
        { BuildingType.WindMill, typeof(JobGeneratorWindMill) },
        { BuildingType.CowPen, typeof(JobGeneratorCowPen) },
        { BuildingType.HenHouse, typeof(JobGeneratorHenHouse) },
        { BuildingType.PigPen, typeof(JobGeneratorPigPen) },
        { BuildingType.MineralQuerry, typeof(JobCollectorMineralQuarry) },
        { BuildingType.WheatFarm, typeof(JobCollectorWheatFarm) },
        { BuildingType.Well, typeof(JobGeneratorWell) }
        
        // Ajoute ici d’autres mappings
    };
}