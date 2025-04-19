
using System;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public class RecoveryResources : MonoBehaviour
{
    private BuildingManager buildingManager;

    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
    }

    private void CollectResourcesFromMarketPlace(BuildingInstance buildingInstance)
    {
        BuildingInstance marketPlace = buildingManager.buildings.Find(b => b.building.Type == BuildingType.Campfire);

        if (marketPlace == null)
        {
            Debug.LogError("Aucun Campfire trouvé pour collecter les ressources !");
            return;
        }

        if (marketPlace.woodStorage >= buildingInstance.requiredWood && marketPlace.stoneStorage >= buildingInstance.requiredStone)
        {
            marketPlace.woodStorage -= buildingInstance.requiredWood;
            marketPlace.stoneStorage -= buildingInstance.requiredStone;

            Debug.Log($"Ressources collectées depuis le Campfire pour {buildingInstance.building.name}.");
        }
        else
        {
            Debug.LogError("Ressources insuffisantes au Campfire !");
        }
    }
}