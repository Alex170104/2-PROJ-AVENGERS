using UnityEngine;
using UnityEngine.SceneManagement;

public class buttonActionnerMenu :MonoBehaviour
{
    public void startGame()
    {
        Debug.Log("La partie viens de commencer");
        SceneManager.LoadScene("SampleScene");
    }
    public void optionsMenu()
    {
        Debug.Log("Lemenu");
    }
        
    public void quitGame()
    {
        Debug.Log("Le jeu va se fermer");
        Application.Quit();
    }
}
