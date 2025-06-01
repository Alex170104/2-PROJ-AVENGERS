using UnityEngine;
using UnityEngine.SceneManagement;

public class buttonActionnerMenu :MonoBehaviour
{
    public GameObject optionsWindow;
    public GameObject screenBegin;
    public GameObject panelStartGame;
    
    void Start()
    {
        screenBegin.SetActive(true);
        optionsWindow.SetActive(false);
        panelStartGame.SetActive(false);
        // Screen.fullScreen = true;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            screenBegin.SetActive(false);
            Debug.Log("Clic gauche détecté !");
        }
    }
    public void openStartGamePanel()
    {
        panelStartGame.SetActive(true);
        Debug.Log("Le panel de démarrage du jeu est ouvert");
    }
    public void closeStartGamePanel()
    {
        panelStartGame.SetActive(false);
        Debug.Log("Le panel de démarrage du jeu est fermé");
    }
    public void startGame()
    {
        Debug.Log("La partie viens de commencer");
        GameLoader.loadSaveOnStart = false;
        SceneManager.LoadScene("SampleScene");
        
    }
    public void startLoadGame()
    {
        Debug.Log("La partie viens de commencer");
        GameLoader.loadSaveOnStart = true;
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
