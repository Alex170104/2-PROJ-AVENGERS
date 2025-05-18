using System;
using System.Collections.Generic;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

[Serializable]
public class ResourceEntry
{
    public string resourceType;
    public int amount;
}

[Serializable]
public class ToolEntry
{
    public string toolType;
    public int amount;
}

[Serializable]
public class BuildingSaveData
{
    public BuildingType buildingType;
    public Vector3 position;
    public int level;
    public int currentXP;
    public int xpToNextLevel;
    public int currentPopulation;
    public int maxPopulation;
    public bool isUnderConstruction;
    public bool isActive;
    public List<ResourceEntry> inventoryStorage = new List<ResourceEntry>();
    public List<ToolEntry> toolStorage = new List<ToolEntry>();
    // Ajoute d'autres champs si besoin
}

[Serializable]
public class BuildingsSaveWrapper
{
    public List<BuildingSaveData> buildings = new List<BuildingSaveData>();
}