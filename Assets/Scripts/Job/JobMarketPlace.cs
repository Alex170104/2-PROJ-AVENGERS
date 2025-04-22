
using System;
using System.Linq;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class JobMarketPlace : MonoBehaviour
{
    private BuildingManager buildingManager;

    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
    }
          
    public void CollectResourcesFromInventory()
    {
        var inventories = buildingManager.buildings
            .Where(b => b.building.Type == BuildingType.Inventory)
            .ToList();
     
    }
    
    public void BringResourcesToBuild()
    {
        
    }
    
    
}