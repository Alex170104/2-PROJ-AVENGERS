using System.Collections.Generic;
using System.IO;
using System.Linq;
using Scripts;
using UnityEngine;
using Worker;

public class SaveManager : MonoBehaviour
{
    public RessourceManager ressourceManager;
    public QuestManager questManager;
    public WorkerManager workerManager; 
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("Saving all data to JSON...");
           SaveAllToJson();
        }
    }
    
    public void SaveAllToJson()
    {
        SaveBuildingsToJson();
        SaveQuestsToJson();
        SaveAdvancementToJson();
        SaveWorkersToJson();
    }

    public void SaveBuildingsToJson()
    {
        var saveWrapper = new BuildingsSaveWrapper();
        List<GameObject[]> allBuildingLists = new List<GameObject[]>
        {
            ressourceManager.marketPlace,
            ressourceManager.woodCuttersList,
            ressourceManager.stoneQuarriesList,
            ressourceManager.inventoriesList,
            ressourceManager.housesList,
            ressourceManager.berryFarmsList,
            ressourceManager.fisheriesList,
            ressourceManager.forgesList,
            ressourceManager.MineralQuarry,
            ressourceManager.windMillsList,
            ressourceManager.henHousesList,
            ressourceManager.cowPensList,
            ressourceManager.pigPensList
        };

        foreach (var buildingArray in allBuildingLists)
        {
            if (buildingArray == null) continue;
            foreach (var go in buildingArray)
            {
                if (go == null) continue;
                var instance = go.GetComponent<BuildingInstance>();
                if (instance == null) continue;

                var data = new BuildingSaveData
                {
                    buildingType = instance.building != null ? instance.building.type : 0,
                    position = go.transform.position,
                    level = instance.level,
                    currentXP = instance.currentXP,
                    xpToNextLevel = instance.xpToNextLevel,
                    currentPopulation = instance.currentPopulation,
                    maxPopulation = instance.maxPopulation,
                    isUnderConstruction = instance.isUnderConstruction,
                    isActive = instance.isActive,
                    inventoryStorage = new List<ResourceEntry>(),
                    toolStorage = new List<ToolEntry>()
                };

                foreach (var kvp in instance.InventoryStorage)
                    data.inventoryStorage.Add(new ResourceEntry { resourceType = kvp.Key.ToString(), amount = kvp.Value });

                // foreach (var kvp in instance.ToolStorage)
                //     data.toolStorage.Add(new ToolEntry { toolType = kvp.Key.ToString(), amount = kvp.Value });

                saveWrapper.buildings.Add(data);
            }
        }

        string json = JsonUtility.ToJson(saveWrapper, true);
        File.WriteAllText(Application.persistentDataPath + "/buildings_save.json", json);
        Debug.Log("Sauvegarde des bâtiments terminée !");
    }

    // --- Ajout de la sauvegarde des quêtes ---

    public void SaveQuestsToJson()
    {
        var saveWrapper = new QuestsSaveWrapper();

        // 1. Sauvegarder les quêtes complétées
        foreach (var quest in questManager.completedQuests)
        {
            var data = new QuestSaveData
            {
                questName = quest.questName,
                isActive = false,
                isCompleted = true
            };
            saveWrapper.completedQuests.Add(data);
        }

        // 2. Sauvegarder toutes les quêtes (état réel)
        foreach (var quest in questManager.allQuests)
        {
            bool isActive = questManager.activeQuests.Contains(quest);
            bool isCompleted = questManager.completedQuests.Contains(quest);
            var data = new QuestSaveData
            {
                questName = quest.questName,
                isActive = isActive,
                isCompleted = isCompleted
            };
            saveWrapper.allQuests.Add(data);
        }

        string json = JsonUtility.ToJson(saveWrapper, true);
        File.WriteAllText(Application.persistentDataPath + "/quests_save.json", json);
        Debug.Log("Sauvegarde des quêtes terminée !");
    }

    public void SaveAdvancementToJson()
    {
        if (questManager == null || questManager.advancement == null)
        {
            Debug.LogError("Advancement non trouvé !");
            return;
        }

        var advancement = questManager.advancement;
        var data = new AdvancementSaveData
        {
            isFirstBridgeBuild = advancement.isFirstBridgeBuild,
            isSecondBridgeBuild = advancement.isSecondBridgeBuild,
            isFirstIlsandDiscoverd = advancement.isFirstIlsandDiscoverd,
            isSecondIslandDiscovered = advancement.isSecondIslandDiscovered
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(Application.persistentDataPath + "/advancement_save.json", json);
        Debug.Log("Sauvegarde des advancements terminée !");
    }
    
    

    public void SaveWorkersToJson()
    {
        var saveWrapper = new WorkersSaveWrapper();
        foreach (var worker in workerManager.workers)
        {
            var data = new WorkerSaveData
            {
                workerName = worker.name,
                workerType = worker.worker != null ? worker.worker.name : "",
                position = worker.transform.position,
                health = worker.health,
                hunger = worker.hunger,
                thirst = worker.thirst,
                happiness = worker.happiness,
                birthDay = worker.birthDay,
                birthHour = worker.birthHour,
                speed = worker.speed,
                capacityResource = worker.capacityResource,
                maxCapacityResource = worker.maxCapacityResource,
                stayDuration = worker.stayDuration,
                isBusy = worker.isBusy,
                isTransporter = worker.isTransporter,
                isWorker = worker.isWorker,
                assignedBuildingId = worker.assignedBuilding != null ? worker.assignedBuilding.name : null,
                assignedHouseId = worker.assignedHouse != null ? worker.assignedHouse.name : null,
                jobId = worker.job != null ? worker.job.name : null,
                state = worker.state,
                target = worker.target,
                resourceStorage = worker.resourceStorage.ToDictionary(kvp => kvp.Key.ToString(), kvp => kvp.Value)
            };
            saveWrapper.workers.Add(data);
        }

        string json = JsonUtility.ToJson(saveWrapper, true);
        File.WriteAllText(Application.persistentDataPath + "/workers_save.json", json);
        Debug.Log("Sauvegarde des workers terminée !");
    }
}