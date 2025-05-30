using UnityEngine;
using UnityEngine.UI;

public class AutoScroller : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float scrollSpeed = 0.05f;

    void Update()
    {
        if (scrollRect != null && scrollRect.verticalNormalizedPosition > 0f)
        {
            scrollRect.verticalNormalizedPosition -= scrollSpeed * Time.deltaTime;
        }
    }
}