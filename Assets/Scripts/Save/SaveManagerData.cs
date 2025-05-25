using System;
using System.Collections.Generic;
using Scripts;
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

[Serializable]
public class AdvancementSaveData
{
    public bool isFirstBridgeBuild;
    public bool isSecondBridgeBuild;
    public bool isFirstIlsandDiscoverd;
    public bool isSecondIslandDiscovered;
}

[Serializable]

public class WorkerSaveData
{
    public string workerName;
    public string workerType;
    public Vector3 position;
    public int health;
    public int hunger;
    public int thirst;
    public int happiness;
    public int birthDay;
    public int birthHour;
    public int speed;
    public int capacityResource;
    public int maxCapacityResource;
    public float stayDuration;
    public bool isBusy;
    public bool isTransporter;
    public bool isWorker;
    public string assignedBuildingId;
    public string assignedHouseId;
    public string jobId;
    public WorkerState state;
    public Vector3 targetPosition;
    public Dictionary<string, int> resourceStorage = new Dictionary<string, int>();
    // Ajoute d'autres champs si besoin
}

[Serializable]
public class WorkersSaveWrapper
{
    public List<WorkerSaveData> workers = new List<WorkerSaveData>();
}