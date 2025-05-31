using System;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI; 

public class buttonBuilding : MonoBehaviour
{
        public string buildingChoose;
        public string filter=null;
        public bool isActive=false;
        public GameObject popUpCout;
        private Button uiButton;
        private Image buttonImage;
        private Building building;

		[SerializeField] private Building woodCutterData;
    	[SerializeField] private Building stoneQuarryData;
    	[SerializeField] private Building farmBerryData;
    	[SerializeField] private Building inventoryData;
    	[SerializeField] private Building houseData;
    	[SerializeField] private Building marketPlaceData;
    	[SerializeField] private Building wellData;
    	[SerializeField] private Building forgeryData;
    	[SerializeField] private Building wheatFarmData;
    	[SerializeField] private Building inConstructionData;
    	[SerializeField] private Building mineralQuerryData;
    	[SerializeField] private Building windMillData;
    	[SerializeField] private Building henHouseData;
    	[SerializeField] private Building cowData;
    	[SerializeField] private Building pigPenData;
    	[SerializeField] private Building pathData;
    	[SerializeField] private Building ladderData;
    	[SerializeField] private Building millData;
    	[SerializeField] private Building chickencoopData;
	    
	    private Dictionary<string, Building> buildingDictionary;
	    [SerializeField] private TextMeshProUGUI popUpText;

        
        private void Awake()
        {
            uiButton = GetComponent<Button>();
            buttonImage = GetComponent<Image>();
        }

        private void Start()
        {
            SetActive(isActive);
            popUpCout.SetActive(false);
            InitializeBuildingDictionary();
			
        }

        private void Update()
        {
                SetActive(isActive);
        }

        public void build()
        { 
                MapManager infoButton = FindObjectOfType<MapManager>(); 
                infoButton.Initialize(buildingChoose.ToLower());
        }
        public void SetActive(bool active)
        {
                isActive = active;

                if (uiButton != null)
                {
                        uiButton.interactable = active; // désactive le clic
                }

                if (buttonImage != null)
                {
                        Color color = buttonImage.color;
                        color.a = active ? 1f : 0.5f; // rend plus transparent si inactif
                        buttonImage.color = color;
                }
        }




		private void InitializeBuildingDictionary()
		{
			buildingDictionary = new Dictionary<string, Building>(StringComparer.OrdinalIgnoreCase)
			{
			    { "woodcutter", woodCutterData },
			    { "stonequarry", stoneQuarryData },
			    { "farmberry", farmBerryData },
			    { "inventory", inventoryData },
			    { "house", houseData },
			    { "marketplace", marketPlaceData },
			    { "water", wellData },
			    { "forgery", forgeryData },
			    { "wheatfarm", wheatFarmData },
			    { "inconstruction", inConstructionData },
			    { "mineralquerry", mineralQuerryData },
			    { "windmill", windMillData },
			    { "henhouse", henHouseData },
			    { "cow", cowData },
			    { "pigpen", pigPenData },
			    { "path", pathData },
			    { "ladder", ladderData },
			    { "mill", millData },
			    { "chickencoop", chickencoopData }
			};
		}

		private Building GetBuildingFromChoose(string key)
		{
			Debug.LogError(key);
		    if (buildingDictionary.TryGetValue(key.ToLower(), out var b))
		        return b;
		    
		    return null;
		}

        
		
		public void ShowPopUpCout()
		{
			if (!isActive)
			{
				return;
			}
			if (popUpCout == null || popUpText == null)
			{
				Debug.LogWarning("PopUpCout ou popUpText n'est pas assigné dans l'inspecteur.");
				return;
			}

			popUpCout.SetActive(true);
			Transform parent = popUpCout.transform;
			
			foreach (Transform child in popUpCout.transform)
			{
			    child.gameObject.SetActive(true);
			}
			
    
			building = GetBuildingFromChoose(buildingChoose.Trim().ToLower());

			if (building == null)
			{
				popUpText.text = $"<b>Bâtiment inconnu :</b> {buildingChoose}";
				return;
			}

			var resourceDict = building.ResourcesRequiredForConstruction;
			if (resourceDict == null || resourceDict.Count == 0)
			{
				popUpText.text = "<b>Aucune ressource requise.</b>";
				return;
			}
			

			string displayText = $"<b>Coût de construction {building.name} :</b>\n";
					
			foreach (var kvp in resourceDict)
			{
				switch (kvp.Key)
				{
					case ResourceType.Wood:
						displayText += $"Bois : {kvp.Value}\n";
						break;
					case ResourceType.Stone:
						displayText += $"Pierre : {kvp.Value}\n";
						break;
					case ResourceType.Iron:
						displayText += $"Fer : {kvp.Value}\n";
						break;
				}
				
			}

			popUpText.text = displayText;
		}


        
        public void HidePopUpCout()
        {
            if (popUpCout != null)
            {
                    popUpCout.SetActive(false);
            }
            else
            {
                    Debug.LogWarning("PopUpCout is not assigned in the inspector.");
            }
    }
}
