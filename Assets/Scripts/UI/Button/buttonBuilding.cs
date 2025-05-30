using System;
using System.Linq;
using Scripts;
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
        
        private void Awake()
        {
                uiButton = GetComponent<Button>();
                buttonImage = GetComponent<Image>();
        }

        private void Start()
        {
                SetActive(isActive);
                popUpCout.SetActive(false);
                building = FindObjectOfType<Building>();
                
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
        
        public void ShowPopUpCout()
        {
            if (popUpCout != null)
            {
                popUpCout.SetActive(true);
                
                if (building == null)
                {
                        Debug.LogWarning("building est null.");
                        return;
                }
                if (building.ResourcesRequiredForConstruction != null)
                {
                        Debug.Log("ResourcesRequiredForConstruction n'est pas null.");
                    foreach (var kvp in building.ResourcesRequiredForConstruction)
                    {
                        Debug.Log($"Ressource : {kvp.Key} - Quantité : {kvp.Value}");
                    }
                }
                else
                {
                    Debug.LogWarning("buildingInstance ou ResourcesRequiredForConstruction est null.");
                }
            }
            else
            {
                Debug.LogWarning("PopUpCout is not assigned in the inspector.");
            }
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
