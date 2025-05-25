using System;
using System.Collections.Generic;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class ObjectiveInstance : MonoBehaviour
{
    [Header("Objective Settings")]
    public ObjectiveType objectiveType;
    public bool isCompleted;
    public int progress;
    public int target;

    private RessourceManager ressourceManager;
    private Dictionary<ObjectiveType, Func<bool>> validationMethods;

    private void Awake()
    {
        isCompleted = false;
        progress = 0;

        validationMethods = new Dictionary<ObjectiveType, Func<bool>>
        {
            { ObjectiveType.buildingMP, CheckBuildingMarketPlace },
            { ObjectiveType.buildingWoodCutters, CheckWoodCutter },
            { ObjectiveType.buildingInventorys, CheckBuildingInventorys },
            { ObjectiveType.buildingHouses, CheckBuildingHouses },
            { ObjectiveType.buildingStoneQuarry, CheckBuildingStoneQuarry },
            { ObjectiveType.buildingBerryFarms, CheckBuildingBerryFarms },
            { ObjectiveType.buildingFisheries, CheckBuildingFisheries },
            { ObjectiveType.buildingForge, CheckBuildingForge },
            { ObjectiveType.buildingWell, CheckBuildingWell },
            { ObjectiveType.buildingMineralQuarry, CheckBuildingMineralQuarry },
            { ObjectiveType.getRessourceIron, CheckGetRessourceIron },
            { ObjectiveType.levelUpWC, CheckLevelUpWC },
            {ObjectiveType.getRessourceWood, CheckGetRessourceWood },
            {ObjectiveType.getRessourceStone, CheckGetRessourceStone },
            {ObjectiveType.getRessourceBerry, CheckGetRessourceBerry },
            {ObjectiveType.getRessourceWater, CheckGetRessourceWater },
            {ObjectiveType.buildRoad, CheckRoad },
            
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
            Debug.LogError("RessourceManager non initialisé. Impossible de vérifier l'achèvement de l'objectif.");
            return false;
        }

        if (isCompleted) return true;

        if (validationMethods.TryGetValue(objectiveType, out var validationMethod))
        {
            isCompleted = validationMethod.Invoke();
        }

        return isCompleted;
    }

    private bool CheckWoodCutter()
    {
        progress = ressourceManager.woodCuttersList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingStoneQuarry()
    {
        progress = ressourceManager.stoneQuarriesList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingFisheries()
    {
        progress = ressourceManager.fisheriesList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingForge()
    {
        progress = ressourceManager.forgesList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingWell()
    {
        progress = ressourceManager.windMillsList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingMarketPlace()
    {
        progress = ressourceManager.marketPlace.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingInventorys()
    {
        progress = ressourceManager.inventoriesList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingHouses()
    {
        progress = ressourceManager.housesList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingBerryFarms()
    {
        progress = ressourceManager.berryFarmsList.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckBuildingMineralQuarry()
    {
        progress = ressourceManager.MineralQuarry.Length;
        return (isCompleted = progress >= target);
    }

    private bool CheckGetRessourceIron()
    {
        //progress = ressourceManager.GetResourceCount(ressourceType.Iron);
        return (isCompleted = progress >= target);
    }

    private bool CheckLevelUpWC()
    {
        //progress = ressourceManager.GetLevelUpCount(BuildingType.WoodCutter);
        return (isCompleted = progress >= target);
    }
    
    private bool CheckGetRessourceWood()
    {
        progress = ressourceManager.GetResourceCount(ressourceType.Wood);
        return (isCompleted = progress >= target);
    }
    private bool CheckGetRessourceStone()
    {
        progress = ressourceManager.GetResourceCount(ressourceType.Stone);
        return (isCompleted = progress >= target);
    }
    private bool CheckGetRessourceBerry()
    {
        progress = ressourceManager.GetResourceCount(ressourceType.Berry);
        return (isCompleted = progress >= target);
    }
    private bool CheckGetRessourceWater()
    {
        progress = ressourceManager.GetResourceCount(ressourceType.water);
        return (isCompleted = progress >= target);
    }

    private bool CheckRoad()
    {
        progress = ressourceManager.pathsList.Length;
        return (isCompleted = progress >= target);
    }
}