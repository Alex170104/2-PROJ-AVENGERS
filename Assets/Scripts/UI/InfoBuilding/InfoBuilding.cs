
using System;
using Scripts;
using UnityEngine;


public class InfoBuilding : MonoBehaviour
{
    private infoTiles infoTiles;
    private BuildingInstance buildingAtPosition;
    
    
    public void SetCurrentBuilding(BuildingInstance instance){
    	buildingAtPosition = instance;

    	if (buildingAtPosition != null)
    	{
        	Debug.Log("📦 Bâtiment sélectionné : " + buildingAtPosition.name);
        	// Tu peux ici appeler une méthode qui met à jour un HUD ou autre
    	}
    	else
    	{
        Debug.Log("🚫 Aucun bâtiment à cette position.");
    	}
	}		

    
    public void InfoBuildingHUC()
    {
        Debug.Log("fghjkioiu_yèt-rdfghjkopliuiyutdrfghjk"+buildingAtPosition.name);
    }
}
