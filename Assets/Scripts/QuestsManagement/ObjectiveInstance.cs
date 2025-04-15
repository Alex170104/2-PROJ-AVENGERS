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
            { ObjectiveType.CollectResources, CheckResourceCollection },
            { ObjectiveType.BuildHouses, CheckHouseBuildings },
            { ObjectiveType.ReachPopulation, CheckPopulation },
            { ObjectiveType.BuildBerryFarms, CheckBerryFarms },
            { ObjectiveType.BuildWoodCuters, CheckWoodCutter }
        };
    }

    public void Initialize(RessourceManager ressourceManager)
    {
        this.ressourceManager = ressourceManager; 
    }

    public bool CheckCompletion()
    {
        if (isCompleted) return true;

        if (validationMethods.TryGetValue(objectiveType, out var validationMethod))
        {isCompleted = validationMethod.Invoke(); }
        return isCompleted;
    }

    private bool CheckResourceCollection()
    {
        if (ressourceManager.wood >= target)
        { isCompleted = true; }
        return isCompleted;
    }

    private bool CheckHouseBuildings()
    {
        if (ressourceManager.housesList.Length >= target)
        { isCompleted = true; }
        return isCompleted;
    }

    private bool CheckPopulation()
    {
        int totalPopulation = 0;
        foreach (var house in ressourceManager.housesList)
        {
            var buildingInstance = house.GetComponent<BuildingInstance>();
            totalPopulation += buildingInstance.currentPopulation;
        }

        if (totalPopulation >= target)
        {
            isCompleted = true;
        }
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
        if (ressourceManager.woodCuttersList.Length >= target)
        {
            isCompleted = true;
        }
        return isCompleted;
    }
}