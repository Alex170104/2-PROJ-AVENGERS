using System;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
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
    public GameObject[] wellList;
    public GameObject[] pathsList;
    public GameObject[] wheatFarmsList;
    
    public AnimalsManager animalsManager;
    private int lastCowPenCount = 0;
    private int lastHenHouseCount = 0;
    private int lastPigPenCount = 0;
    
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            giveRessource();
        }
        
        EventManager.TriggerResourceChanged();
        summonAnimals();
        InventoryToMP();
        TeleportAllResourcesToMarketPlace();
        DistributeToolsToBuildings();
        if (Input.GetKeyDown(KeyCode.G))
        {
            giveRessource();
        }
    }

    public void InventoryToMP()
    {
        // Transfert automatique de tous les inventaires vers le MarketPlace
        if (marketPlace != null && marketPlace.Length > 0 && marketPlace[0] != null)
        {
            var marketInstance = marketPlace[0].GetComponent<BuildingInstance>();
            if (inventoriesList != null)
            {
                foreach (var inventoryGO in inventoriesList)
                {
                    if (inventoryGO == null) continue;
                    var inventoryInstance = inventoryGO.GetComponent<BuildingInstance>();
                    if (inventoryInstance == null) continue;

                    foreach (var kvp in inventoryInstance.InventoryStorage.ToList())
                    {
                        if (kvp.Value > 0)
                        {
                            if (!marketInstance.InventoryStorage.ContainsKey(kvp.Key))
                                marketInstance.InventoryStorage[kvp.Key] = 0;
                            marketInstance.InventoryStorage[kvp.Key] += kvp.Value;
                            inventoryInstance.InventoryStorage[kvp.Key] = 0;
                        }
                    }
                }
            }
        }
    }
    

    public void giveRessource()
    {
        if (marketPlace == null || marketPlace.Length == 0 || marketPlace[0] == null)
            return;

        var marketInstance = marketPlace[0].GetComponent<BuildingInstance>();
        if (marketInstance == null)
            return;

        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            marketInstance.InventoryStorage[type] += 1000;
        }
    }

    public void summonAnimals()
    {
        addCowToCowPen();
        addChickenToHenHouse();
        addPigToPigpen();
    }
    
    public void addCowToCowPen()
    {
        if (cowPensList != null && animalsManager != null)
        {
            if (cowPensList.Length > lastCowPenCount)
            {
                for (int i = lastCowPenCount; i < cowPensList.Length; i++)
                {
                    var house = cowPensList[i];
                    if (house != null)
                    {
                        Vector3 pos = house.transform.position;
                        for (int j = 0; j < 3; j++)
                        {
                            Vector2 offset = UnityEngine.Random.insideUnitCircle * 2f;
                            animalsManager.SpawnAnimalByIndexAtPosition(1, pos + (Vector3)offset); // 0 = vache
                        }
                    }
                }
                lastCowPenCount = cowPensList.Length;
            }
        }
    }
    
    public void addChickenToHenHouse()
    {
        if (henHousesList != null && animalsManager != null)
        {
            if (henHousesList.Length > lastHenHouseCount)
            {
                for (int i = lastHenHouseCount; i < henHousesList.Length; i++)
                {
                    var house = henHousesList[i];
                    if (house != null)
                    {
                        Vector3 pos = house.transform.position;
                        for (int j = 0; j < 3; j++)
                        {
                     
                            Vector2 offset = UnityEngine.Random.insideUnitCircle * 2f;
                            animalsManager.SpawnAnimalByIndexAtPosition(0, pos + (Vector3)offset); // 0 = vache
                        }
                    }
                }
                lastHenHouseCount = henHousesList.Length;
            }
        }
    }
    public void addPigToPigpen()
    {
        if (pigPensList != null && animalsManager != null)
        {
            if (pigPensList.Length > lastPigPenCount)
            {
                for (int i = lastPigPenCount; i < pigPensList.Length; i++)
                {
                    var house = pigPensList[i];
                    if (house != null)
                    {
                        Vector3 pos = house.transform.position;
                        for (int j = 0; j < 3; j++)
                        {
      
                            Vector2 offset = UnityEngine.Random.insideUnitCircle * 2f;
                            animalsManager.SpawnAnimalByIndexAtPosition(2, pos + (Vector3)offset);
                        }
                    }
                }
                lastPigPenCount = pigPensList.Length;
            }
        }
    }
    
    public int GetResourceCount(ResourceType type)
    {
        if (marketPlace == null || marketPlace.Length == 0 || marketPlace[0] == null)
            return 0;

        var marketPlaceGO = marketPlace[0];
        var buildingInstance = marketPlaceGO.GetComponent<BuildingInstance>();
        if (buildingInstance == null)
            return 0;

        // Conversion automatique si les enums ont les mêmes noms
        if (Enum.TryParse(type.ToString(), out ResourceType resourceType))
        {
            return buildingInstance.InventoryStorage.ContainsKey(resourceType) ? buildingInstance.InventoryStorage[resourceType] : 0;
        }
        return 0;
    }
    
    public bool HasEnoughLevelUpBuildings(BuildingType buildingType, int lvlToGo, int target)
    {
        int count = 0;
        List<GameObject[]> allBuildingLists = new List<GameObject[]>
        {
            marketPlace, woodCuttersList, stoneQuarriesList, inventoriesList, housesList,
            berryFarmsList, fisheriesList, forgesList, MineralQuarry, windMillsList,
            henHousesList, cowPensList, pigPensList, laddersList, wellList, pathsList
        };

        foreach (var buildingArray in allBuildingLists)
        {
            if (buildingArray == null) continue;
            foreach (var go in buildingArray)
            {
                if (go == null) continue;
                var instance = go.GetComponent<BuildingInstance>();
                if (instance == null || instance.building == null) continue;
                if (instance.building.type == buildingType && instance.level >= lvlToGo)
                {
                    count++;
                    if (count >= target)
                        return true;
                }
            }
        }
        return false;
    }
    
    
    public void TeleportAllResourcesToMarketPlace()
    {
        if (marketPlace == null || marketPlace.Length == 0 || marketPlace[0] == null)
            return;

        var marketInstance = marketPlace[0].GetComponent<BuildingInstance>();
        if (marketInstance == null)
            return;

        // Toutes les listes de bâtiments à traiter
        List<GameObject[]> allBuildingLists = new List<GameObject[]>
        {
            forgesList,
            windMillsList, henHousesList, cowPensList, pigPensList, wellList
        };

        foreach (var buildingArray in allBuildingLists)
        {
            if (buildingArray == null) continue;
            foreach (var buildingGO in buildingArray)
            {
                if (buildingGO == null) continue;
                var building = buildingGO.GetComponent<BuildingInstance>();
                if (building == null) continue;
                // Ignore MarketPlace et Inventaire
                if (building.building.type == BuildingType.MarketPlace || building.building.type == BuildingType.Inventory)
                    continue;

                foreach (var kvp in building.InventoryStorage.ToList())
                {
                    if (kvp.Value > 0)
                    {
                        if (!marketInstance.InventoryStorage.ContainsKey(kvp.Key))
                            marketInstance.InventoryStorage[kvp.Key] = 0;
                        marketInstance.InventoryStorage[kvp.Key] += kvp.Value;
                        building.InventoryStorage[kvp.Key] = 0;
                    }
                }
            }
        }
    }
    

public void DistributeToolsToBuildings()
{
    if (marketPlace == null || marketPlace.Length == 0 || marketPlace[0] == null)
        return;

    var marketInstance = marketPlace[0].GetComponent<BuildingInstance>();
    if (marketInstance == null)
        return;

    ResourceType[] toolTypes = {
        ResourceType.ToolWood,
        ResourceType.ToolStone,
        ResourceType.ToolIron,
        ResourceType.ToolGold,
        ResourceType.ToolDiamond,
        ResourceType.ToolAdamantium
    };

    List<GameObject[]> allBuildingLists = new List<GameObject[]>
    {
        woodCuttersList, stoneQuarriesList, berryFarmsList, MineralQuarry,
        windMillsList, henHousesList, cowPensList, pigPensList, wellList, wheatFarmsList
    };

    foreach (var tool in toolTypes)
    {
        while (marketInstance.InventoryStorage.ContainsKey(tool) && marketInstance.InventoryStorage[tool] > 0)
        {
            bool distributed = false;
            foreach (var buildingArray in allBuildingLists)
            {
                if (buildingArray == null) continue;
                foreach (var buildingGO in buildingArray)
                {
                    if (buildingGO == null) continue;
                    var building = buildingGO.GetComponent<BuildingInstance>();
                    if (building == null) continue;
                    if (building.building.type == BuildingType.Inventory ||
                        building.building.type == BuildingType.MarketPlace ||
                        building.building.type == BuildingType.Forgery)
                        continue;

                    if (!building.InventoryStorage.ContainsKey(tool) || building.InventoryStorage[tool] == 0)
                    {
                        marketInstance.InventoryStorage[tool] -= 1;
                        if (!building.InventoryStorage.ContainsKey(tool))
                            building.InventoryStorage[tool] = 0;
                        building.InventoryStorage[tool] += 1;
                        distributed = true;
                        break;
                    }
                }
                if (distributed) break;
            }
            if (!distributed) break;
        }
    }
}
    
}