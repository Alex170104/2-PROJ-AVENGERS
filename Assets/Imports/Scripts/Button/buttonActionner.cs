using UnityEngine;


public class buttonActionner : MonoBehaviour
{       
        //Button 1
        public GameObject window; 
        private bool isWindowOpen = false;
        
        void Start()
        {
            window.SetActive(isWindowOpen);
        }
        
        public void Button1Action()
        {
            isWindowOpen = !isWindowOpen; 
            window.SetActive(isWindowOpen); 
            Debug.Log("Le bouton 1 a été cliqué !");
            
            foreach (Transform child in window.transform)
            {
                child.gameObject.SetActive(isWindowOpen);
            }
            
        }

        public void campFire()
        {
            MapManager testObject = FindObjectOfType<MapManager>(); 

            if (testObject.getEditMod()) return; // Empêche l'activation si déjà actif

            testObject.setEditMod(true); // Active le mode avant de poser
            testObject.Initialize("fireCamp");
    
            Debug.Log("Le bouton 2 a été cliqué !");
        }

    
}
