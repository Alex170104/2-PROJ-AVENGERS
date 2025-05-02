using System.Collections;
using System.Linq;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class BuildBuilding : MonoBehaviour
{
    private BuildingManager buildingManager;
    private JobMarketPlace jobMarketPlace;

    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
        jobMarketPlace = FindObjectOfType<JobMarketPlace>();
    }

    public void CompleteBuildingConstruction(BuildingInstance instance)
    {
        var marketPlace = buildingManager.buildings
            .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);

        if (marketPlace != null)
        {
            if (HasEnoughResources(instance, marketPlace)) // Vérifie si les ressources sont suffisantes
            {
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
            if (!marketPlace.inventoryStorage.ContainsKey(resource.Key) || 
                marketPlace.inventoryStorage[resource.Key] < resource.Value)
            {
                return false;
            }
        }
        return true;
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