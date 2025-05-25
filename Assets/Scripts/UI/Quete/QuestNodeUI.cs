using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuestNodeUI : MonoBehaviour
{
    public TextMeshProUGUI questTitle;
    public Image questIconCheck;
    private Quest quest;
    private QuestDetailsUI questDetailsUI;
    public Quest Quest => quest;
    public void Setup(Quest quest, QuestDetailsUI questDetailsUI, string displayName)
    {
        this.quest = quest;
        this.questDetailsUI = questDetailsUI;
        questTitle.text = displayName;
        GetComponent<Button>().onClick.AddListener(OnClick);
        questIconCheck.gameObject.SetActive(false);
    }

    public void SetQuestCompleted()
    {
        questTitle.gameObject.SetActive(false);
        questIconCheck.gameObject.SetActive(true);
    }
    public void OnClick()
    {
        questDetailsUI.ShowDetails(quest);
        
    }
    
}

