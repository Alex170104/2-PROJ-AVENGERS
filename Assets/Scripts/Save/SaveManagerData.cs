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
}

// --- Ajout pour la sauvegarde des quêtes ---


[Serializable]
public class QuestSaveData
{
    public string questName;
    public bool isActive;
    public bool isCompleted;
}

[Serializable]

public class QuestsSaveWrapper
{
    public List<QuestSaveData> allQuests = new List<QuestSaveData>();
    public List<QuestSaveData> completedQuests = new List<QuestSaveData>();
}

[Serializable]
public class BuildingsSaveWrapper
{
    public List<BuildingSaveData> buildings = new List<BuildingSaveData>();
}