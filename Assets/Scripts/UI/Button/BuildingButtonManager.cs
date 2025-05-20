using System.Collections.Generic;
using UnityEngine;

public class BuildingButtonManager : MonoBehaviour
{
    public List<buttonBuilding> allBuildingButtons; // à remplir dans l'inspecteur

    public void ActivateButton(string buildingKey)
    {
        foreach (var btn in allBuildingButtons)
        {
            if (btn.buildingChoose == buildingKey)
            {
                btn.SetActive(true);
                Debug.Log($"Bouton {buildingKey} activé !");
                return;
            }
        }

        Debug.LogWarning($"Aucun bouton trouvé pour {buildingKey} !");
    }
}