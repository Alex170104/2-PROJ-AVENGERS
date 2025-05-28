using UnityEngine;

public class gestionPopUpLevelUP : MonoBehaviour
{
    public GameObject popUp;
    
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
}
