using UnityEngine;
using UnityEngine.SceneManagement;

public class buttonActionner : MonoBehaviour
{       
        //Button 1
        public GameObject window; 
        private bool isWindowOpen = false;
        
        void Start()
        {
            window.SetActive(isWindowOpen);
        }
        
        public void ButtonConstruire()
        {
            isWindowOpen = !isWindowOpen; 
            window.SetActive(isWindowOpen); 
            Debug.Log("Le bouton 1 a été cliqué !");
            
            foreach (Transform child in window.transform)
            {
                child.gameObject.SetActive(isWindowOpen);
            }
            
        }
        
        //si vous voulez rajoutez des boutons specifiques
        //ecrire fonction ici
        

        
        
}
        

    

