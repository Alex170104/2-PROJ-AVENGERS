using System.Collections.Generic;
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
                CreateNode(level[x], position);
            }
        }

        AdjustContentSize(maxQuestsInRow, levelsCount);
    }

    private void ClearContent()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);
    }

    private void CreateNode(Quest quest, Vector2 position)
    {
        GameObject nodeGO = Instantiate(questNodePrefab, contentParent);
        RectTransform nodeRect = nodeGO.GetComponent<RectTransform>();
        nodeRect.anchoredPosition = position;

        QuestNodeUI nodeUI = nodeGO.GetComponent<QuestNodeUI>();
        if (nodeUI != null)
            nodeUI.Setup(quest, questDetailsUI);
        else
            Debug.LogWarning("QuestTreeUI: QuestNodeUI manquant sur le prefab.");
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