using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuestNodeUI : MonoBehaviour
{
    public TextMeshProUGUI questTitle;
    private Quest quest;
    private QuestDetailsUI questDetailsUI;
    public Quest Quest => quest;
    public void Setup(Quest quest, QuestDetailsUI questDetailsUI)
    {
        this.quest = quest;
        this.questDetailsUI = questDetailsUI;
        questTitle.text = quest.name;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    public void OnClick()
    {
        questDetailsUI.ShowDetails(quest);
        

    }
    
}

