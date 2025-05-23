using System;
using System.Collections.Generic;
using System.Linq;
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
    public GameObject[] wellsList;
    public GameObject[] wheatFarmsList;

    public int wood;
    public int stone;
    public int berry;

    public void Update()
    {
        
        EventManager.TriggerResourceChanged();
        
        if (Input.GetKeyDown(KeyCode.I))
        {
            printMarketPlace();
            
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

    public int GetResourceCount(ressourceType type)
    {
        if (marketPlace == null || marketPlace.Length == 0 || marketPlace[0] == null)
            return 0;

        var marketPlaceGO = marketPlace[0];
        var buildingInstance = marketPlaceGO.GetComponent<BuildingInstance>();
        if (buildingInstance == null)
            return 0;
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
            wellsList,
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
}