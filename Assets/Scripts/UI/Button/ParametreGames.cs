using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ParametreGames : MonoBehaviour
{
    public GameObject panelOptions;
    public GameObject panelButtonsOptions;
    public TextMeshProUGUI titreOptions;
    public GameObject popUpSaveGame;
    public buttonTime buttonTime;
    
    private string fileName = "docUtilisateur.pdf";

    void Start()
    {
        titreOptions.text = "Options";
        CloseOptions();
        ClosePopUpSaveGame();
    }
    
    

    public void OpenOptions()
    {
        panelOptions.gameObject.SetActive(true);

        foreach (Transform child in panelOptions.transform)
        {
            child.gameObject.SetActive(true);
        }

        buttonTime.NormalSpeed();

    }
    public void CloseOptions()
    {
        panelOptions.gameObject.SetActive(false);

        foreach (Transform child in panelOptions.transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    public void OpenPopUPSaveGame()
    {
        popUpSaveGame.SetActive(true);
    }
    public void ClosePopUpSaveGame()
    {
        popUpSaveGame.SetActive(false);
    }
    
    public void OpenButtonsOptions()
    {
        panelButtonsOptions.gameObject.SetActive(true);

        foreach (Transform child in panelButtonsOptions.transform)
        {
            child.gameObject.SetActive(true);
        }
    }
    public void CloseButtonsOptions()
    {
        panelButtonsOptions.gameObject.SetActive(false);

        foreach (Transform child in panelButtonsOptions.transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    public void returnToMainMenuWithSave()
    {
        CloseOptions();
        
        CloseButtonsOptions();
        CloseButtonsOptions();
        ClosePopUpSaveGame();
        var saveManager = FindObjectOfType<SaveManager>();
        if (saveManager != null)
        {
            saveManager.SaveAllToJson();
        }
        SceneManager.LoadScene("MenuScene");
    }

    public void returnToMainMenu()
    {
        CloseOptions();
        CloseButtonsOptions();
        CloseButtonsOptions();
        ClosePopUpSaveGame();
        SceneManager.LoadScene("MenuScene");
    }
    
    public void OpenPDF()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, fileName);
        Application.OpenURL(filePath);
    }
}