using UnityEngine;
using UnityEngine.UI;

public class CustomSliderVisual : MonoBehaviour
{
    public Slider slider; // Ton slider
    public Image displayImage; // L'image qui va changer
    public Sprite[] sliderSprites; // Tes 7 sprites de remplissage
    public float minValue = -80f; 
    public float maxValue = 20f; // Valeur maximale du slider

    void Start()
    {
        slider.onValueChanged.AddListener(UpdateImage);
        UpdateImage(slider.value); // Pour initialiser correctement au départ
    }

    void UpdateImage(float value)
    {
        // Remap la valeur de [-80, 0] vers [0, 1]
        float normalizedValue = Mathf.InverseLerp(minValue, maxValue, value);
        
        int index = Mathf.FloorToInt(normalizedValue * (sliderSprites.Length - 1));
        index = Mathf.Clamp(index, 0, sliderSprites.Length - 1);
        
        displayImage.sprite = sliderSprites[index];
    }
}