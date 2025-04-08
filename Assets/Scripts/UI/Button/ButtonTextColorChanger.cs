using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonTextColorChanger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI buttonText;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.red;
    public float hoverScale = 1.1f;
    private Vector3 originalScale;

    public void Start()
    {
        originalScale = transform.localScale;
        buttonText.color = normalColor;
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