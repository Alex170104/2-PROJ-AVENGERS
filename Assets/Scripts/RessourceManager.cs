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
        EventManager.TriggerResourceChanged();

        summonAnimals();
        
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
                            animalsManager.SpawnAnimalByIndexAtPosition(0, pos + (Vector3)offset); // 0 = vache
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
                            animalsManager.SpawnAnimalByIndexAtPosition(1, pos + (Vector3)offset); // 0 = vache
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
    public void printMarketPlace()
    {
        if (marketPlace == null || marketPlace.Length == 0 || marketPlace[0] == null)
        {
            Debug.LogWarning("Aucune MarketPlace trouvée !");
            return;
        }

        var marketPlaceGO = marketPlace[0];
        var instance = marketPlaceGO.GetComponent<BuildingInstance>();
        if (instance == null || instance.building == null)
        {
            Debug.LogWarning("Aucun BuildingInstance ou Building associé !");
            return;
        }
        
        string ressources = string.Join(", ", instance.InventoryStorage.Select(kv => $"{kv.Key}: {kv.Value}"));
        Debug.Log(
            $"MarketPlace : {marketPlaceGO.name}\n" +
            $"- Position : {marketPlaceGO.transform.position}\n" +
            $"- woodStorageMarketPlace : {instance.building.woodStorageMarketPlace}\n" +
            $"- stoneStorageMarketPlace : {instance.building.stoneStorageMarketPlace}\n" +
            $"- berryStorageMarketPlace : {instance.building.berryStorageMarketPlace}\n" +
            $"- Ressources : {ressources}\n"
        );

        instance.RemoveResource(ResourceType.Wood, 10);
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
    
    public void AfficherInfosBatiments()
    {
        List<GameObject[]> allBuildingLists = new List<GameObject[]>
        {
            marketPlace,
            woodCuttersList,
            stoneQuarriesList,
            inventoriesList,
            housesList,
            berryFarmsList,
            fisheriesList,
            forgesList,
            MineralQuarry,
            windMillsList,
            henHousesList,
            cowPensList,
            pigPensList,
            laddersList,
            pathsList,
            wheatFarmsList
        };

        foreach (var buildingArray in allBuildingLists)
        {
            if (buildingArray == null) continue;
            foreach (var go in buildingArray)
            {
                if (go == null) continue;
                var instance = go.GetComponent<BuildingInstance>();
                if (instance == null) continue;

                Debug.Log(
                    $"Bâtiment: {go.name}\n" +
                    $"- Type: {(instance.building != null ? instance.building.type.ToString() : "N/A")}\n" +
                    $"- Position: {go.transform.position}\n" +
                    $"- Niveau: {instance.level}\n" +
                    $"- XP: {instance.currentXP}/{instance.xpToNextLevel}\n" +
                    $"- Population: {instance.currentPopulation}/{instance.maxPopulation}\n" +
                    $"- En construction: {instance.isUnderConstruction}\n" +
                    $"- Actif: {instance.isActive}\n" +
                    $"- Stock ressources: {string.Join(", ", instance.InventoryStorage)}\n" 
             
                );
            }
        }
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
}