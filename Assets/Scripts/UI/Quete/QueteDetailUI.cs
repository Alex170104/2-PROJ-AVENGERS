using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestDetailsUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI questTitleText;
    public TextMeshProUGUI questDescriptionText;
    public GameObject questDetailsPanel;
    public void ShowDetails(Quest quest)
    {
        Debug.Log("🗺️ Affichage des détails de la quête : " + quest.questName);
        questTitleText.text = quest.questName;
        questDescriptionText.text="Objectif :\n"+quest.description;
        gameObject.SetActive(true);
    }

    

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}