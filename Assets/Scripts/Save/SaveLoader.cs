using System.IO;
using Scripts;
using UnityEngine.Tilemaps;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;


public class SaveLoader : MonoBehaviour
{
    public RessourceManager ressourceManager;
    public buildingPlacement buildingPlacement;
    public BuildingManager buildingManager;
    public Tilemap grid;
    public QuestManager questManager;
    
    public Building inConstructionData;

      

    void Start()
    {
        if (ressourceManager == null)
            ressourceManager = FindObjectOfType<RessourceManager>();
        if (buildingPlacement == null)
            buildingPlacement = FindObjectOfType<buildingPlacement>();
        if (buildingManager == null)
            buildingManager = FindObjectOfType<BuildingManager>();
        // Correction ici : référence la bonne Tilemap
        if (grid == null)
        {
            var mapManager = FindObjectOfType<MapManager>();
            if (mapManager != null)
                grid = mapManager.surfaceTilemap;
            else
                grid = FindObjectOfType<Tilemap>();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            //ReloadBuildingsFromJson();
            ReloadQuestsFromJson();
        }
        if (Input.GetKeyDown(KeyCode.B))
        {
            DebugLogAllBuildingsDataFromJson();
        }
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

        foreach (var data in saveWrapper.buildings)
        {
    
            Building buildingData = buildingManager.GetBuildingByType(data.buildingType);
            if (buildingData == null)
            {
                Debug.LogWarning($"Aucun Building trouvé pour le type {data.buildingType}");
                continue;
            }
            // Conversion position monde -> position grille
            Vector3Int gridPos = grid.WorldToCell(data.position);
            buildingPlacement.PlaceBuilding(gridPos, buildingData, inConstructionData,grid);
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

        Debug.Log("Réintégration des quêtes terminée !");
    }
    
    
    
    


    public void DebugLogAllBuildingsDataFromJson()
    {
        string path = Application.persistentDataPath + "/buildings_save.json";
        if (!File.Exists(path))
        {
            Debug.LogWarning("Aucune sauvegarde trouvée !");
            return;
        }

        string json = File.ReadAllText(path);
        BuildingsSaveWrapper saveWrapper = JsonUtility.FromJson<BuildingsSaveWrapper>(json);

        foreach (var data in saveWrapper.buildings)
        {
            string ressources = data.inventoryStorage != null && data.inventoryStorage.Count > 0
                ? string.Join(", ", data.inventoryStorage.ConvertAll(r => $"{r.resourceType}:{r.amount}"))
                : "Aucune";
            string outils = data.toolStorage != null && data.toolStorage.Count > 0
                ? string.Join(", ", data.toolStorage.ConvertAll(t => $"{t.toolType}:{t.amount}"))
                : "Aucun";

            Debug.Log(
                $"--- Données du bâtiment (JSON) ---\n" +
                $"- Type: {data.buildingType}\n" +
                $"- Position: {data.position}\n" +
                $"- Niveau: {data.level}\n" +
                $"- XP: {data.currentXP}/{data.xpToNextLevel}\n" +
                $"- Population: {data.currentPopulation}/{data.maxPopulation}\n" +
                $"- En construction: {data.isUnderConstruction}\n" +
                $"- Actif: {data.isActive}\n" +
                $"- Stock ressources: {ressources}\n" +
                $"- Stock outils: {outils}"
            );
        }
    }
}