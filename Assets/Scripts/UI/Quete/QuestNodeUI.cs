using UnityEngine;
using TMPro;

public class QuestNodeUI : MonoBehaviour
{
    public TextMeshProUGUI questNameText;
    private Quest quest;
    private QuestDetailsUI detailsUI;

    public void Setup(Quest q, QuestDetailsUI ui)
    {
        quest = q;
        questNameText.text = q.questName;
        detailsUI = ui;
    }

    public void OnClick()
    {
        detailsUI.ShowDetails(quest);
    }
}

