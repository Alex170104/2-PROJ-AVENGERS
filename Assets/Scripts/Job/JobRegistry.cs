using System;
using System.Collections.Generic;
using Scripts.PRODUCTION_Buildings;

public static class JobRegistry
{
    public static readonly Dictionary<BuildingType, Type> JobBehavioursByType = new()
    {
        { BuildingType.WoodCutter, typeof(JobWoodCutter) },
        // { BuildingType.Miner, typeof(JobMiner) },
        // Ajoute ici d’autres mappings
    };
}