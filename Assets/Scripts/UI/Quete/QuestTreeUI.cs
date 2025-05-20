using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuestTreeUI : MonoBehaviour
{
    public RectTransform content;
    public GameObject questNodePrefab;
    public QuestManager questManager;
    public QuestDetailsUI questDetailsUI;
    public QuestBranchDrawer branchDrawer;
    public float zoomSpeed = 0.1f;
    public float minZoom = 0.5f;
    public float maxZoom = 2f;
    private Vector3 lastMousePosition;

    private Dictionary<Quest, GameObject> questNodes = new();

    void Start()
    {
        GenerateTree();
    }

    void GenerateTree()
    {
        // Regroupe les quêtes par prérequis
        Dictionary<Quest, List<Quest>> parallelBranches = new();

        foreach (Quest quest in questManager.allQuests)
        {
            if (quest.prerequisites != null)
            {
                foreach (Quest pre in quest.prerequisites)
                {
                    if (!parallelBranches.ContainsKey(pre))
                        parallelBranches[pre] = new List<Quest>();

                    parallelBranches[pre].Add(quest);
                }
            }
        }

        float x = 0;
        float y = 0;
        float offsetX = 400f;
        float offsetY = 150f;
        int layer = 0;

        HashSet<Quest> placed = new();

        foreach (var pair in parallelBranches)
        {
            Quest prerequisite = pair.Key;
            List<Quest> children = pair.Value;

            // Place le prérequis si pas encore placé
            if (!questNodes.ContainsKey(prerequisite))
            {
                GameObject node = Instantiate(questNodePrefab, content);
                RectTransform rt = node.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(layer * offsetX, 0);
                questNodes[prerequisite] = node;
                node.GetComponent<QuestNodeUI>().Setup(prerequisite, questDetailsUI);
            }

            RectTransform preRT = questNodes[prerequisite].GetComponent<RectTransform>();

            // Place les enfants autour verticalement
            for (int i = 0; i < children.Count; i++)
            {
                Quest child = children[i];
                if (questNodes.ContainsKey(child)) continue;

                float yOffset = (i - (children.Count - 1) / 2f) * offsetY;
                GameObject node = Instantiate(questNodePrefab, content);
                RectTransform rt = node.GetComponent<RectTransform>();
                rt.anchoredPosition = preRT.anchoredPosition + new Vector2(offsetX, yOffset);
                questNodes[child] = node;
                node.GetComponent<QuestNodeUI>().Setup(child, questDetailsUI);
            }

            layer++;
        }

        ResizeContentToFitNodes();

        
        foreach (Quest quest in questManager.allQuests)
        {
            if (quest.prerequisites != null && quest.prerequisites.Count > 0)
            {
                RectTransform toRect = questNodes[quest].GetComponent<RectTransform>();
                Vector2 toCenter = toRect.anchoredPosition + toRect.sizeDelta * toRect.pivot;

                if (quest.prerequisites.Count == 1)
                {
                    // ➤ 1 seul prérequis → branche directe
                    Quest pre = quest.prerequisites[0];
                    if (questNodes.ContainsKey(pre))
                    {
                        RectTransform from = questNodes[pre].GetComponent<RectTransform>();
                        branchDrawer.DrawBranchBetween(from, toRect);
                    }
                }
                else
                {
                    // ➤ Plusieurs prérequis → branches convergentes
                    foreach (Quest pre in quest.prerequisites)
                    {
                        if (questNodes.ContainsKey(pre))
                        {
                            RectTransform from = questNodes[pre].GetComponent<RectTransform>();
                            branchDrawer.DrawBranchToPoint(from, toCenter);
                        }
                    }
                }
            }
        }
    }
    
    void ResizeContentToFitNodes()
    {
        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (var kvp in questNodes)
        {
            RectTransform rt = kvp.Value.GetComponent<RectTransform>();
            Vector2 pos = rt.anchoredPosition;
            Vector2 size = rt.sizeDelta;

            float left = pos.x;
            float right = pos.x + size.x;
            float top = pos.y;
            float bottom = pos.y - size.y;

            if (left < minX) minX = left;
            if (right > maxX) maxX = right;
            if (top > maxY) maxY = top;
            if (bottom < minY) minY = bottom;
        }

        float width = maxX - minX + 200;  // marge de sécurité
        float height = maxY - minY + 200;

        content.sizeDelta = new Vector2(width, height);
    }
   
    

}
    
