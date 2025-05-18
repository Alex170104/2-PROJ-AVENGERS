using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuestTreeUI : MonoBehaviour
{
    public RectTransform content;
    public GameObject questNodePrefab;
    public QuestManager questManager;
    public QuestDetailsUI questDetailsUI;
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
        float offsetY = -150;

        foreach (Quest quest in questManager.allQuests)
        {
            GameObject node = Instantiate(questNodePrefab, content);
            node.GetComponent<QuestNodeUI>().Setup(quest, questDetailsUI);
            node.GetComponent<RectTransform>().anchoredPosition = new Vector2(x, y);
            questNodes[quest] = node;

            x += offsetX;
            y += offsetY;
        }

        // Tu peux ensuite tracer les flèches entre les nodes via LineRenderer ou un système UI
    }
}