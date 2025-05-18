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

    private Dictionary<Quest, GameObject> questNodes = new();

    void Start()
    {
        GenerateTree();
    }

    void GenerateTree()
    {
        float x = 0;
        float y = 0;
        float offsetX = 300;
        float offsetY = 0;

        foreach (Quest quest in questManager.allQuests)
        {
            GameObject node = Instantiate(questNodePrefab, content);
            node.GetComponent<QuestNodeUI>().Setup(quest, questDetailsUI);
            node.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
            questNodes[quest] = node;

            x += offsetX;
            y += offsetY;
        }

        // 🔁 Dessiner les branches selon le nombre de prérequis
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



}
    
