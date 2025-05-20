using System;
using UnityEngine;
using UnityEngine.UI; 

public class buttonBuilding : MonoBehaviour
{
        public string buildingChoose;
        public string filter=null;
        public bool isActive=false;
        private Button uiButton;
        private Image buttonImage;
        private void Awake()
        {
                uiButton = GetComponent<Button>();
                buttonImage = GetComponent<Image>();
        }

        private void Start()
        {
                SetActive(isActive);
        }

        private void Update()
        {
                SetActive(isActive);
        }

        public void build()
        { 
                MapManager infoButton = FindObjectOfType<MapManager>(); 
                infoButton.Initialize(buildingChoose.ToLower());
    
                Debug.Log("Le bouton campfire a été cliqué !");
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
}