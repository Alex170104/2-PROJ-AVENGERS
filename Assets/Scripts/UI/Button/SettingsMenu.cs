using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class SettingsMenu : MonoBehaviour
{
    public AudioMixer audioMixerMusique;
    public AudioMixer audioMixerSon;
    public TMPro.TMP_Dropdown resolutionDropdown;
    
    Resolution[] resolutions;
    public void Start()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();
        
        int currentResolutionIndex = 0;
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);
            
            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
        // Screen.fullScreen = true;
    }

    public void setVolumeSon(float volume)  
    {
        audioMixerSon.SetFloat("MixersSon", volume);
        Debug.Log("Volume réglé à : " + volume);
    }
    public void setVolumeMusic(float volume)
    {
        
        audioMixerMusique.SetFloat("volumeMuisque", volume);
        Debug.Log("Volume réglé à : " + volume);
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
}
