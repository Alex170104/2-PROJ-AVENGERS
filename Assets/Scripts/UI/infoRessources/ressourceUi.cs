using System;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using Worker;

public class ressourceUi : MonoBehaviour
{
   [Header("global")]
   public TextMeshProUGUI textWorker;
   public TextMeshProUGUI textBuilding;
   public TextMeshProUGUI textHouse;
   public TextMeshProUGUI textBerry;
   public TextMeshProUGUI textWater;
   public TextMeshProUGUI textBle;
   public TextMeshProUGUI textBacon;
   public TextMeshProUGUI textMilk;
   public TextMeshProUGUI textEgg;
   public TextMeshProUGUI textWood;
   public TextMeshProUGUI textStone;
   
   
   [Header("panel Inventory")]
   public GameObject panelInventory;
   
   
   [Header("batiments")]
   public GameObject panemBatiments;
   public TextMeshProUGUI marketPlace;
   public TextMeshProUGUI house;
   public TextMeshProUGUI woodCutter;
   public TextMeshProUGUI farmBerry;
   public TextMeshProUGUI inventory;
   public TextMeshProUGUI well;
   public TextMeshProUGUI stoneQuarry;
   public TextMeshProUGUI wrought;
   public TextMeshProUGUI mineralQuarry;
   public TextMeshProUGUI wheatFarm;
   public TextMeshProUGUI mill;
   public TextMeshProUGUI ChickenCoop;
   public TextMeshProUGUI pigPen;
   public TextMeshProUGUI cowPen;
   
   [Header("nourriture")]
   public GameObject panelNourriture;
   public TextMeshProUGUI berry;
   public TextMeshProUGUI water;
   public TextMeshProUGUI bread;
   public TextMeshProUGUI baconCakes;
   
   [Header("ressource")]
   public GameObject panelRessources;
   public TextMeshProUGUI wood;
   public TextMeshProUGUI stone;
   public TextMeshProUGUI iron;
   public TextMeshProUGUI gold;
   public TextMeshProUGUI Diamond;
   public TextMeshProUGUI wheat;
   public TextMeshProUGUI milk;
   public TextMeshProUGUI egg;
   public TextMeshProUGUI bacon;
   
   [Header("outils")]
   public GameObject panelOutils;
   public TextMeshProUGUI toolWood;
   public TextMeshProUGUI toolStone;
   public TextMeshProUGUI toolIron;
   public TextMeshProUGUI toolGold;
   public TextMeshProUGUI toolDiamond;
   public TextMeshProUGUI toolAdamantium;
   
   [Header("manager")]
   public WorkerManager workerManager;
   public BuildingManager buildingManager;
   public RessourceManager ressourceManager;

   private void Start()
   {
      panelInventory.gameObject.SetActive(false);
   }
   
   public void OpenPanelInventory()
   {
      panelInventory.gameObject.SetActive(true);
      buttonBatiment();
   }
   public void ClosePanelInventory()
   {
      panelInventory.gameObject.SetActive(false);
      
   }

   private void Update()
   {
      textWorker.text = workerManager.workers.Count.ToString();
      textBuilding.text = buildingManager.buildings
          .Where(b => b != null && b.GetComponent<BuildingInstance>() != null
              && b.GetComponent<BuildingInstance>().building.type != BuildingType.InConstruction
              && b.GetComponent<BuildingInstance>().building.type != BuildingType.Path
              && b.GetComponent<BuildingInstance>().building.type != BuildingType.Ladder)
          .Count().ToString();
      textHouse.text = ressourceManager.housesList.Length.ToString();
      textBerry.text = ressourceManager.GetResourceCount(ResourceType.Berry).ToString();  
      textWater.text = ressourceManager.GetResourceCount(ResourceType.Water).ToString();
      textBle.text = ressourceManager.GetResourceCount(ResourceType.Wheat).ToString();
      textBacon.text = ressourceManager.GetResourceCount(ResourceType.Baccon).ToString();
      textMilk.text = ressourceManager.GetResourceCount(ResourceType.Milk).ToString();
      textEgg.text = ressourceManager.GetResourceCount(ResourceType.Egg).ToString();
      textWood.text = ressourceManager.GetResourceCount(ResourceType.Wood).ToString();
      textStone.text = ressourceManager.GetResourceCount(ResourceType.Stone).ToString();
      

   }
   
   

   public void buttonBatiment()
   {
      panemBatiments.SetActive(true);
      panelNourriture.SetActive(false);
      panelRessources.SetActive(false);
      panelOutils.SetActive(false);
      
      marketPlace.text = "Place d'echange : " + ressourceManager.marketPlace.Length;
      house.text = "Maison : " + ressourceManager.housesList.Length;
      woodCutter.text = "Scierie : " + ressourceManager.woodCuttersList.Length;
      farmBerry.text = "Ferme de baies : " + ressourceManager.berryFarmsList.Length;
      inventory.text = "Entrepot : " + ressourceManager.inventoriesList.Length;
      well.text = "Puits : " + ressourceManager.wellList.Length;
      stoneQuarry.text = "Collecteur de pierre : " + ressourceManager.stoneQuarriesList.Length;
      wrought.text = "Forge : " + ressourceManager.forgesList.Length;
      mineralQuarry.text = "Carriere de minerai : " + ressourceManager.MineralQuarry.Length;
      wheatFarm.text = "Ferme de ble : " + ressourceManager.wheatFarmsList.Length;
      mill.text = "Moulin : " + ressourceManager.windMillsList.Length;
      ChickenCoop.text = "Poulailler : " + ressourceManager.henHousesList.Length;
      pigPen.text = "Porcherie : " + ressourceManager.pigPensList.Length;
      cowPen.text = "Etable à vache: " + ressourceManager.cowPensList.Length;
   }
   public void buttonNourriture()
   {
      panelNourriture.SetActive(true);
      panemBatiments.SetActive(false);
      panelRessources.SetActive(false);
      panelOutils.SetActive(false);
      
      berry.text = "Baies : "+ ressourceManager.GetResourceCount(ResourceType.Berry);
      water.text = "Eau : "+ ressourceManager.GetResourceCount(ResourceType.Water);
      bread.text = "Pain : "+ ressourceManager.GetResourceCount(ResourceType.Bread);
      baconCakes.text = "Gâteau aux lardons : "+ressourceManager.GetResourceCount(ResourceType.BaconCake);
   }

   public void buttonRessource()
   {
      panelRessources.SetActive(true);
      panemBatiments.SetActive(false);
      panelNourriture.SetActive(false);
      panelOutils.SetActive(false);
      
      wood.text = "Bois : " + ressourceManager.GetResourceCount(ResourceType.Wood);
      stone.text = "Pierre : " + ressourceManager.GetResourceCount(ResourceType.Stone);
      iron.text = "Fer : " + ressourceManager.GetResourceCount(ResourceType.Iron);
      gold.text = "Or : " + ressourceManager.GetResourceCount(ResourceType.Gold);
      Diamond.text = "Diamant : " + ressourceManager.GetResourceCount(ResourceType.Diamond);
      wheat.text = "Blé : " + ressourceManager.GetResourceCount(ResourceType.Wheat);
      milk.text = "Lait : " + ressourceManager.GetResourceCount(ResourceType.Milk);
      egg.text = "Oeuf : " + ressourceManager.GetResourceCount(ResourceType.Egg);
      bacon.text = "Lardons : " + ressourceManager.GetResourceCount(ResourceType.Baccon);
   }
   
   public void buttonTools()
   {
      panelOutils.SetActive(true);
      panemBatiments.SetActive(false);
      panelNourriture.SetActive(false);
      panelRessources.SetActive(false);
      
      toolWood.text = "Outil en bois : " + ressourceManager.GetResourceCount(ResourceType.ToolWood);
      toolStone.text = "Outil en pierre : " + ressourceManager.GetResourceCount(ResourceType.ToolStone);
      toolIron.text = "Outil en fer : " + ressourceManager.GetResourceCount(ResourceType.ToolIron);
      toolGold.text = "Outil en or : " + ressourceManager.GetResourceCount(ResourceType.ToolGold);
      toolDiamond.text = "Outil en diamant : " + ressourceManager.GetResourceCount(ResourceType.ToolDiamond);
      toolAdamantium.text = "Outil en adamantium : " + ressourceManager.GetResourceCount(ResourceType.ToolAdamantium);
   }
}
