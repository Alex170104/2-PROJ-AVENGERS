using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    public float scrollSpeed = 50f; // Pixels par seconde

    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        rectTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
    }
}