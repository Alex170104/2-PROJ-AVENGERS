using UnityEngine;

public class ParametreGames : MonoBehaviour
{
    public GameObject panelSettings;

    void Start()
    {
        CloseSettings();
    }

    public void OpenSettings()
    {
        panelSettings.gameObject.SetActive(true);

        foreach (Transform child in panelSettings.transform)
        {
            child.gameObject.SetActive(true);

        }
    }
    public void CloseSettings()
    {
        panelSettings.gameObject.SetActive(false);

        foreach (Transform child in panelSettings.transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    


}