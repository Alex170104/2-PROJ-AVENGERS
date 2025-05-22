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
        isWindowOpen = !isWindowOpen; 
        windowQuete.SetActive(isWindowOpen); 
        Debug.Log("Le bouton 1 a été cliqué !");
            
        foreach (Transform child in windowQuete.transform)
        {
            child.gameObject.SetActive(isWindowOpen);
        }
        windowDetailsQuete.gameObject.SetActive(false);
        
        
            
    }
        
    //si vous voulez rajoutez des boutons specifiques
    //ecrire fonction ici
        

        
        
}