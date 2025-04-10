using UnityEngine;
using UnityEngine.SceneManagement;

public class buttonActionnerMenu :MonoBehaviour
{
    public GameObject optionsWindow;
    
    void Start()
    {
        optionsWindow.SetActive(false);
        Screen.fullScreen = true;
    }
    public void startGame()
    {
        Debug.Log("La partie viens de commencer");
        SceneManager.LoadScene("SampleScene");
    }
    public void optionsMenu()
    {
        optionsWindow.SetActive(true);
        Debug.Log("Lemenu");
    }
    public void closeOptionsMenu()
    {
        optionsWindow.SetActive(false);
        Debug.Log("Le menu a été fermé");
    }
        
    public void quitGame()
    {
        Debug.Log("Le jeu va se fermer");
        Application.Quit();
    }
}
