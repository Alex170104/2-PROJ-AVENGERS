using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.Population;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using UnityEngine.Tilemaps;
    
public class BuildingManager : MonoBehaviour
{
    private MapManager mapManager;
    public List<BuildingInstance> buildings = new List<BuildingInstance>();
    private BuildingInstance inventoryBuildingInstance;
    private Building building;
    private PopulationManager populationManager;
    private infoTiles infoTiles;
    private Preview preview;
    public bool isInDeplacementMode = false;
    [NonSerialized] public BuildingInstance deplacementBuildingData;
    private Tilemap surface;
    
    private Worker.WorkerManager workerManager;
    [SerializeField] private buildingPlacement buildingsPlacement;
    public List<Building> allBuildings; // À remplir dans l'inspecteur ou dynamiquement
    
    public gestionPopUpLevelUP popUpLevelUpManager; 
	public gestionPopUpLevelUP popUpBatimentDoublons; // à assigner dans l’inspecteur
    private void Start()
    {
        populationManager = GetComponent<PopulationManager>();
        preview = GameObject.Find("Preview").GetComponent<Preview>();
        surface = GameObject.Find("Surface").GetComponent<Tilemap>();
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
            if (b.building.type == BuildingType.Inventory) continue;
            if (b.building.type == BuildingType.MarketPlace) continue;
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
    
    public void DetectReplaceBuilding(BuildingInstance buildingInstance)
    {
        if (buildingInstance == null)
        {
            Debug.LogError("Aucun bâtiment fourni pour le remplacement !");
            return;
        }
        isInDeplacementMode = true;
        deplacementBuildingData = buildingInstance;
        preview.SetPreviewSprite(buildingInstance.building.screenBuilding);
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

    public void ReplaceBuilding(BuildingInstance buildingInstance, Vector3Int newGridPos)
    {
        if (buildingsPlacement.IsPlacementValid(newGridPos, buildingInstance.building, buildingInstance.positions))
        {
            buildingInstance.transform.position = new Vector3(newGridPos.x, newGridPos.y, buildingInstance.transform.position.z);
            ResetTile(buildingInstance);
            buildingsPlacement.RemoveNaturalElements(newGridPos, buildingInstance.building);
            buildingsPlacement.addTilemap(buildingInstance.building, surface, newGridPos, buildingInstance);
            buildingInstance.positions.Clear();
            for (int i = 0; i < buildingInstance.building.height; i++)
            {
                for (int j = 0; j < buildingInstance.building.width; j++)
                {
                    buildingInstance.positions.Add(newGridPos + Vector3Int.up * i + Vector3Int.right * j);
                }
            }
            isInDeplacementMode = false;
            deplacementBuildingData = null;
            preview.HidePreview();
        }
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
            if (surfaceTop != null) {
                var tile = surfaceTop.GetTile(pos) as Tile;
                if (tile == null || tile.sprite.name != "tree_2")
                {
                    surfaceTop.SetTile(pos, null);
                }
            }
            if (surfaceBelow != null) surfaceBelow.SetTile(pos, null);
            if (surfaceTop2 != null)
            {
                var tile = surfaceTop2.GetTile(pos) as Tile;
                if (tile == null || tile.sprite.name != "tree_3")
                {
                    surfaceTop2.SetTile(pos, null);
                }
            }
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
			Debug.Log("Fermeture de la fenêtre de niveau supérieur");
            popUpLevelUpManager.ClosePopUp();
        }
		if (popUpBatimentDoublons != null)
        {
            popUpBatimentDoublons.ClosePopUp();
        }
		else
        {
            Debug.LogError("Aucune instance de gestionPopUpLevelUP assignée !");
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

        
        float multiplier = Mathf.Pow(2, buildingInstance.level - 1);

        // Retirer les ressources requises du MarketPlace avec multiplicateur
        foreach (var req in buildingInstance.ResourcesRequiredForUpgrade)
        {
            int cost = Mathf.CeilToInt(req.Value * multiplier);
            if (marketPlace.InventoryStorage.ContainsKey(req.Key))
            {
                marketPlace.InventoryStorage[req.Key] -= cost;
            }
        }
        buildingInstance.ResourcesPerSecond *= 3;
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