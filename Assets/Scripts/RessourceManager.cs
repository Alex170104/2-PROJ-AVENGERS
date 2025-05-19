using System;
using ResourcesManagement;
using Scripts;
using UnityEngine;

public class RessourceManager : MonoBehaviour
{
    public GameObject[] marketPlace;
    public GameObject[] woodCuttersList;
    public GameObject[] stoneQuarriesList;
    public GameObject[] inventoriesList;
    public GameObject[] housesList;
    public GameObject[] berryFarmsList;
    public GameObject[] fisheriesList;
    public GameObject[] forgesList;
    public GameObject[] MineralQuarry;
    public GameObject[] windMillsList;
    public GameObject[] henHousesList;
    public GameObject[] cowPensList;
    public GameObject[] pigPensList;
    public GameObject[] laddersList;
    public GameObject[] pathsList;

    public int wood;
    public int stone;
    public int berry;

    public void Update()
    {
        wood = getTotalWood();
        stone = getTotalStone();
        EventManager.TriggerResourceChanged();
    }

    public int getNbInventory()
    {
        return inventoriesList.Length;
    }

    public int getTotalWood()
    {
        int totalWood = 0;
        return totalWood;
    }

    public int getTotalWoodCutter()
    {
        return woodCuttersList.Length;
    }

    public int getTotalWoodStorage()
    {
        int totalWood = 0;
        foreach (GameObject building in woodCuttersList)
        {
            BuildingInstance buildingInstance = building.GetComponent<BuildingInstance>();
            totalWood += buildingInstance.maxWoodStorage;
        }
        return totalWood;
    }

    public int getTotalStone()
    {
        int totalStone = 0;
        foreach (GameObject building in stoneQuarriesList)
        {
            BuildingInstance buildingInstance = building.GetComponent<BuildingInstance>();
            totalStone += buildingInstance.stoneStorage;
        }
        return totalStone;
    }

    public int getTotalStoneStore()
    {
        int totalStone = 0;
        foreach (GameObject building in stoneQuarriesList)
        {
            BuildingInstance buildingInstance = building.GetComponent<BuildingInstance>();
            totalStone += buildingInstance.maxStoneStorage;
        }
        return totalStone;
    }
}