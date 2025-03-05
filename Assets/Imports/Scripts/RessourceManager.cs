using Imports.Scripts;
using UnityEngine;

public class RessourceManager : MonoBehaviour
{

    public GameObject[] woodCutter;
    public GameObject[] stoneQuarry;
    public GameObject[] inventory;
    public GameObject[] house;


    public int getNbInventory()
    {
        return inventory.Length;
    }
    public int getTotalWood()
    {
        
        int totalWood = 0;
        foreach (GameObject building in woodCutter)
        {
            BuildingInstance buildingInstance = building.GetComponent<BuildingInstance>();
            totalWood += buildingInstance.woodStorage;
        }
        return totalWood;
    }

    public int getTotalWoodStorage()
    {
        
        int totalWood = 0;
        foreach (GameObject building in woodCutter)
        {
            BuildingInstance buildingInstance = building.GetComponent<BuildingInstance>();
            totalWood += buildingInstance.maxWoodStorage;
        }

        return totalWood;
    }
    
    public int getTotalStone()
    {
        
        int totalStone = 0;
        foreach (GameObject building in stoneQuarry)
        {
            BuildingInstance buildingInstance = building.GetComponent<BuildingInstance>();
            totalStone += buildingInstance.stoneStorage;
        }
        return totalStone;
    }
    public int getTotalStoneStore()
    {
        
        int totalStone = 0;
        foreach (GameObject building in stoneQuarry)
        {
            BuildingInstance buildingInstance = building.GetComponent<BuildingInstance>();
            totalStone += buildingInstance.maxStoneStorage;
        }
        return totalStone;
    }
    
    

}
