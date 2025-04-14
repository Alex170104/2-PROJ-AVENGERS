using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [Header("Quests")]
    public List<Quest> allQuests;
    public List<Quest> activeQuests; 
    public List<Quest> completedQuests; 
    public GameObject objectivePrefab; 
    
    
        private void Start()
        {
            EventManager.OnResourceChanged += CheckActiveQuestObjectives;
            EventManager.OnBuildingPlaced += CheckActiveQuestObjectives;

            UpdateActiveQuests();
        }
        
        private void OnDestroy()
        {
            // Désabonnement des événements
            EventManager.OnResourceChanged -= CheckActiveQuestObjectives;
            EventManager.OnBuildingPlaced -= CheckActiveQuestObjectives;
        }

        private void InitializeQuestObjectives(Quest quest)
        {
            var ressourceManager = FindObjectOfType<RessourceManager>();
            bool prerequisitesMet = quest.prerequisites.All(prerequisite => completedQuests.Contains(prerequisite));
            if (prerequisitesMet)
            {
                if (!activeQuests.Contains(quest))
                {
                    activeQuests.Add(quest);
                }
                foreach (var objectiveData in quest.objectives)
                {
                    var objectiveInstance = Instantiate(objectivePrefab);
                    var objectiveComponent = objectiveInstance.GetComponent<ObjectiveInstance>();
                    if (objectiveComponent != null)
                    {
                        objectiveComponent.objectiveType = objectiveData.objectiveType;
                        objectiveComponent.target = objectiveData.target;
                        objectiveComponent.isCompleted = false;
                        objectiveComponent.progress = 0;
                        objectiveComponent.Initialize(ressourceManager);
                    }
                    else
                    {
                        Debug.LogError("ObjectiveInstance prefab is missing the ObjectiveInstance component!");
                    }
                }
            }
        }
        
        private void CheckActiveQuestObjectives()
        {
            var questsToComplete = new List<Quest>();
            foreach (var quest in activeQuests.ToList()) // Utilisez ToList() pour éviter les modifications pendant l'itération
            {
                bool allObjectivesCompleted = true;
                foreach (var objective in quest.objectives)
                {
                    var objectiveInstance = FindObjectiveInstance(objective);
                    if (objectiveInstance != null)
                    {
                        if (!objectiveInstance.CheckCompletion())
                        {
                            allObjectivesCompleted = false;
                        }
                        else
                        {
                            Destroy(objectiveInstance.gameObject);
                        }
                    }
                }
                if (allObjectivesCompleted)
                {
                    questsToComplete.Add(quest);
                }
            }
            foreach (var quest in questsToComplete)
            {
                activeQuests.Remove(quest); // Retirez la quête des quêtes actives
                allQuests.Remove(quest); // Retirez la quête de la liste globale
                if (!completedQuests.Contains(quest))
                {
                    completedQuests.Add(quest); // Ajoutez la quête aux quêtes complétées
                    Debug.Log($"Quest '{quest.questName}' completed!");
                }
            }
            UpdateActiveQuests();
        }

        private ObjectiveInstance FindObjectiveInstance(Objective objective)
        {
            return FindObjectsOfType<ObjectiveInstance>()
                .FirstOrDefault(instance => instance.objectiveType == objective.objectiveType);
        }
        private void UpdateActiveQuests()
        {
            foreach (var quest in allQuests)
            {
                bool prerequisitesMet = quest.prerequisites.All(prerequisite => completedQuests.Contains(prerequisite));

                if (prerequisitesMet && !activeQuests.Contains(quest))
                {
                    activeQuests.Add(quest);
                    InitializeQuestObjectives(quest); // Initialisez les objectifs de la quête
                    Debug.Log($"Quest '{quest.questName}' added to active quests.");
                }
            }
        }
        
}