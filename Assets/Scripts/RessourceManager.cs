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
        EventManager.TriggerResourceChanged();
    }

    public int GetResourceCount(ressourceType type)
    {
        if (marketPlace == null || marketPlace.Length == 0 || marketPlace[0] == null)
            return 0;

        var marketPlaceGO = marketPlace[0];
        var buildingInstance = marketPlaceGO.GetComponent<BuildingInstance>();
        if (buildingInstance == null)
            return 0;


        Debug.Log(buildingInstance.InventoryStorage.ContainsKey(ResourceType.Wood) ? buildingInstance.InventoryStorage[ResourceType.Wood] : 0);
        switch (type)
        {
            case ressourceType.Wood:
                return buildingInstance.InventoryStorage.ContainsKey(ResourceType.Wood) ? buildingInstance.InventoryStorage[ResourceType.Wood] : 0;
            case ressourceType.Stone:
                return buildingInstance.InventoryStorage.ContainsKey(ResourceType.Stone) ? buildingInstance.InventoryStorage[ResourceType.Stone] : 0;
            case ressourceType.Berry:
                return buildingInstance.InventoryStorage.ContainsKey(ResourceType.Berry) ? buildingInstance.InventoryStorage[ResourceType.Berry] : 0;
            case ressourceType.Iron:
                return buildingInstance.InventoryStorage.ContainsKey(ResourceType.Iron) ? buildingInstance.InventoryStorage[ResourceType.Iron] : 0;
            case ressourceType.Food:
                return buildingInstance.InventoryStorage.ContainsKey(ResourceType.Food) ? buildingInstance.InventoryStorage[ResourceType.Food] : 0;
            default:
                return 0;
        }
    }
}