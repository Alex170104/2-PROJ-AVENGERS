using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [Header("Quests")]
    public List<Quest> allQuests; // Liste pour stocker toutes les quêtes

    private void Awake()
    {
        LoadAllQuests();
    }

    // Charge toutes les quêtes depuis un dossier "Resources/Quests"
    private void LoadAllQuests()
    {
        allQuests = new List<Quest>(Resources.LoadAll<Quest>("Quests"));
        Debug.Log($"Loaded {allQuests.Count} quests.");
    }

    // Récupère une quête par son nom
    public Quest GetQuestByName(string questName)
    {
        return allQuests.Find(quest => quest.questName == questName);
    }

    // Ajoute une nouvelle quête à la liste
    public void AddQuest(Quest newQuest)
    {
        if (!allQuests.Contains(newQuest))
        {
            allQuests.Add(newQuest);
        }
    }

    // Supprime une quête de la liste
    public void RemoveQuest(Quest questToRemove)
    {
        if (allQuests.Contains(questToRemove))
        {
            allQuests.Remove(questToRemove);
        }
    }
}