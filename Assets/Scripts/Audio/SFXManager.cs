using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    
    public class SFXManager : MonoBehaviour
    {
        public static SFXManager Instance { get; private set; }
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private List<AudioClip> backgroundMusicClips;
        [SerializeField] private float fadeDuration = 2f;
        
        [SerializeField] private AudioClip placeBuildingSFX;
        [SerializeField] private AudioClip questCompletedSFX;
        [SerializeField] private AudioClip deathSFX;
        [SerializeField] private AudioClip achievementSFX;
        
     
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
                musicSource.clip = backgroundMusicClips[currentTrack];
                yield return StartCoroutine(FadeIn(musicSource, fadeDuration));
                musicSource.Play();
    
                // Attendre la fin de la musique moins le temps du fade out
                yield return new WaitForSeconds(musicSource.clip.length - fadeDuration);
                yield return StartCoroutine(FadeOut(musicSource, fadeDuration));
                musicSource.Stop();
    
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
            if (sfxSource != null && placeBuildingSFX != null)
                sfxSource.PlayOneShot(placeBuildingSFX);
        }
        public void PlayQuestCompletedSFX()
        {
            if (sfxSource != null && questCompletedSFX != null)
                sfxSource.PlayOneShot(questCompletedSFX);
        }
        
        public void PlayDeathSFX()
        {
            if (sfxSource != null && deathSFX != null)
            {
                if (!sfxSource.isPlaying)
                    sfxSource.PlayOneShot(deathSFX);
            }
        }
        
        public void PlayAchievementSFX()
        {
            if (sfxSource != null && achievementSFX != null)
                StartCoroutine(PlayAchievementSFXDelayed());
        }

        private IEnumerator PlayAchievementSFXDelayed()
        {
            yield return new WaitForSeconds(1f);
            sfxSource.PlayOneShot(achievementSFX);
        }
    }