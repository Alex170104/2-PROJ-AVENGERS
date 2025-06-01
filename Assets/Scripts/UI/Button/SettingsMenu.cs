using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    public AudioMixer audioMixerMusique;
    public AudioMixer audioMixerSon;
    public TMP_Dropdown resolutionDropdown;
    public GameObject ScrollResolution;

    // 🎵 Visuel des sliders
    public Image imageVolumeSon;
    public Sprite[] spriteVolumeSon;

    public Image imageVolumeMusique;
    public Sprite[] spriteVolumeMusique;

    Resolution[] resolutions;
    private bool wasDropdownOpen = false;

    public void Start()
    {
        resolutions = Screen.resolutions.Select(resolution => new Resolution { width = resolution.width, height = resolution.height }).Distinct().ToArray();
        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();

        int currentResolutionIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + "x" + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        ScrollResolution.SetActive(false);
        Screen.fullScreen = true;
    }

    void Update()
    {
        bool isNowOpen = resolutionDropdown.IsExpanded;

        if (isNowOpen && !wasDropdownOpen)
        {
            Debug.Log("Dropdown OUVERT");
            activeWindowResolution();
        }
        else if (!isNowOpen && wasDropdownOpen)
        {
            Debug.Log("Dropdown FERMÉ");
            deactivateWindowResolution();
        }

        wasDropdownOpen = isNowOpen;
    }

    public void setVolumeSon(float sliderValue)
    {
        if (sliderValue <= 0.0001f)
        {
            audioMixerSon.SetFloat("MixersSon", -80f);
            Debug.Log("[Son] Slider=0 → dB=-80 (silence)");
            UpdateSliderImage(imageVolumeSon, spriteVolumeSon, 0f);
            return;
        }

        float curved = Mathf.Pow(sliderValue, 2f);
        float dB = Mathf.Lerp(-20f, 0f, curved);
        audioMixerSon.SetFloat("MixersSon", dB);
        Debug.Log($"[Son] Slider={sliderValue:F2} → courbe={curved:F2} → dB={dB:F1}");

        UpdateSliderImage(imageVolumeSon, spriteVolumeSon, sliderValue);
    }

    public void setVolumeMusic(float sliderValue)
    {
        if (sliderValue <= 0.0001f)
        {
            audioMixerMusique.SetFloat("volumeMuisque", -80f);
            Debug.Log("[Musique] Slider=0 → dB=-80 (silence)");
            UpdateSliderImage(imageVolumeMusique, spriteVolumeMusique, 0f);
            return;
        }

        float curved = Mathf.Pow(sliderValue, 2f);
        float dB = Mathf.Lerp(-20f, 0f, curved);
        audioMixerMusique.SetFloat("volumeMuisque", dB);
        Debug.Log($"[Musique] Slider={sliderValue:F2} → courbe={curved:F2} → dB={dB:F1}");

        UpdateSliderImage(imageVolumeMusique, spriteVolumeMusique, sliderValue);
    }

    private void UpdateSliderImage(Image targetImage, Sprite[] spriteArray, float value)
    {
        if (targetImage == null || spriteArray == null || spriteArray.Length == 0)
            return;

        int index = Mathf.FloorToInt(value * (spriteArray.Length - 1));
        index = Mathf.Clamp(index, 0, spriteArray.Length - 1);
        targetImage.sprite = spriteArray[index];
    }

    public void setFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
        Debug.Log("Plein écran : " + isFullScreen);
    }

    public void setResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        Debug.Log("Résolution réglée à : " + resolution.width + " x " + resolution.height);
    }

    public void activeWindowResolution()
    {
        Debug.LogWarning("Résolution window ACTIVÉE");
        ScrollResolution.SetActive(true);
    }

    public void deactivateWindowResolution()
    {
        Debug.LogWarning("Résolution window DÉSACTIVÉE");
        ScrollResolution.SetActive(false);
    }
}
