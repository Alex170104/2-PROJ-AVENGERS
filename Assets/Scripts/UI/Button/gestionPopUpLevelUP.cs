using UnityEngine;

public class gestionPopUpLevelUP : MonoBehaviour
{
    public GameObject popUp;
    void Start()
    {
        if (popUp != null)
        {
            popUp.SetActive(false);
        }
    }
    
    public void OpenPopUp()
    {
        if (popUp != null)
        {
            popUp.SetActive(true);
        }
    }
    public void ClosePopUp()
    {
        if (popUp != null)
        {
            popUp.SetActive(false);
        }
    }

    public void setText(string text)
    {
        if (popUp != null)
        {
            var textComponent = popUp.GetComponentInChildren<UnityEngine.UI.Text>();
            if (textComponent != null)
            {
                textComponent.text = text;
            }
        }
    }
}
