using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class ObjectiveInstance : MonoBehaviour
{
    [Header("Objective Settings")]
    public ObjectiveType objectiveType;
    public BuildingType buildingType;
    public ResourceType ressource;
    public bool isCompleted;
    public int progress;
    public int target;
    public int lvlToGo;

    private RessourceManager ressourceManager;
    private Dictionary<ObjectiveType, Func<bool>> validationMethods;

    private void Awake()
    {
        isCompleted = false;
        progress = 0;

        validationMethods = new Dictionary<ObjectiveType, Func<bool>>
        {
            { ObjectiveType.Build, CheckBuild },
            { ObjectiveType.LevelUp, CheckLevelUp },
            { ObjectiveType.GetRessource, CheckGetRessource }
        };
    }

    public void Initialize(RessourceManager ressourceManager)
    {
        this.ressourceManager = ressourceManager;
    }

    public bool CheckCompletion(RessourceManager ressourceManager)
    {
        this.ressourceManager = ressourceManager;
        if (ressourceManager == null)
        {
            return false;
        }

        if (isCompleted) return true;

        if (validationMethods.TryGetValue(objectiveType, out var validationMethod))
        {
            if (buildingType == BuildingType.FarmBerry)
            {
                Debug.Log("Checking FarmBerry progress");
            }
            isCompleted = validationMethod.Invoke();
        }

        return isCompleted;
    }

        private bool CheckBuild()
    {
        switch (buildingType)
        {
            case BuildingType.MarketPlace:
                Debug.Log("Checking MarketPlace progress");
                progress = ressourceManager.marketPlace.Length;
                break;
            case BuildingType.WoodCutter:
                Debug.Log("Checking WoodCutter progress");
                progress = ressourceManager.woodCuttersList.Length;
                break;
            case BuildingType.StoneQuarry:
                Debug.Log("Checking StoneQuarry progress");
                progress = ressourceManager.stoneQuarriesList.Length;
                break;
            case BuildingType.Inventory:
                Debug.Log("Checking Inventory progress");
                progress = ressourceManager.inventoriesList.Length;
                break;
            case BuildingType.House:
                Debug.Log("Checking House progress");
                progress = ressourceManager.housesList.Length;
                break;
            case BuildingType.FarmBerry:
                Debug.Log("Checking FarmBerry progress");
                progress = ressourceManager.berryFarmsList.Length;
                break;
            case BuildingType.Forgery:
                progress = ressourceManager.forgesList.Length;
                break;
            case BuildingType.MineralQuerry:
                progress = ressourceManager.MineralQuarry.Length;
                break;
            case BuildingType.WindMill:
                progress = ressourceManager.windMillsList.Length;
                break;
            case BuildingType.HenHouse:
                progress = ressourceManager.henHousesList.Length;
                break;
            case BuildingType.CowPen:
                progress = ressourceManager.cowPensList.Length;
                break;
            case BuildingType.PigPen:
                progress = ressourceManager.pigPensList.Length;
                break;
            case BuildingType.Ladder:
                progress = ressourceManager.laddersList.Length;
                break;
            case BuildingType.Well:
                progress = ressourceManager.wellList.Length;
                break;
            case BuildingType.Path:
                progress = ressourceManager.pathsList.Length;
                break;
            default:
                Debug.LogWarning($"Building type {buildingType} not recognized for objective completion check.");
                progress = 0;
                break;
        }
        return (isCompleted = progress >= target);
    }
    

    private bool CheckLevelUp()
    {
        isCompleted = ressourceManager.HasEnoughLevelUpBuildings(buildingType,lvlToGo, target);
        return isCompleted;
    }
    
    private bool CheckGetRessource()
    {
        progress = ressourceManager.GetResourceCount(ressource);
        return (isCompleted = progress >= target);
    }

 
}