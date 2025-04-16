using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonTextColorChanger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI buttonText;
    public Outline outline;

    public Color normalColor = Color.white;
    public Color hoverColor;
    
    public float hoverScale = 1.1f;

    private Vector3 originalScale;

    public void Start()
    {
        originalScale = transform.localScale;
        buttonText.color = normalColor;

        // Parse hex color #F9BB2B
        Color tempColor;
        if (ColorUtility.TryParseHtmlString("#F9BB2B", out tempColor))
        {
            hoverColor = tempColor;
        }
        else
        {
            hoverColor = Color.yellow; // fallback
        }
        
    }
    

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.color = hoverColor;
        transform.localScale = originalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        buttonText.color = normalColor;
        transform.localScale = originalScale;
    }
}