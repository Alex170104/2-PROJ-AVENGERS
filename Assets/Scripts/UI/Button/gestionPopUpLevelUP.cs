using TMPro;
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
            var tmpComponent = popUp.GetComponentInChildren<TextMeshProUGUI>();
            if (tmpComponent != null)
            {
                tmpComponent.text = text;
            }
        }
    }
}
