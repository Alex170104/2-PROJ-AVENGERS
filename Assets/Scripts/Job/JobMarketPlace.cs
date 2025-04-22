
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
            .OrderBy(b => Vector3.Distance(transform.position, b.position))
            .FirstOrDefault();
        
        if (inventories != null)
        {
            Debug.Log($"L'inventaire le plus proche est à la position : {inventories.position}");
            
        }

     
    }
    
    public void BringResourcesToBuild()
    {
        
    }
    
    
}