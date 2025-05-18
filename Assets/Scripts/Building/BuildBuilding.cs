using System.Collections;
using System.Linq;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class BuildBuilding : MonoBehaviour
{
    private BuildingManager buildingManager;
    private JobMarketPlace jobTransfertMarketPlace;

    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
        jobTransfertMarketPlace = FindObjectOfType<JobMarketPlace>();
    }

    public void CompleteBuildingConstruction(BuildingInstance instance)
    {
        Debug.Log("test" + instance.isUnderConstruction);
        var marketPlace = buildingManager.buildings
            .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);

        if (marketPlace != null)
        {
            if (HasEnoughResources(instance, marketPlace) && HasFreeWorkers(marketPlace)) // Vérifie si les ressources sont suffisantes && qu'il y a un worker disponible 
            {
                Debug.Log("test2" + instance.isUnderConstruction);
                instance.isUnderConstruction = true;
            }
            else
            {
                Debug.LogError("Pas assez de ressources pour construire ce bâtiment !");
            }
        }
    }
    
    private bool HasEnoughResources(BuildingInstance instance, BuildingInstance marketPlace)
    {
        foreach (var resource in instance.ResourcesRequiredForConstruction)
        {
            if (!marketPlace.InventoryStorage.ContainsKey(resource.Key) || 
                marketPlace.InventoryStorage[resource.Key] < resource.Value)
            {
                return false;
            }
        }
        return true;
    }

    private bool HasFreeWorkers(BuildingInstance marketPlace)
    {
        foreach (var worker in marketPlace.assignedWorkers)
        {
            if (worker.isWorker && !worker.isBusy)
            {
                return true;
            }
        }
        return false;
    }
    
    // private void UpdateBuildingSprite(BuildingInstance instance)
    // {
    //     if (instance.isUnderConstruction)
    //     {
    //         instance.GetComponent<SpriteRenderer>().sprite = instance.building.constructionSprite;
    //     }
    //     else
    //     {
    //         instance.GetComponent<SpriteRenderer>().sprite = instance.building.finalSprite;
    //     }
    // }
}