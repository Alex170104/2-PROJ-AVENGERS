using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    public float scrollSpeed = 30f;
    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        rectTransform.anchoredPosition += new Vector2(0, scrollSpeed * Time.deltaTime);
    }
    public void ResetPosition()
    {
        rectTransform.anchoredPosition = new Vector2(0,-2500);
    }

}