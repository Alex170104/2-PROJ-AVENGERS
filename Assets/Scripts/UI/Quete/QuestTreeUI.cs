using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class QuestTreeUI : MonoBehaviour
{
    [Header("Setup")]
    public GameObject questNodePrefab;
    public RectTransform contentParent;
    public QuestDetailsUI questDetailsUI;

    [Header("Tree Data")]
    public List<QuestLevel> questLevels = new List<QuestLevel>();

    [Header("Layout")]
    public float verticalSpacing = 150f;
    public float horizontalSpacing = 200f;

    [Header("Option Node")]
    public float nodeHeight = 200f;
    public float padding = 100f;
    
    [Header("Connection Line")]
    public GameObject linePrefab;
    public float epaisseur = 3f;
    private Dictionary<Quest, RectTransform> questToNodeMap = new();
    private Dictionary<Quest, QuestNodeUI> questToNodeUIMap = new();

    
    [Header("Managers")]
    public QuestManager questManager;

    void Start()
    {
        GenerateTree();


    }
    

    public void GenerateTree()
    {
        if (questNodePrefab == null || contentParent == null || questDetailsUI == null)
        {
            Debug.LogError("QuestTreeUI: Un ou plusieurs objets de setup ne sont pas assignés.");
            return;
        }

        ClearContent();

        int maxQuestsInRow = 0;
        int levelsCount = questLevels.Count;

        for (int y = 0; y < levelsCount; y++)
        {
            var level = questLevels[y]?.questsInLevel;
            if (level == null || level.Count == 0)
                continue;

            if (level.Count > maxQuestsInRow)
                maxQuestsInRow = level.Count;

            float totalWidth = (level.Count - 1) * horizontalSpacing;

            for (int x = 0; x < level.Count; x++)
            {
                Vector2 position = new Vector2((x * horizontalSpacing) - (totalWidth / 2), -y * verticalSpacing);

                string displayName;
                if (level.Count == 1)
                {
                    displayName = (y + 1).ToString(); // Niveau seul → "1", "2", etc.
                }
                else
                {
                    displayName = (y + 1).ToString()+"."+(x + 1).ToString(); // Niveau avec plusieurs quêtes → "2.1", "2.2", etc.
                }

                CreateNode(level[x], position, displayName);
            }
        }


        AdjustContentSize(maxQuestsInRow, levelsCount);
        MarkCompletedQuests();

        DrawLevelConnections();
        

    }

    private void ClearContent()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);
    }

    private void CreateNode(Quest quest, Vector2 position, string displayName)

    {
        GameObject nodeGO = Instantiate(questNodePrefab, contentParent);
        RectTransform nodeRect = nodeGO.GetComponent<RectTransform>();
        nodeRect.anchoredPosition = position;

        QuestNodeUI nodeUI = nodeGO.GetComponent<QuestNodeUI>();
        if (nodeUI != null)
        {
            nodeUI.Setup(quest, questDetailsUI, displayName);
            questToNodeUIMap[quest] = nodeUI;
        }
        else
        {
            Debug.LogWarning("QuestTreeUI: QuestNodeUI manquant sur le prefab.");
        }

        questToNodeMap[quest] = nodeRect;
    }

    private void DrawBranches()
    {
        foreach (var kvp in questToNodeMap)
        {
            Quest quest = kvp.Key;
            RectTransform targetRect = kvp.Value;

            if (quest.prerequisites == null) continue;

            foreach (Quest prereq in quest.prerequisites)
            {
                if (!questToNodeMap.ContainsKey(prereq)) continue;

                RectTransform sourceRect = questToNodeMap[prereq];
                DrawLineBetweenNodes(sourceRect, targetRect);
            }
        }
    }
    private void DrawLineBetweenNodes(RectTransform from, RectTransform to)
    {
        GameObject lineGO = Instantiate(linePrefab, contentParent);
        lineGO.transform.SetAsFirstSibling();

        RectTransform lineRect = lineGO.GetComponent<RectTransform>();

        Vector2 start = from.anchoredPosition;
        Vector2 end = to.anchoredPosition;
        Vector2 direction = end - start;
        float distance = direction.magnitude;

        lineRect.sizeDelta = new Vector2(distance, epaisseur); // 3 pixels d'épaisseur
        lineRect.anchoredPosition = start + direction / 2;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        lineRect.localRotation = Quaternion.Euler(0, 0, angle);
    }
    private void DrawLevelConnections()
    {
        for (int i = 0; i < questLevels.Count - 1; i++)
        {
            var currentLevel = questLevels[i]?.questsInLevel;
            var nextLevel = questLevels[i + 1]?.questsInLevel;

            if (currentLevel == null || nextLevel == null) continue;

            foreach (var fromQuest in currentLevel)
            {
                if (!questToNodeMap.ContainsKey(fromQuest)) continue;

                RectTransform fromRect = questToNodeMap[fromQuest];

                foreach (var toQuest in nextLevel)
                {
                    if (!questToNodeMap.ContainsKey(toQuest)) continue;

                    RectTransform toRect = questToNodeMap[toQuest];
                    DrawLineBetweenNodes(fromRect, toRect);
                }
            }
        }
    }
    private void MarkCompletedQuests()
    {
        if (questManager == null || questManager.completedQuests == null)
        {
            Debug.LogWarning("QuestTreeUI: QuestManager ou CompletedQuests non assigné.");
            return;
        }

        foreach (var completedQuest in questManager.completedQuests)
        {
            if (questToNodeUIMap.TryGetValue(completedQuest, out var nodeUI))
            {
                nodeUI.SetQuestCompleted();
            }
        }
    }





    private void AdjustContentSize(int maxQuestsInRow, int levelsCount)
    {
        float width = (maxQuestsInRow - 1) * horizontalSpacing + 200f;
        float contentHeight = (levelsCount - 1) * verticalSpacing + nodeHeight + padding;

        var scrollRect = contentParent.GetComponentInParent<ScrollRect>();
        float viewportHeight = scrollRect != null && scrollRect.viewport != null
            ? scrollRect.viewport.rect.height
            : 0f;

        float finalHeight = Mathf.Max(contentHeight, viewportHeight);

        // Configuration du RectTransform du content
        contentParent.anchorMin = new Vector2(0f, 1f);
        contentParent.anchorMax = new Vector2(1f, 1f);
        contentParent.pivot = new Vector2(0.5f, 1f);
        contentParent.sizeDelta = new Vector2(0f, finalHeight);
        contentParent.anchoredPosition = Vector2.zero;

        // Remettre le scroll en haut
        if (scrollRect != null)
            scrollRect.verticalNormalizedPosition = 1f;

        Debug.Log($"Viewport height: {viewportHeight}, Content height: {finalHeight}");
    }
}