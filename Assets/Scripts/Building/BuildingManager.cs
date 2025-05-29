using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.Population;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
    


    
public class BuildingManager : MonoBehaviour
{
    private MapManager mapManager;
    public List<BuildingInstance> buildings = new List<BuildingInstance>();
    private BuildingInstance inventoryBuildingInstance;
    private Building building;
    private PopulationManager populationManager;
    private infoTiles infoTiles;
    
    private Worker.WorkerManager workerManager;
    public List<Building> allBuildings; // À remplir dans l'inspecteur ou dynamiquement
    
    public gestionPopUpLevelUP popUpLevelUpManager; // à assigner dans l’inspecteur
    private void Start()
    {
        populationManager = GetComponent<PopulationManager>();
        popUpLevelUpManager.ClosePopUp();
    }
    
    public void AddBuilding(BuildingInstance buildingInstance)
    {
        buildings.Add(buildingInstance);
    }
    
    public void TakeResources(BuildingInstance instance)
    {
        foreach (var b in buildings)
        {
            // Collecter les clés à modifier
            var keysToModify = new List<ResourceType>(b.InventoryStorage.Keys);

            foreach (var resourceKey in keysToModify)
            {
                int resourceValue = b.InventoryStorage[resourceKey];
                if (resourceValue > 0)
                {
                    b.InventoryStorage[resourceKey] -= resourceValue;
                    instance.InventoryStorage[resourceKey] += resourceValue;
                }
            }
        }
    }
    
    public void DestroyBuilding(BuildingInstance buildingInstance)
    {
        if (buildingInstance == null)
        {
            Debug.LogError("Aucun batiment fourni pour la destruction !");
            return;
        }
            
        buildings.Remove(buildingInstance);
        ResetTile(buildingInstance);
    }

    public void ReplaceBuilding(BuildingInstance buildingInstance)
    {
        if (buildingInstance == null)
        {
            Debug.LogError("Aucun bâtiment fourni pour le remplacement !");
            return;
        }

        StartCoroutine(HandleBuildingReplacement(buildingInstance));
    }

    private IEnumerator HandleBuildingReplacement(BuildingInstance buildingInstance)
    {
        Preview preview = GetComponent<Preview>();
        preview.SetPreviewSprite(buildingInstance.building.screenBuilding);
        preview.ShowPreview();

        while (!Input.GetMouseButtonDown(0)) // Attendre un clic gauche
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            preview.transform.position = mousePosition;

            yield return null; // Attendre la prochaine frame
        }

        Vector3 finalPosition = preview.transform.position;
        buildingInstance.transform.position = finalPosition;

        preview.ShowPreview(); // Désactiver la prévisualisation
    }
    
    public void ResetTile(BuildingInstance buildingInstance)
    {
        foreach (var pos in buildingInstance.positions)
        {
            var surface = GameObject.Find("Surface")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceTop = GameObject.Find("SurfaceTop")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceBelow = GameObject.Find("SurfaceBelow")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var surfaceTop2 = GameObject.Find("SurfaceTop2")?.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            
            if (surface != null) surface.SetTile(pos, null);
            if (surfaceTop != null) surfaceTop.SetTile(pos, null);
            if (surfaceBelow != null) surfaceBelow.SetTile(pos, null);
            if (surfaceTop2 != null) surfaceTop2.SetTile(pos, null);
        }
    }
    
    public void AddXP(BuildingInstance buildingInstance, int amount)
    {
        buildingInstance.currentXP += amount;
    }

    public void LvlUpCheck(BuildingInstance buildingInstance)
    {
        BuildingInstance marketPlace = buildings.FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);
        if (CanLevelUp(buildingInstance, marketPlace))
        {
            LevelUp(buildingInstance, marketPlace);
        }
        else
        {
            if (popUpLevelUpManager != null)
            {
                popUpLevelUpManager.OpenPopUp();
                StartCoroutine(ClosePopUpAfterDelay());
            }

            else
            {
                Debug.LogWarning("Aucune instance de gestionPopUpLevelUP assignée !");
            }
        }
    }

    private IEnumerator ClosePopUpAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        if (popUpLevelUpManager != null)
            popUpLevelUpManager.ClosePopUp();
    }
    public void ClosePopUp()
    {
        if (popUpLevelUpManager != null)
        {
            popUpLevelUpManager.ClosePopUp();
        }
    }
    
    public bool CanLevelUp(BuildingInstance buildingInstance, BuildingInstance marketPlace)
    {
        Debug.Log("Vérification de niveau supérieur");
        bool hasRequiredResources = buildingInstance.ResourcesRequiredForUpgrade.All(req =>
            marketPlace.InventoryStorage.ContainsKey(req.Key) && marketPlace.InventoryStorage[req.Key] >= req.Value);
        
        return buildingInstance.currentXP >= buildingInstance.xpToNextLevel && hasRequiredResources;
    }
    
    private void LevelUp(BuildingInstance buildingInstance, BuildingInstance marketPlace)
    {
        Debug.Log("Niveau supérieur !");
        buildingInstance.level++;
        buildingInstance.currentXP -= buildingInstance.xpToNextLevel;
        
        buildingInstance.xpToNextLevel = Mathf.RoundToInt(buildingInstance.xpToNextLevel * 5);
        // Retirer les ressources requises du MarketPlace
        foreach (var req in buildingInstance.ResourcesRequiredForUpgrade)
        {
            if (marketPlace.InventoryStorage.ContainsKey(req.Key))
            {
                marketPlace.InventoryStorage[req.Key] -= req.Value;
            }
        }
        buildingInstance.ResourcesPerSecond *= 2;
        buildingInstance.maxPopulation += 1;
    }

    

    public Building GetBuildingByType(BuildingType type)
    {
     
        foreach (var building in allBuildings)
        {
            if (building.type == type)
                
                return building;
        }
        return null;
    }
}