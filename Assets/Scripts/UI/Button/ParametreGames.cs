using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ParametreGames : MonoBehaviour
{
    public GameObject panelOptions;
    public GameObject panelParametres;
    public GameObject panelButtonsOptions;
    public TextMeshProUGUI titreOptions;
    public GameObject popUpSaveGame;
    
    private string fileName = "docUtilisateur.pdf";

    void Start()
    {
        titreOptions.text = "Options";
        CloseOptions();
        CloseParametres();
        ClosePopUpSaveGame();
    }

    public void OpenOptions()
    {
        panelOptions.gameObject.SetActive(true);

        foreach (Transform child in panelOptions.transform)
        {
            child.gameObject.SetActive(true);
        }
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
    public void OpenParametres()
    {
        panelParametres.gameObject.SetActive(true);

        foreach (Transform child in panelParametres.transform)
        {
            child.gameObject.SetActive(true);
        }
        CloseButtonsOptions();
        titreOptions.text = "Paramètres";
    }
    public void CloseParametres()
    {
        panelParametres.gameObject.SetActive(false);

        foreach (Transform child in panelParametres.transform)
        {
            child.gameObject.SetActive(false);
        }
        OpenButtonsOptions();
        titreOptions.text = "Options";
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
        CloseParametres();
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
        CloseParametres();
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