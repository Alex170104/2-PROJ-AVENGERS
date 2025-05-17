using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestDetailsUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI questTitleText;
    public Transform objectivesContainer;
    public GameObject objectiveTextPrefab;

    public void ShowDetails(Quest quest)
    {
        Debug.Log("🗺️ Affichage des détails de la quête : " + quest.questName);
        questTitleText.text = quest.questName;

        // Nettoyage
        foreach (Transform child in objectivesContainer)
            Destroy(child.gameObject);

        // Affichage des objectifs
        foreach (Objective obj in quest.objectives)
        {
            GameObject go = Instantiate(objectiveTextPrefab, objectivesContainer);
            TextMeshProUGUI txt = go.GetComponent<TextMeshProUGUI>();
            if (txt != null)
            {
                Debug.Log("📝 Objectif : " + obj.objectiveType);
                txt.text = FormatObjective(obj);
            }
            else
            {
                Debug.Log("Le prefab d'objectif n'a pas de composant TextMeshProUGUI !");
            }
        }

        gameObject.SetActive(true);
    }

    private string FormatObjective(Objective obj)
    {
        Debug.Log("Vous êtes nul trololol");
        /*
        switch (obj.objectiveType)
        {
            case ObjectiveType.CollectResources:
                return $"🪵 Collecter {obj.target} ressources";
            case ObjectiveType.BuildHouses:
                return $"🏠 Construire {obj.target} maison(s)";
            case ObjectiveType.ReachPopulation:
                return $"👪 Atteindre une population de {obj.target}";
            case ObjectiveType.BuildBerryFarms:
                return $"🍓 Construire {obj.target} ferme(s) à baies";
            case ObjectiveType.BuildWoodCuters:
                return $"🪓 Construire {obj.target} coupeur(s) de bois";
            case ObjectiveType.CustomCondition:
                return $"❓ Condition spéciale (x{obj.target})";
            default:
                return 
                $"Objectif inconnu ({obj.objectiveType})";
        }
        */
        return "gargamel";
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}