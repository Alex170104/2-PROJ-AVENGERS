using System.Collections;
using UnityEngine;

public class screenLoading : MonoBehaviour
{
    public GameObject loadingScreen;
    
    void Start()
    {
        loadingScreen.SetActive(true);
        StartCoroutine(WaitFiveSeconds());
    }
    
    public IEnumerator WaitFiveSeconds()
    {
        yield return new WaitForSeconds(5f);
        loadingScreen.SetActive(false);
    }
}