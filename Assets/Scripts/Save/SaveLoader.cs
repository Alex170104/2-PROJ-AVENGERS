using System.Collections.Generic;
using System.IO;
using System.Linq;
using Scripts;
using UnityEngine.Tilemaps;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;
using Worker;

public class SaveLoader : MonoBehaviour
{
    public RessourceManager ressourceManager;
    public buildingPlacement buildingPlacement;
    public BuildingManager buildingManager;
    public Tilemap grid;
    public QuestManager questManager;
    
    public Building inConstructionData;
    public Advancement advancement;
    public WorkerManager workerManager;

    void Start()
    {
        if (ressourceManager == null)
            ressourceManager = FindObjectOfType<RessourceManager>();
        if (buildingPlacement == null)
            buildingPlacement = FindObjectOfType<buildingPlacement>();
        if (buildingManager == null)
            buildingManager = FindObjectOfType<BuildingManager>();
        // Correction ici : référence la bonne Tilemap
        if (grid == null)
        {
            var mapManager = FindObjectOfType<MapManager>();
            if (mapManager != null)
                grid = mapManager.surfaceTilemap;
            else
                grid = FindObjectOfType<Tilemap>();
        }
        if (GameLoader.loadSaveOnStart)
        {
            DoFullLoad();                 
            GameLoader.loadSaveOnStart = false; 
        }
    }

    
    private void DoFullLoad()
    {
        questManager.RemoveAllObjectiveInstances();
        ReloadQuestsFromJson();
        LoadAdvancementFromJson();
        advancement.reloadAllAdvancement();
        
        
        
        questManager.updateAllButtons();
        ReloadBuildingsFromJson();
        ReloadWorkersFromJson();
    }

    public void ReloadBuildingsFromJson()
{
    string path = Application.persistentDataPath + "/buildings_save.json";
    if (!File.Exists(path))
    {
        Debug.LogWarning("Aucune sauvegarde trouvée !");
        return;
    }

    string json = File.ReadAllText(path);
    BuildingsSaveWrapper saveWrapper = JsonUtility.FromJson<BuildingsSaveWrapper>(json);

    foreach (var go in FindObjectsOfType<BuildingInstance>())
    {
        Destroy(go.gameObject);
    }
    ressourceManager.marketPlace = new GameObject[0];
    ressourceManager.woodCuttersList = new GameObject[0];
    ressourceManager.stoneQuarriesList = new GameObject[0];
    ressourceManager.inventoriesList = new GameObject[0];
    ressourceManager.housesList = new GameObject[0];
    ressourceManager.berryFarmsList = new GameObject[0];
    ressourceManager.fisheriesList = new GameObject[0];
    ressourceManager.forgesList = new GameObject[0];
    ressourceManager.MineralQuarry = new GameObject[0];
    ressourceManager.windMillsList = new GameObject[0];
    ressourceManager.henHousesList = new GameObject[0];
    ressourceManager.cowPensList = new GameObject[0];
    ressourceManager.pigPensList = new GameObject[0];
    ressourceManager.laddersList = new GameObject[0];
    ressourceManager.wellList = new GameObject[0];
    ressourceManager.pathsList = new GameObject[0];
    ressourceManager.wheatFarmsList = new GameObject[0];

    // On garde une liste temporaire pour faire correspondre les instances aux données sauvegardées
    List<BuildingInstance> newInstances = new List<BuildingInstance>();

    foreach (var data in saveWrapper.buildings)
    {
        BuildingType type = data.buildingType;
        Building buildingData = buildingManager.GetBuildingByType(type);
        if (buildingData == null)
        {
            Debug.Log($"Aucun Building trouvé pour le type {type}");
            continue;
        }
        Vector3Int gridPos = grid.WorldToCell(data.position);
        buildingPlacement.PlaceBuilding(gridPos, buildingData, inConstructionData, grid, true);
    }

    buildingManager.buildings.Clear();
    foreach (var instance in FindObjectsOfType<BuildingInstance>())
    {
        buildingManager.AddBuilding(instance);
        newInstances.Add(instance);
    }

    // Restauration des inventaires
    for (int i = 0; i < saveWrapper.buildings.Count && i < newInstances.Count; i++)
    {
        var data = saveWrapper.buildings[i];
        var instance = newInstances[i];

        // Recharge l'inventaire de ressources
        instance.InventoryStorage.Clear();
        foreach (var entry in data.inventoryStorage)
        {
            if (System.Enum.TryParse(entry.resourceType, out ResourcesManagement.ResourceType type))
                instance.InventoryStorage[type] = entry.amount;
        }
        

        // Restaure d'autres champs si besoin (niveau, XP, etc.)
        instance.level = data.level;
        instance.currentXP = data.currentXP;
        instance.xpToNextLevel = data.xpToNextLevel;
        instance.currentPopulation = data.currentPopulation;
        instance.maxPopulation = data.maxPopulation;
        instance.isUnderConstruction = data.isUnderConstruction;
        instance.isActive = data.isActive;
    }

    Debug.Log("Réintégration des bâtiments terminée !");
}

    
    public void ReloadQuestsFromJson()
    {
        string path = Application.persistentDataPath + "/quests_save.json";
        if (!File.Exists(path))
        {
            Debug.LogWarning("Aucune sauvegarde de quêtes trouvée !");
            return;
        }

        string json = File.ReadAllText(path);
        QuestsSaveWrapper saveWrapper = JsonUtility.FromJson<QuestsSaveWrapper>(json);

        questManager.activeQuests.Clear();
        questManager.completedQuests.Clear();

        // Retirer les quêtes complétées de allQuests
        foreach (var completedQuestData in saveWrapper.completedQuests)
        {
            Quest quest = questManager.GetQuestByName(completedQuestData.questName);
            if (quest != null)
            {
                questManager.completedQuests.Add(quest);
                questManager.allQuests.Remove(quest);
            }
        }

        // Charger les quêtes actives et restantes
        foreach (var questData in saveWrapper.allQuests)
        {
            Quest quest = questManager.GetQuestByName(questData.questName);
            if (quest == null) continue;

            if (questData.isActive)
            {
                questManager.activeQuests.Add(quest);
                questManager.allQuests.Remove(quest);
            }
            // Les autres restent dans allQuests
        }
        // Après avoir rempli activeQuests et completedQuests
        foreach (var quest in questManager.activeQuests)
        {
            
            questManager.ForceInstantiateQuestObjectives(quest);
        }

        Debug.Log("Réintégration des quêtes terminée !");
    }
    
    public void LoadAdvancementFromJson()
    {
        string path = Application.persistentDataPath + "/advancement_save.json";
        if (!File.Exists(path))
        {
            Debug.LogWarning("Aucune sauvegarde d'advancement trouvée !");
            return;
        }

        string json = File.ReadAllText(path);
        AdvancementSaveData data = JsonUtility.FromJson<AdvancementSaveData>(json);

        if (questManager == null || questManager.advancement == null)
        {
            Debug.LogError("Advancement non trouvé dans QuestManager !");
            return;
        }

        var advancement = questManager.advancement;
        advancement.isFirstBridgeBuild = data.isFirstBridgeBuild;
        advancement.isSecondBridgeBuild = data.isSecondBridgeBuild;
        advancement.isFirstIlsandDiscoverd = data.isFirstIlsandDiscoverd;
        advancement.isSecondIslandDiscovered = data.isSecondIslandDiscovered;

       
        Debug.Log("Chargement des advancements terminé !");
    }
    
    public void ReloadWorkersFromJson()
{
    string path = Application.persistentDataPath + "/workers_save.json";
    if (!File.Exists(path))
    {
        Debug.LogWarning("Aucune sauvegarde de workers trouvée !");
        return;
    }

    string json = File.ReadAllText(path);
    WorkersSaveWrapper saveWrapper = JsonUtility.FromJson<WorkersSaveWrapper>(json);

    // Détruire tous les workers existants
    foreach (var worker in workerManager.workers.ToList())
    {
        Destroy(worker.gameObject);
    }
    workerManager.workers.Clear();

    foreach (var data in saveWrapper.workers)
    {
        // Instancie le prefab
        GameObject workerObj = Instantiate(workerManager.workerPrefab, data.position, Quaternion.identity);
        workerObj.name = data.workerName; 
        var workerInstance = workerObj.GetComponent<WorkerInstance>();
        var workerSO = Resources.Load<ScriptableObjects.Workers.Worker>(data.workerType);
        if (workerSO == null)
            Debug.LogError("Worker SO introuvable pour : " + data.workerType);
        else
            workerInstance.worker = workerSO;
        if (workerSO != null)
            workerInstance.worker = workerSO;
        
        workerInstance.workerName = data.workerName;
        workerInstance.health = data.health;
        workerInstance.hunger = data.hunger;
        workerInstance.thirst = data.thirst;
        workerInstance.happiness = data.happiness;
        workerInstance.birthDay = data.birthDay;
        workerInstance.birthHour = data.birthHour;
        workerInstance.speed = data.speed;
        workerInstance.capacityResource = data.capacityResource;
        workerInstance.maxCapacityResource = data.maxCapacityResource;
        workerInstance.stayDuration = data.stayDuration;
        workerInstance.isBusy = data.isBusy;
        workerInstance.isTransporter = data.isTransporter;
        workerInstance.isWorker = data.isWorker;
        workerInstance.state = data.state;
        workerInstance.target = data.target;
        
        // Après avoir instancié le workerObj et chargé le workerSO
        var spriteRenderer = workerObj.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && workerSO != null && workerSO.workerSprite != null && workerSO.workerSprite.Length > 0)
        {
            spriteRenderer.sprite = workerSO.workerSprite[0]; // Prend le premier sprite du tableau
        }
        
        
        // Recharge le stockage de ressources
        workerInstance.resourceStorage = new Dictionary<ResourcesManagement.ResourceType, int>();
        foreach (var kvp in data.resourceStorage)
        {
            if (System.Enum.TryParse(kvp.Key, out ResourcesManagement.ResourceType type))
                workerInstance.resourceStorage[type] = kvp.Value;
        }
        workerManager.workers.Add(workerInstance);
    }

    Debug.Log("Rechargement des workers terminé !");
}
    
    
    

}