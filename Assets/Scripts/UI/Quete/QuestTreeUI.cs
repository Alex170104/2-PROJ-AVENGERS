using System.Collections.Generic;
using UnityEngine;

public class QuestTreeUI : MonoBehaviour
{
    public QuestManager questManager;
    public GameObject questNodePrefab;
    public RectTransform container; // Le panel pour placer les noeuds

    public float horizontalSpacing = 250f;
    public float verticalSpacing = 100f;

    private Dictionary<Quest, GameObject> questNodes = new Dictionary<Quest, GameObject>();

    void Start()
    {
        GenerateTree();
    }

    void GenerateTree()
    {
        // Supprime les anciens noeuds
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        questNodes.Clear();

        // Calcul des niveaux
        Dictionary<Quest, int> questLevels = new Dictionary<Quest, int>();
        foreach (var quest in questManager.allQuests)
        {
            int level = GetQuestLevel(quest);
            questLevels[quest] = level;
        }

        // Groupement par niveau
        var groupedByLevel = new Dictionary<int, List<Quest>>();
        foreach (var kvp in questLevels)
        {
            if (!groupedByLevel.ContainsKey(kvp.Value))
                groupedByLevel[kvp.Value] = new List<Quest>();
            groupedByLevel[kvp.Value].Add(kvp.Key);
        }

        // Création des boutons et positionnement
        foreach (var level in groupedByLevel.Keys)
        {
            var quests = groupedByLevel[level];
            for (int i = 0; i < quests.Count; i++)
            {
                var quest = quests[i];
                var go = Instantiate(questNodePrefab, container);
                var nodeUI = go.GetComponent<QuestNodeUI>();
                nodeUI.Setup(quest, null); // tu peux mettre ton QuestDetailsUI ici si tu veux

                RectTransform rt = go.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(level * horizontalSpacing, -i * verticalSpacing);

                questNodes.Add(quest, go);
            }
        }
    }

    int GetQuestLevel(Quest quest)
    {
        if (quest.prerequisites == null || quest.prerequisites.Count == 0)
            return 0;

        int maxLevel = -1;
        foreach (var pre in quest.prerequisites)
        {
            int lvl = GetQuestLevel(pre);
            if (lvl > maxLevel)
                maxLevel = lvl;
        }
        return maxLevel + 1;
    }
}
