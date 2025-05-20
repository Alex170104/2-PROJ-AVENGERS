using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuestTreeUI : MonoBehaviour
{
    public RectTransform content;         // Parent qui contient les nœuds
    public GameObject questNodePrefab;    // Préfab nœud UI avec un RectTransform
    public QuestManager questManager;     // Script qui contient la liste allQuests
    public QuestDetailsUI questDetailsUI; // UI pour afficher détails de quête
    public QuestBranchDrawer branchDrawer;

    public float zoomSpeed = 0.1f;
    public float minZoom = 0.5f;
    public float maxZoom = 2f;

    private Dictionary<Quest, GameObject> questNodes = new();

    void Start()
    {
        Debug.Log("Start QuestTreeUI");

        if (questNodePrefab == null) Debug.LogWarning("questNodePrefab manquant !");
        if (content == null) Debug.LogWarning("content manquant !");
        if (questManager == null) Debug.LogWarning("questManager manquant !");
        if (branchDrawer == null) Debug.LogWarning("branchDrawer manquant !");

        Debug.Log($"Nombre de quêtes : {questManager.allQuests?.Count ?? 0}");

        if (questManager.allQuests == null || questManager.allQuests.Count == 0)
            return;

        // Test instanciation directe
        GameObject testNode = Instantiate(questNodePrefab, content);
        RectTransform rt = testNode.GetComponent<RectTransform>();
        rt.anchoredPosition = Vector2.zero;
        rt.localScale = Vector3.one;
        Debug.Log("Node test créé");

        GenerateTree();
    }

    void Update()
    {
        HandleZoom();
    }

    private void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0)
        {
            Vector3 scale = content.localScale;
            scale += Vector3.one * scroll * zoomSpeed;
            scale.x = Mathf.Clamp(scale.x, minZoom, maxZoom);
            scale.y = Mathf.Clamp(scale.y, minZoom, maxZoom);
            scale.z = 1f;
            content.localScale = scale;
        }
    }

    private void GenerateTree()
    {
        float offsetX = 300f;
        float offsetY = 120f;
        Vector2 startPos = new Vector2(50f, 0f);

        questNodes.Clear();
        branchDrawer.ClearBranches();

        // Calcule profondeur (layer) de chaque quête
        Dictionary<Quest, int> depthMap = new();
        Dictionary<int, List<Quest>> layers = new();

        foreach (Quest quest in questManager.allQuests)
        {
            int depth = GetQuestDepth(quest, depthMap);
            if (!layers.ContainsKey(depth))
                layers[depth] = new List<Quest>();
            layers[depth].Add(quest);
        }

        // Crée nœuds UI et place-les
        foreach (var layer in layers)
        {
            int depth = layer.Key;
            List<Quest> questsAtDepth = layer.Value;
            float mid = (questsAtDepth.Count - 1) / 2f;

            for (int i = 0; i < questsAtDepth.Count; i++)
            {
                Quest quest = questsAtDepth[i];
                Vector2 pos = startPos + new Vector2(depth * offsetX, (i - mid) * offsetY);

                if (!questNodes.ContainsKey(quest))
                {
                    GameObject node = Instantiate(questNodePrefab, content);
                    RectTransform rt = node.GetComponent<RectTransform>();
                    rt.anchoredPosition = pos;
                    rt.localScale = Vector3.one;

                    questNodes[quest] = node;

                    QuestNodeUI nodeUI = node.GetComponent<QuestNodeUI>();
                    if (nodeUI != null)
                        nodeUI.Setup(quest, questDetailsUI);
                }
            }
        }

        // Dessine les branches entre nœuds
        foreach (Quest quest in questManager.allQuests)
        {
            if (quest.prerequisites == null || !questNodes.ContainsKey(quest)) continue;

            RectTransform toRect = questNodes[quest].GetComponent<RectTransform>();

            foreach (Quest pre in quest.prerequisites)
            {
                if (questNodes.ContainsKey(pre))
                {
                    RectTransform fromRect = questNodes[pre].GetComponent<RectTransform>();
                    branchDrawer.DrawBranchBetween(fromRect, toRect);
                }
            }
        }

        ResizeContentToFitNodes();
    }

    private int GetQuestDepth(Quest quest, Dictionary<Quest, int> depthMap)
    {
        if (depthMap.ContainsKey(quest))
            return depthMap[quest];

        if (quest.prerequisites == null || quest.prerequisites.Count == 0)
        {
            depthMap[quest] = 0;
            return 0;
        }

        int maxDepth = 0;
        foreach (Quest pre in quest.prerequisites)
        {
            int d = GetQuestDepth(pre, depthMap) + 1;
            if (d > maxDepth)
                maxDepth = d;
        }

        depthMap[quest] = maxDepth;
        return maxDepth;
    }

    private void ResizeContentToFitNodes()
    {
        if (questNodes.Count == 0) return;

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (var kvp in questNodes)
        {
            RectTransform rt = kvp.Value.GetComponent<RectTransform>();
            Vector2 pos = rt.anchoredPosition;
            Vector2 size = rt.sizeDelta;

            float left = pos.x - size.x * rt.pivot.x;
            float right = pos.x + size.x * (1 - rt.pivot.x);
            float bottom = pos.y - size.y * rt.pivot.y;
            float top = pos.y + size.y * (1 - rt.pivot.y);

            if (left < minX) minX = left;
            if (right > maxX) maxX = right;
            if (bottom < minY) minY = bottom;
            if (top > maxY) maxY = top;
        }

        float width = maxX - minX + 200;
        float height = maxY - minY + 200;

        content.sizeDelta = new Vector2(width, height);
        content.anchoredPosition = new Vector2(-minX + 100, -minY + 100);
    }
}
