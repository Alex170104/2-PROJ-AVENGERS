using UnityEngine;

public class PanelCredits : MonoBehaviour
{
    public GameObject panelCredits;
    public CreditsScroller creditsScroller;
    private RectTransform rectTransform;

    void Start()
    {
        CloseCredits();
    }

    public void OpenCredits()
    {
        panelCredits.gameObject.SetActive(true);

        foreach (Transform child in panelCredits.transform)
        {
            child.gameObject.SetActive(true);
            creditsScroller.ResetPosition();

        }
    }
    public void CloseCredits()
    {
        panelCredits.gameObject.SetActive(false);

        foreach (Transform child in panelCredits.transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseCredits();
        }
    }


}