
using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using UnityEngine;
using Scripts.PRODUCTION_Buildings;
using TMPro;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class InfoBuilding : MonoBehaviour
{
    
    private BuildingInstance buildingAtPosition=null;
    
    public GameObject infoBuildingPrefab;
    private bool isPanelOpen = false;
    
    [Header("info global")]
    public TextMeshProUGUI nameBuilding;
    public TextMeshProUGUI levelBuilding;
    public TextMeshProUGUI descriptionBuilding;
    public TextMeshProUGUI specialInfoBuilding;

    [Header("info marketPlace")] 
    public GameObject marketPlace;
    public TextMeshProUGUI baccon;
    public TextMeshProUGUI baconCake;
    public TextMeshProUGUI Berry;
    public TextMeshProUGUI Bread;
    public TextMeshProUGUI Diamond;
    public TextMeshProUGUI Egg;
    public TextMeshProUGUI Gold;
    public TextMeshProUGUI Iron;
    public TextMeshProUGUI Milk;
    public TextMeshProUGUI Stone;
    public TextMeshProUGUI ToolAdamantium;
    public TextMeshProUGUI ToolDiamond;
    public TextMeshProUGUI ToolGold;
    public TextMeshProUGUI ToolIron;
    public TextMeshProUGUI ToolWood;
    public TextMeshProUGUI ToolStone;
    public TextMeshProUGUI Water;
    public TextMeshProUGUI Wheat;
    public TextMeshProUGUI Wood;
	
    public GameObject popUpDestroyBuilding;
    public void ButtonDestroyBuilding()
    {
        BuildingManager manager = FindObjectOfType<BuildingManager>();
        if (manager != null)
        {
            manager.DestroyBuilding(buildingAtPosition);
            isPanelOpen = false;
            infoBuildingPrefab.SetActive(isPanelOpen);
        }
        else
        {
            Debug.LogError("BuildingManager introuvable dans la scène.");
        }
    }
    public void openPopUpDestroyBuilding()
	{
		popUpDestroyBuilding.SetActive(true);
	}

	public void closePopUpDestroyBuilding()
	{
		popUpDestroyBuilding.SetActive(false);
	}
    
    public void ButtonLevelUpBuilding()
    {
	    BuildingManager manager = FindObjectOfType<BuildingManager>();
	    if (manager != null)
	    {
		    manager.LvlUpCheck(buildingAtPosition);
	    }
	    else
	    {
		    Debug.LogError("BuildingManager introuvable dans la scène.");
	    }
    }
    
    


    public void Start()
    {
	    infoBuildingPrefab.SetActive(isPanelOpen);
	    closePopUpDestroyBuilding();
    }

    private void Update()
    {
	    if (buildingAtPosition != null && isPanelOpen)
	    {
		    InfoBuildingHUC();
	    }
	    
    }

    public void SetCurrentBuilding(BuildingInstance instance){
    	buildingAtPosition = instance;

    	if (buildingAtPosition != null)
    	{
        	Debug.Log("📦 Bâtiment sélectionné : " + buildingAtPosition.name);
        	
	        setIsOpenPanel(true);
    	}
    	else
    	{
        Debug.Log("🚫 Aucun bâtiment à cette position.");
        setIsOpenPanel(false);
    	}
	}

	public void setIsOpenPanel(bool open)
	{
		isPanelOpen = open;
		infoBuildingPrefab.SetActive(isPanelOpen);
		if (!isPanelOpen)
		{
			closePopUpDestroyBuilding();
		}
	}
    public void InfoBuildingHUC()
    {
        
        levelBuilding.text="niv."+buildingAtPosition.level.ToString();
        switch (buildingAtPosition.building.type)
        {
	        case BuildingType.House:
		        nameBuilding.text = "Maison";
		        descriptionBuilding.text = "Un toit, quatre murs, et l’espoir d’un lendemain meilleur. Cette habitation modeste accueille les premiers habitants de votre cité. C’est ici que naissent les rêves, les familles... et parfois les embouteillages de poussettes. Plus votre ville grandit, plus ces maisons deviennent le cœur battant de la vie quotidienne.";
		        specialInfoBuilding.text = "Population : " + buildingAtPosition.currentPopulation.ToString()+"/" + buildingAtPosition.building.maxPopulation.ToString();
				specialInfoBuilding.text += "\n\n";
				specialInfoBuilding.text += "Habitant : " ;
		        for (int i = 0; i <buildingAtPosition.currentPopulation; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
				break;
	        case BuildingType.MarketPlace:
		        marketPlace.SetActive(true);
		        nameBuilding.text = "Place d'echange";
		        descriptionBuilding.text = "Véritable carrefour de la vie urbaine, cette place bourdonne d’activité du lever au coucher du soleil. C’est ici que les travailleurs partagent un repas, que les ressources circulent, et que les potins vont plus vite que les charrettes. Entre cris de marchands et rires d’ouvriers, cette place est l’âme vivante de votre cité — un lieu où tout passe... surtout les baies.";
		        specialInfoBuilding.text = "Travailleurs : " + buildingAtPosition.assignedWorkers.Count.ToString() +"/" + buildingAtPosition.workerMarketPlaceRequired.ToString();
		        specialInfoBuilding.text += "\n\n";
				specialInfoBuilding.text += "Travailleurs : " ;
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        // specialInfoBuilding.text += "\n\n";
		        baccon.text = buildingAtPosition.InventoryStorage[ResourceType.Baccon].ToString();
		        baconCake.text=buildingAtPosition.InventoryStorage[ResourceType.BaconCake].ToString();
		        Berry.text=buildingAtPosition.InventoryStorage[ResourceType.Berry].ToString();
		        Diamond.text=buildingAtPosition.InventoryStorage[ResourceType.Diamond].ToString();
		        Egg.text=buildingAtPosition.InventoryStorage[ResourceType.Egg].ToString();
		        Gold.text=buildingAtPosition.InventoryStorage[ResourceType.Gold].ToString();
		        Iron.text=buildingAtPosition.InventoryStorage[ResourceType.Iron].ToString();
		        Milk.text=buildingAtPosition.InventoryStorage[ResourceType.Milk].ToString();
		        Stone.text=buildingAtPosition.InventoryStorage[ResourceType.Stone].ToString();
		        ToolAdamantium.text=buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium].ToString();
		        ToolDiamond.text=buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond].ToString();
		        ToolGold.text=buildingAtPosition.InventoryStorage[ResourceType.ToolGold].ToString();
		        ToolIron.text=buildingAtPosition.InventoryStorage[ResourceType.ToolIron].ToString();
		        ToolStone.text=buildingAtPosition.InventoryStorage[ResourceType.ToolStone].ToString();
				Water.text=buildingAtPosition.InventoryStorage[ResourceType.Water].ToString();
		        Wheat.text=buildingAtPosition.InventoryStorage[ResourceType.Wheat].ToString();
		        Wood.text=buildingAtPosition.InventoryStorage[ResourceType.Wood].ToString();
		        break;
	        case BuildingType.FarmBerry:
		        descriptionBuilding.text = "Des rangées de buissons bien dodus, un parfum sucré dans l’air et des doigts tout rouges en fin de journée. La ferme à baies fournit une source de nourriture simple mais précieuse, idéale pour nourrir les travailleurs affamés. Les baies ne se contentent pas de remplir les ventres : elles remplissent aussi les paniers, les marchés… et parfois les poches des gourmands.";
		        specialInfoBuilding.text = "Travailleurs : " + buildingAtPosition.assignedWorkers.Count.ToString() +"/" + buildingAtPosition.workerFarmBerryRequired.ToString();
		        specialInfoBuilding.text += "\n\n";
		        specialInfoBuilding.text += "Travailleurs : " ;
		        specialInfoBuilding.text += "\n\n";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nBaie stocké : "+buildingAtPosition.berryStorage.ToString()+"/"+buildingAtPosition.maxBerryStorage.ToString();
		        break;
	        case BuildingType.Inventory :
		        descriptionBuilding.text = "Solide, spacieux et toujours un peu poussiéreux, l’entrepôt est le gardien silencieux de vos richesses. C’est là que les ressources sont soigneusement empilées, triées, puis oubliées… jusqu’à ce qu’on en ait désespérément besoin. Il fait le lien entre production et distribution, tout en servant parfois de repaire secret pour une sieste rapide entre deux livraisons.";
		        descriptionBuilding.text += "\n\n";
		        break;
	        case BuildingType.WoodCutter :
		        descriptionBuilding.text = "Ici, le bois chante… ou plutôt crie sous les lames affûtées des travailleurs. La scierie transforme les troncs bruts en planches bien droites, prêtes à bâtir l’avenir. Ça cogne, ça scie, ça sent bon le pin et la sueur. Sans elle, pas de maisons, pas de meubles, pas de progrès — juste des arbres très intimidants.";
		        
		        break;
	        case BuildingType.StoneQuarry :
		        descriptionBuilding.text = "Un lieu de travail où la sueur et la poussière se mêlent à la détermination. La carrière de pierre est le cœur battant de votre ville, fournissant les matériaux nécessaires pour bâtir des structures solides. Les travailleurs s’affairent, brisant les roches avec des outils rudimentaires, transformant la nature brute en ressources précieuses. Chaque bloc extrait est un pas vers l’avenir.";
		        break;
        }

        // Update other UI elements with buildingAtPosition data
        // For example:
        // woodStorage.text = buildingAtPosition.woodStorage.ToString();
        // stoneStorage.text = buildingAtPosition.stoneStorage.ToString();
        // etc.
    }
    
    
   





}
