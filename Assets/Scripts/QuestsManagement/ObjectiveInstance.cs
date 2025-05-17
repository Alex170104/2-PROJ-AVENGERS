using System;
using System.Collections.Generic;
using Scripts;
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
    
    // Afin de créer un nouvelle objectif il suffit de créer la fonction correspondante tout en bas (attention à bien les ranger)
    // Ensuite ajouter la fonction dans le dictionnaire de validationMethods dans la fonction Awake
    // et enfin ajouter le type d'objectif dans l'enum ObjectiveType
    // et dans le scriptableObject Objective
    // Et voilà

    private void Awake()
    {

        isCompleted = false;
        progress = 0;
        validationMethods = new Dictionary<ObjectiveType, Func<bool>>
        {
        { ObjectiveType.BuildHouses, CheckHouseBuildings },
        { ObjectiveType.BuildBerryFarms, CheckBerryFarms },
        { ObjectiveType.BuildWoodCuters, CheckWoodCutter },
        { ObjectiveType.buildingMP, CheckBuildingMarketPlace },
        { ObjectiveType.buildingWoodCutters, CheckBuildingWoodCutters },
        { ObjectiveType.buildingInventorys, CheckBuildingInventorys },
        { ObjectiveType.buildingHouses, CheckBuildingHouses },
        { ObjectiveType.buildingStoneQuarry, CheckBuildingStoneQuarry },
        { ObjectiveType.buildingBerryFarms, CheckBuildingBerryFarms },
        { ObjectiveType.buildingFisheries, CheckBuildingFisheries },
        { ObjectiveType.buildingForge, CheckBuildingForge },
        { ObjectiveType.buildingWell, CheckBuildingWell }

           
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

        // Vérifie si l'objectif est déjà complété
        if (isCompleted) return true;

        // Vérifie si la méthode de validation existe pour le type d'objectif
        if (validationMethods.TryGetValue(objectiveType, out var validationMethod))
        {
            isCompleted = validationMethod.Invoke();
        }

        return isCompleted;
    }
    


    private bool CheckHouseBuildings()
    {
        if (ressourceManager.housesList.Length >= target)
        { isCompleted = true; }
        return isCompleted;
    }

    private bool CheckBerryFarms()
    {
        progress = ressourceManager.berryFarmsList.Length;


        if (progress >= target)
        {
            isCompleted = true;
        }
        return isCompleted;
    }

    private bool CheckWoodCutter()
    {
		progress = ressourceManager.woodCuttersList.Length;
        if ( progress >= target)
        {
            isCompleted = true;
        }
        return isCompleted;
    }



private bool CheckBuildingMarketPlace()
{
	
    if (ressourceManager.marketPlace.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingWoodCutters()
{
    if (ressourceManager.woodCuttersList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingInventorys()
{
    if (ressourceManager.inventoriesList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingHouses()
{
    if (ressourceManager.housesList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingStoneQuarry()
{
    if (ressourceManager.stoneQuarriesList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingBerryFarms()
{
    if (ressourceManager.berryFarmsList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingFisheries()
{
    if (ressourceManager.fisheriesList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingForge()
{
    if (ressourceManager.forgesList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingWell()
{
    if (ressourceManager.windMillsList.Length >= target)
    {
        isCompleted = true;
    }
    return isCompleted;
}

private bool CheckBuildingMineralQuarry()
{
    if (ressourceManager.MineralQuarry.Length >= target)
    {
        isCompleted = true;
    }

    return isCompleted;
}




}