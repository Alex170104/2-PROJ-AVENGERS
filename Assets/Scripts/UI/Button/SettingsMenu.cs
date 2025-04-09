using UnityEngine;
using UnityEngine.Audio;


public class SettingsMenu : MonoBehaviour
{
    public AudioMixer audioMixerMusique;
    public AudioMixer audioMixerSon;
    
    public void setVolumeSon(float volume)
    {
        audioMixerSon.SetFloat("audioMixerSon", volume);
        Debug.Log("Volume réglé à : " + volume);
    }
    public void setVolumeMusic(float volume)
    {
        audioMixerMusique.SetFloat("audioMixerMusique", volume);
        Debug.Log("Volume réglé à : " + volume);
    }
    
    public void setFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
        Debug.Log("Plein écran : " + isFullScreen);
    }
}
