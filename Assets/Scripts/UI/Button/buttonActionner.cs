using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class buttonActionner : MonoBehaviour
{       
        //Button 1
        public GameObject window; 
        private bool isWindowOpen = false;
        public Button buttonSouris;
        
        void Start()
        {
            window.SetActive(isWindowOpen);
        }
        
        public void ButtonConstruire()
        {
            isWindowOpen = !isWindowOpen; 
            window.SetActive(isWindowOpen); 
            
            foreach (Transform child in window.transform)
            {
                child.gameObject.SetActive(isWindowOpen);
            }
            if (!isWindowOpen)
            {
                buttonSouris.onClick.Invoke();
            }
            
        }
        
        //si vous voulez rajoutez des boutons specifiques
        //ecrire fonction ici
        

        
        
}
        

    

