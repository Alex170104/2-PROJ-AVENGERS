using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    
    public class SFXManager : MonoBehaviour
    {
        public static SFXManager Instance { get; private set; }
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private List<AudioClip> backgroundMusicClips;
        [SerializeField] private float fadeDuration = 2f;
        [SerializeField] private AudioClip placeBuildingSFX;
    
        private int currentTrack = 0;
    
        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
    
        private void Start()
        {
            if (backgroundMusicClips != null && backgroundMusicClips.Count > 0)
                StartCoroutine(PlayMusicLoop());
        }
    
        private IEnumerator PlayMusicLoop()
        {
            while (true)
            {
                audioSource.clip = backgroundMusicClips[currentTrack];
                yield return StartCoroutine(FadeIn(audioSource, fadeDuration));
                audioSource.Play();
    
                // Attendre la fin de la musique moins le temps du fade out
                yield return new WaitForSeconds(audioSource.clip.length - fadeDuration);
                yield return StartCoroutine(FadeOut(audioSource, fadeDuration));
                audioSource.Stop();
    
                currentTrack = (currentTrack + 1) % backgroundMusicClips.Count;
            }
        }
    
        private IEnumerator FadeIn(AudioSource source, float duration)
        {
            source.volume = 0f;
            float startTime = Time.time;
            while (source.volume < 1f)
            {
                source.volume = Mathf.Clamp01((Time.time - startTime) / duration);
                yield return null;
            }
            source.volume = 1f;
        }
    
        private IEnumerator FadeOut(AudioSource source, float duration)
        {
            float startVolume = source.volume;
            float startTime = Time.time;
            while (source.volume > 0f)
            {
                source.volume = Mathf.Clamp01(startVolume - ((Time.time - startTime) / duration));
                yield return null;
            }
            source.volume = 0f;
        }
    
        public void PlayPlaceBuildingSFX()
        {
            if (audioSource != null && placeBuildingSFX != null)
                audioSource.PlayOneShot(placeBuildingSFX);
        }
    }