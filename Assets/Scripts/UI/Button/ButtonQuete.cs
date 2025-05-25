using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ButtonQuete : MonoBehaviour
{       
    //Button 1
    public GameObject windowQuete;
    public GameObject windowDetailsQuete;
    private bool isWindowOpen = false;
    private QuestManager questManager;

        
    void Start()
    {
        questManager = FindObjectOfType<QuestManager>();
        windowQuete.SetActive(isWindowOpen);
        windowDetailsQuete.SetActive(isWindowOpen);
    }
        
    public void OpenQuete()
    {
        windowQuete.SetActive(true); 
        Debug.Log("Le bouton 1 a été cliqué !");
            
        foreach (Transform child in windowQuete.transform)
        {
            child.gameObject.SetActive(true);
        }
        windowDetailsQuete.gameObject.SetActive(false);
        
    
            
    }
	public void CloseQuete()
    {
        windowQuete.SetActive(false);  
        Debug.Log("Le bouton 2 a été cliqué !");
            
        foreach (Transform child in windowQuete.transform)
        {
            child.gameObject.SetActive(false);
        }
        
        
    }
        
    //si vous voulez rajoutez des boutons specifiques
    //ecrire fonction ici
        

        
        
}