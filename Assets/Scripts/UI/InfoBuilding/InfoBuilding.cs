
using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using UnityEngine;
using Scripts.PRODUCTION_Buildings;
using TMPro;
using UnityEditor;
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
    
    
    
    [Header("house")]
    public GameObject house;
    
    [Header("berry farm")]
    public GameObject berryFarm;
    public TextMeshProUGUI berryFarmStock;
    
    [Header("wood cutter")]
    public GameObject woodCutter;
    public TextMeshProUGUI woodCutterStock;
    
    [Header("stone quarry")]
    public GameObject stoneQuarry;
    public TextMeshProUGUI stoneQuarryStock;
    
    [Header("well")]
    public GameObject well;
    public TextMeshProUGUI wellStock;
    
    [Header("forgery")]
	public GameObject forgery;
	public TextMeshProUGUI toolWoodForgery;
	public TextMeshProUGUI toolStoneForgery;
	public TextMeshProUGUI toolIronForgery;
	public TextMeshProUGUI toolGoldForgery;
	public TextMeshProUGUI toolDiamondForgery;
	public TextMeshProUGUI toolAdamantiumForgery;
	
	[Header("mineral querry")]
	public GameObject mineralQuarry;
	public TextMeshProUGUI ironStock;
	public TextMeshProUGUI goldStock;
	public TextMeshProUGUI diamondStock;
	
	[Header("wheat farm")]
	public GameObject wheatFarm;
	public TextMeshProUGUI wheatFarmStock;
	
	[Header ("mill")]
    public GameObject mill;
    public TextMeshProUGUI breadStock;
    public TextMeshProUGUI baconCakeStock;
    
    [Header ("hen house")]
    public GameObject henHouse;
    public TextMeshProUGUI eggStock;
    
    [Header ("cow pen")]
    public GameObject cowPen;
    public TextMeshProUGUI milkStock;
    
    [Header("pig pen")]
    public GameObject pigPen;
    public TextMeshProUGUI baconStock;
    

    [Header("button")] 
    public GameObject buttonDestroy;
    public GameObject buttonUpdate;
    public GameObject buttonReplace;
    
    [Header("popUp")]
    public GameObject popUpDestroyBuilding;
    public GameObject popUpUpdateBuilding;
    public TextMeshProUGUI popUpUpdateBuildingText;
    
    [Header("tool")]
    public GameObject tool;
    public GameObject toolWoodUse;
    public GameObject toolGoldUse;
    public GameObject toolStoneUse;	
    public GameObject toolIronUse;
    public GameObject toolDiamondUse;
    public GameObject toolAdamantiumUse;
    // public TextMeshProUGUI toolUsetext;
    public void ButtonDestroyBuilding()
    {
        BuildingManager manager = FindObjectOfType<BuildingManager>();
        if (manager != null)
        {
            manager.DestroyBuilding(buildingAtPosition);
            isPanelOpen = false;
            infoBuildingPrefab.SetActive(isPanelOpen);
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
	
	public void openPopUpUpdateBuilding()
	{
		popUpUpdateBuilding.SetActive(true); 
	}

	public void closePopUpUpdateBuilding()
	{
		popUpUpdateBuilding.SetActive(false);
	}
	

	public void ButtonReplaceBuilding()
	{
		BuildingManager manager = FindObjectOfType<BuildingManager>();
		if (manager != null)
		{
			manager.DetectReplaceBuilding(buildingAtPosition);
			isPanelOpen = false;
			infoBuildingPrefab.SetActive(isPanelOpen);
		}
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
	    closePopUpUpdateBuilding();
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
	    buttonDestroy.SetActive(true);
	    buttonUpdate.SetActive(true);
	    
	    marketPlace.SetActive(false);
	    house.SetActive(false);
	    berryFarm.SetActive(false);
        woodCutter.SetActive(false);
        stoneQuarry.SetActive(false);
        well.SetActive(false);
        forgery.SetActive(false);
        mineralQuarry.SetActive(false);
        wheatFarm.SetActive(false);
        mill.SetActive(false);
        henHouse.SetActive(false);
        cowPen.SetActive(false);
        pigPen.SetActive(false);
        
        tool.SetActive(false);
        toolWoodUse.SetActive(false);
        toolStoneUse.SetActive(false);
        toolIronUse.SetActive(false);
        toolGoldUse.SetActive(false);
        toolDiamondUse.SetActive(false);
        toolAdamantiumUse.SetActive(false);
	    
        levelBuilding.text="niv."+buildingAtPosition.level.ToString();
        float multiplier = Mathf.Pow(2, buildingAtPosition.level - 1);
        
        switch (buildingAtPosition.building.type)
        {
	        case BuildingType.House:
		        house.SetActive(true);
		        levelBuilding.text = "";
		        buttonUpdate.SetActive(false);
		        nameBuilding.text = "Maison";
		        descriptionBuilding.text = "Un toit, quatre murs, et l’espoir d’un lendemain meilleur. Cette habitation modeste accueille les premiers habitants de votre cite. C’est ici que naissent les reves, les familles... et parfois les embouteillages de poussettes. Plus votre ville grandit, plus ces maisons deviennent le coeur battant de la vie quotidienne.";
		        specialInfoBuilding.text = "Habitant (" + buildingAtPosition.currentPopulation+"/" + buildingAtPosition.building.maxPopulation + ") : ";
		        for (int i = 0; i <buildingAtPosition.currentPopulation; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        marketPlace.SetActive(false);
				break;
	        case BuildingType.MarketPlace:
		        marketPlace.SetActive(true);
		        buttonDestroy.SetActive(false);
		        buttonUpdate.SetActive(false);
		        levelBuilding.text="";
		        nameBuilding.text = "Place d'echange";
		        descriptionBuilding.text = "Veritable carrefour de la vie urbaine, cette place bourdonne d’activite du lever au coucher du soleil. C’est ici que les travailleurs partagent un repas, que les ressources circulent, et que les potins vont plus vite que les charrettes. Entre cris de marchands et rires d’ouvriers, cette place est l’ame vivante de votre cite — un lieu ou tout passe... surtout les baies.";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerMarketPlaceRequired+") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text+="\n\nRessources stockees :";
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
		        ToolWood.text=buildingAtPosition.InventoryStorage[ResourceType.ToolWood].ToString();
				Water.text=buildingAtPosition.InventoryStorage[ResourceType.Water].ToString();
		        Wheat.text=buildingAtPosition.InventoryStorage[ResourceType.Wheat].ToString();
		        Wood.text=buildingAtPosition.InventoryStorage[ResourceType.Wood].ToString();
		        Bread.text=buildingAtPosition.InventoryStorage[ResourceType.Bread].ToString();
		        break;
	        case BuildingType.FarmBerry:
		        berryFarm.SetActive(true);
		        nameBuilding.text = "Ferme à baies";
		        descriptionBuilding.text = "Des rangées de buissons bien dodus, un parfum sucré dans l’air et des doigts tout rouges en fin de journée. La ferme à baies fournit une source de nourriture simple mais précieuse, idéale pour nourrir les travailleurs affamés. Les baies ne se contentent pas de remplir les ventres : elles remplissent aussi les paniers, les marchés… et parfois les poches des gourmands.";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerFarmBerryRequired + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nBaies stockées : ";
		        berryFarmStock.text = buildingAtPosition.InventoryStorage[ResourceType.Berry].ToString();
		        
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";
		        
		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        

		        
		        
		        break;
	        case BuildingType.Inventory :
		        marketPlace.SetActive(true);
		        buttonUpdate.SetActive(false);
		        nameBuilding.text = "Entrepot";
		        descriptionBuilding.text = "Solide, spacieux et toujours un peu poussiereux, l’entrepot est le gardien silencieux de vos richesses. C’est la que les ressources sont soigneusement empilees, triees, puis oubliees… jusqu’a ce qu’on en ait desesperement besoin. Il fait le lien entre production et distribution, tout en servant parfois de repaire secret pour une sieste rapide entre deux livraisons.";
		        specialInfoBuilding.text="\n\nRessources stockees :";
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
		        ToolWood.text=buildingAtPosition.InventoryStorage[ResourceType.ToolWood].ToString();
		        Water.text=buildingAtPosition.InventoryStorage[ResourceType.Water].ToString();
		        Wheat.text=buildingAtPosition.InventoryStorage[ResourceType.Wheat].ToString();
		        Wood.text=buildingAtPosition.InventoryStorage[ResourceType.Wood].ToString();
		        Bread.text=buildingAtPosition.InventoryStorage[ResourceType.Bread].ToString();
		        break;
	        case BuildingType.WoodCutter :
		        woodCutter.SetActive(true);
		        nameBuilding.text = "Scierie";
		        descriptionBuilding.text = "Ici, le bois chante... ou plutot crie sous les lames affutees des travailleurs. La scierie transforme les troncs bruts en planches bien droites, pretes a batir l’avenir. Ça cogne, ça scie, ça sent bon le pin et la sueur. Sans elle, pas de maisons, pas de meubles, pas de progres... juste des arbres tres intimidants.";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerWoodCutterRequired + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nBois stockes : ";
		        woodCutterStock.text = buildingAtPosition.InventoryStorage[ResourceType.Wood].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
			        buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        
		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }

		        break;
	        case BuildingType.StoneQuarry :
		        stoneQuarry.SetActive(true);
		        nameBuilding.text = "Carrieres de pierre";
		        descriptionBuilding.text = "Un lieu de travail ou la sueur et la poussiere se melent a la determination. La carriere de pierre est le coeur battant de votre ville, fournissant les materiaux necessaires pour batir des structures solides. Les travailleurs s’affairent, brisant les roches avec des outils rudimentaires, transformant la nature brute en ressources precieuses. Chaque bloc extrait est un pas vers l’avenir.";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerStoneQuarryRequired + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nPierres stockees : ";
		        stoneQuarryStock.text = buildingAtPosition.InventoryStorage[ResourceType.Stone].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        
		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.Well :
		        well.SetActive(true);
		        nameBuilding.text = "Puits";
		        descriptionBuilding.text = "Un puits, c’est comme une bouteille d’eau geante pour votre ville. Il fournit de l’eau fraiche et pure, essentielle pour la survie et le bien-etre de vos habitants. Les travailleurs descendent dans les profondeurs pour puiser cette ressource vitale, garantissant que personne ne meurt de soif… sauf peut-etre les poissons qui se retrouvent accidentellement la.";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerWellRequired + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nLitres d'eau stockes : ";
		        wellStock.text = buildingAtPosition.InventoryStorage[ResourceType.Water].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        
	        case BuildingType.Forgery :
		        forgery.SetActive(true);
		        nameBuilding.text = "Forge";
		        descriptionBuilding.text ="Pas de grandes epees ni d’armures rutilantes ici mais juste l’essentiel : pelles, marteaux, et autres compagnons du quotidien. La forge à outils, c’est l’atelier des humbles heros de la ville, ceux qui construisent, réparent, et transpirent sans relache. On y entend le metal chanter sous la precision du geste, loin des fanfares mais proche de l’efficacite. Car sans bons outils, meme les plus grands projets finissent... en tas de cailloux branlants.";
		        specialInfoBuilding.text= "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerForgeRequired + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text+= "\nOutils stockes : ";
		        toolWoodForgery.text= buildingAtPosition.InventoryStorage[ResourceType.ToolWood].ToString();
		        toolStoneForgery.text= buildingAtPosition.InventoryStorage[ResourceType.ToolStone].ToString();
		        toolIronForgery.text= buildingAtPosition.InventoryStorage[ResourceType.ToolIron].ToString();
		        toolGoldForgery.text= buildingAtPosition.InventoryStorage[ResourceType.ToolGold].ToString();
		        toolDiamondForgery.text= buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond].ToString();
		        toolAdamantiumForgery.text= buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium].ToString();
		        
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";
				
		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.MineralQuerry:
		        mineralQuarry.SetActive(true);
		        nameBuilding.text = "Extracteur de minerais";
		        descriptionBuilding.text ="Grondement sourd, odeur de fer et mains tâchees de poussiere. L’extracteur de minerais creuse les entrailles de la terre pour en extirper ses secrets les plus bruts. Ici, pas de poesie, juste du bruit, des vibrations et des tonnes de cailloux à trier. Pourtant, chaque pepite arrachee au sol est une promesse : celle d’un clou forgé, d’un mur erige, d’un progres bien lourd. Ce n’est pas joli, mais c’est vital, comme un réveil à 5h du matin.";
		        specialInfoBuilding.text="Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerMineralQuarryRequired + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nMinerais stockes : ";
		        ironStock.text = buildingAtPosition.InventoryStorage[ResourceType.Iron].ToString();
		        goldStock.text = buildingAtPosition.InventoryStorage[ResourceType.Gold].ToString();
		        diamondStock.text = buildingAtPosition.InventoryStorage[ResourceType.Diamond].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.WheatFarm:
		        wheatFarm.SetActive(true);
		        nameBuilding.text = "Ferme de ble";
		        descriptionBuilding.text = "Des champs dores a perte de vue, le ble danse au gre du vent. La ferme de ble est le poumon nourricier de votre cite, fournissant la matiere premiere pour le pain et les gateaux. Les travailleurs s’affairent, plantant, recoltant, et parfois se roulant dans les champs pour celebrer une bonne recolte. C’est ici que commence l’histoire de chaque repas.";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerWheatFarmRequired + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nBles stockes : ";
		        wheatFarmStock.text = buildingAtPosition.InventoryStorage[ResourceType.Wheat].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.WindMill:
		        mill.SetActive(true);
		        nameBuilding.text = "Moulin";
		        descriptionBuilding.text = "Un moulin, c’est comme un mixeur geant pour le ble. Il transforme les grains en farine, prête à être petrie et cuite. Les ailes battent au rythme du vent, tandis que l’interieur tourne et ecrase les grains avec une precision presque magique. C’est ici que la magie opere, transformant la récolte en pain et en gateau aux lardons.";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerWindMill + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text += "\nRessources stockees : ";
		        breadStock.text = buildingAtPosition.InventoryStorage[ResourceType.Bread].ToString();
		        baconCakeStock.text = buildingAtPosition.InventoryStorage[ResourceType.BaconCake].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.HenHouse:
		        henHouse.SetActive(true);
		        nameBuilding.text = "Poulailler";
		        descriptionBuilding.text = "Un poulailler, c’est comme un spa pour les poules. Elles se prelassent, picorent, et pondent des oeufs frais tous les jours. Les travailleurs s’occupent de ces dames à plumes avec soin, veillant à ce qu’elles soient heureuses et productives. C’est ici que l'on trouve l'un des 3 ingrédients essentiels du gateau aux lardons...";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerHenHouse + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text+= "\nOeufs stockes : ";
		        eggStock.text = buildingAtPosition.InventoryStorage[ResourceType.Egg].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.CowPen:
		        cowPen.SetActive(true);
		        nameBuilding.text = "Etable a vache";
		        descriptionBuilding.text = "Une etable, c’est comme un hotel cinq etoiles pour les vaches. Elles y trouvent confort, nourriture et soins, tout en produisant du lait frais pour la ville. Les travailleurs s’occupent de ces dames à cornes avec amour, veillant à ce qu’elles soient heureuses et productives. C’est ici que l'on trouve l'un des 3 ingrédients essentiels du gateau aux lardons...";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerCowPen + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text+= "\nLitres de lait stockes : ";
		        milkStock.text = buildingAtPosition.InventoryStorage[ResourceType.Milk].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.PigPen:
		        pigPen.SetActive(true);
		        nameBuilding.text = "Porcherie";
		        descriptionBuilding.text = "Une porcherie, c’est comme un spa pour les cochons. Ils se prelassent, mangent, et produisent du lard pour la ville. Les travailleurs s’occupent de ces dames à groins avec soin, veillant à ce qu’elles soient heureuses et productives. C’est ici que l'on trouve l'un des 3 ingrédients essentiels du gateau aux lardons...";
		        specialInfoBuilding.text = "Travailleurs (" + buildingAtPosition.assignedWorkers.Count +"/" + buildingAtPosition.workerPigPen + ") : ";
		        for (int i = 0; i <buildingAtPosition.assignedWorkers.Count; i++)
		        {
			        specialInfoBuilding.text += "\n" + buildingAtPosition.assignedWorkers[i].name;
		        }
		        specialInfoBuilding.text+= "\nLardons stockes : ";
		        baconStock.text = buildingAtPosition.InventoryStorage[ResourceType.Baccon].ToString();
		        if( buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0 ||
		            buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0)
		        {
			        tool.SetActive(true);
			        toolWoodUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolWood] > 0);
			        toolStoneUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolStone] > 0);
			        toolIronUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolIron] > 0);
			        toolGoldUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolGold] > 0);
			        toolDiamondUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolDiamond] > 0);
			        toolAdamantiumUse.SetActive(buildingAtPosition.InventoryStorage[ResourceType.ToolAdamantium] > 0);

		        }
		        else
		        {
			        tool.SetActive(false);
		        }
		        popUpUpdateBuildingText.text = 
			        $"Amélioration du bâtiment\n\n" +
			        $"XP actuelle : {buildingAtPosition.currentXP}/{buildingAtPosition.xpToNextLevel}\n\n" +
			        $"Ressources nécessaires :\n\n";

		        foreach (var kvp in buildingAtPosition.ResourcesRequiredForUpgrade)
		        {
			        int cost = Mathf.CeilToInt(kvp.Value * multiplier);
			        popUpUpdateBuildingText.text += $"- {kvp.Key} : {cost}\n";
		        }
		        break;
	        case BuildingType.Path:
		        nameBuilding.text = "Chemin";
		        descriptionBuilding.text = "Un simple chemin, mais oh combien essentiel ! Il relie les batiments, guide les travailleurs et evite les flaques d’eau. Sans lui, la ville serait un véritable labyrinthe de boue et de confusion. C’est le fil invisible qui tisse le lien entre les habitants, leur permettant de se deplacer rapidement et efficacement.";
		        specialInfoBuilding.text = "Aucun travailleur assigne.";
		        buttonUpdate.SetActive(false);
		        break;
	        case BuildingType.Ladder:
		        nameBuilding.text = "Ladder";
		        descriptionBuilding.text="Une echelle, c’est comme un ascenseur manuel. Elle permet aux travailleurs d’acceder aux niveaux superieurs des batiments, de transporter des materiaux et de faire le grand écart entre les etages. C’est un outil simple mais essentiel pour la construction et l’entretien de votre ville. Sans elle, les ouvriers seraient coinces au rez-de-chaussee, a rever de hauteurs inaccessibles.";
		        specialInfoBuilding.text="Aucun travailleur assigne.";
		        buttonUpdate.SetActive(false);
		        buttonDestroy.SetActive(false);
		        break;
	        case BuildingType.InConstruction:
		        nameBuilding.text = "En construction";
		        descriptionBuilding.text = "Un chantier en cours, ou l’espoir et la sueur se melent pour donner naissance a un nouveau batiment. Les travailleurs s’affairent, transportant des materiaux, posant des fondations et elevant les murs. C’est ici que les reves prennent forme, brique par brique, sous le regard attentif du contremaitre.";
		        specialInfoBuilding.text = "";
		        levelBuilding.text = "";
		        buttonUpdate.SetActive(false);
		        buttonDestroy.SetActive(false);
		        buttonReplace.SetActive(false);
		        break;
        }

        // Update other UI elements with buildingAtPosition data
        // For example:
        // woodStorage.text = buildingAtPosition.woodStorage.ToString();
        // stoneStorage.text = buildingAtPosition.stoneStorage.ToString();
        // etc.
    }
    
    
   





}
