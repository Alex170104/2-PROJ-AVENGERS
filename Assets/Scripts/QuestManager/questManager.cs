using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ResourcesManagement;

public class QuestManager : MonoBehaviour
{
    [Header("Quests")]
    public List<Quest> allQuests;
    public List<Quest> activeQuests;
    public List<Quest> completedQuests;
    public GameObject objectivePrefab;
    
    [SerializeField]private RessourceManager ressourceManager;
    [SerializeField] public GameObject bridgeGameObject;
    [SerializeField] private SFXManager _sfxManager;
    public Camera mainCamera; 
    public Advancement advancement;
    
    public GameObject popUpQuest;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RemoveAllObjectiveInstances();
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            ForceInstantiateQuestObjectives(GetQuestByName("Du bois !"));
        }
    }
    [Header("Links Quests - Buttons")]
    public List<QuestButtonLink> questButtonLinks;
    
    private void Start()    
    {
        foreach (var link in questButtonLinks)
        {
            if (link.buttons != null)
            {
                foreach (var btn in link.buttons)
                {
                    if (btn != null)
                        btn.SetActive(false);
                }
            }
        }
        
        ressourceManager = FindObjectOfType<RessourceManager>();
        if (ressourceManager == null)
        {
            Debug.LogError("RessourceManager introuvable ! Assurez-vous qu'il est présent dans la scène.");
            return;
        }

        EventManager.OnResourceChanged += CheckActiveQuestObjectives;
        EventManager.OnBuildingPlaced += CheckActiveQuestObjectives;

        UpdateActiveQuests();
        
        buttonHideQuestPopup();
    }

    private void OnDestroy()
    {
        EventManager.OnResourceChanged -= CheckActiveQuestObjectives;
        EventManager.OnBuildingPlaced -= CheckActiveQuestObjectives;
    }

    private void InitializeQuestObjectives(Quest quest)
    {
        if (ressourceManager == null)
        {
            Debug.LogError("RessourceManager non initialisé. Impossible d'initialiser les objectifs.");
            return;
        }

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
                if (objectiveInstance.TryGetComponent<ObjectiveInstance>(out var objectiveComponent))
                {
                    objectiveComponent.objectiveType = objectiveData.objectiveType;
                    objectiveComponent.target = objectiveData.target;
                    objectiveComponent.isCompleted = false;
                    objectiveComponent.progress = 0;
                    objectiveComponent.Initialize(ressourceManager);
                    // Dans InitializeQuestObjectives et ForceInstantiateQuestObjectives
                    objectiveComponent.objectiveType = objectiveData.objectiveType;
                    objectiveComponent.target = objectiveData.target;
                    objectiveComponent.buildingType = objectiveData.buildingType;
                    objectiveComponent.ressource = objectiveData.ressourceType;
                    objectiveComponent.isCompleted = false;
                    objectiveComponent.progress = 0;
                    objectiveComponent.lvlToGo = objectiveData.lvlToGo;
                    objectiveComponent.Initialize(ressourceManager);
                }
                else
                {
                    Debug.LogError("ObjectiveInstance prefab est manquant ou mal configuré !");
                }
            }
        }
    }

    private void CheckActiveQuestObjectives()
    {
        if (ressourceManager == null)
        {
            Debug.LogError("RessourceManager non initialisé. Impossible de vérifier les objectifs.");
            return;
        }

        var questsToComplete = new List<Quest>();
        foreach (var quest in activeQuests.ToList())
        {
            bool allObjectivesCompleted = true;

            foreach (var objective in quest.objectives)
            {
                var objectiveInstance = FindObjectiveInstance(objective);
                if (objectiveInstance != null)
                {   
                    
                    if (!objectiveInstance.CheckCompletion(ressourceManager))
                    {
                        allObjectivesCompleted = false;
                    }
                    else
                    {
                        Destroy(objectiveInstance.gameObject);
                    }
                }
                else
                {
                    allObjectivesCompleted = false;
                    Debug.LogWarning($"ObjectiveInstance introuvable pour l'objectif {objective.objectiveType}.");
                }
            }

            if (allObjectivesCompleted)
            {
                questsToComplete.Add(quest);
            }
        }

        foreach (var quest in questsToComplete)
        {
            activeQuests.Remove(quest);
            allQuests.Remove(quest);
            if (!completedQuests.Contains(quest))
            {
                completedQuests.Add(quest);
                Debug.Log($"Quête '{quest.questName}' complétée !");
                _sfxManager.PlayQuestCompletedSFX();
                
                quest.ApplyRewards(ressourceManager, bridgeGameObject, mainCamera, advancement);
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
                InitializeQuestObjectives(quest);
                Debug.Log($"Quête '{quest.questName}' ajoutée aux quêtes actives.");
                
                var link = questButtonLinks.Find(qb => qb.quest == quest);
                if (link != null && link.buttons != null)
                {
                    foreach (var btn in link.buttons)
                    {
                        if (btn != null)
                            btn.SetActive(true);
                    }
                }
                if (popUpQuest != null)
                {
                    popUpQuest.SetActive(true);
                    Debug.Log("Popup quête affichée !");
                    StartCoroutine(HideQuestPopupAfterDelay(5f)); // 3 secondes

                }
                
            }
        }
    }
    private IEnumerator HideQuestPopupAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (popUpQuest != null)
            popUpQuest.SetActive(false);
    }
    
    public void buttonHideQuestPopup()
    {
        if (popUpQuest != null)
        {
            popUpQuest.SetActive(false);
            Debug.Log("Popup quête cachée !");
        }
    }

    
    public Quest GetQuestByName(string questName)
    {
        return allQuests.FirstOrDefault(q => q.questName == questName);
    }
    
    public void RemoveAllObjectiveInstances()
    {
        foreach (var obj in FindObjectsOfType<ObjectiveInstance>())
        {
            Destroy(obj.gameObject);
        }
    }
    
    public void ForceInstantiateQuestObjectives(Quest quest)
    {
        if (quest == null)
        {
            Debug.LogError("Aucune quête fournie !");
            return;
        }

        foreach (var objectiveData in quest.objectives)
        {
            var objectiveInstance = Instantiate(objectivePrefab);
            if (objectiveInstance.TryGetComponent<ObjectiveInstance>(out var objectiveComponent))
            {
                objectiveComponent.objectiveType = objectiveData.objectiveType;
                objectiveComponent.target = objectiveData.target;
                objectiveComponent.isCompleted = false;
                objectiveComponent.progress = 0;
                objectiveComponent.Initialize(ressourceManager);
            }
            else
            {
                Debug.LogError("ObjectiveInstance prefab est manquant ou mal configuré !");
            }
        }
    }

    public void updateAllButtons()
    {
        foreach (var link in questButtonLinks)
        {
            // On considère la quête complétée si elle est dans completedQuests
            bool isCompleted = completedQuests.Contains(link.quest);
            // On considère la quête active si elle est dans activeQuests
            bool isActive = activeQuests.Contains(link.quest);

            if (link.buttons != null)
            {
                foreach (var btn in link.buttons)
                {
                    if (btn != null)
                    {
                        // Affiche le bouton seulement si la quête est active et non complétée
                        btn.SetActive(isActive || isCompleted);
                    }
                }
            }
        }
    }
    
    
    
    
}