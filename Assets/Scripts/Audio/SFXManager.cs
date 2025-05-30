using System.Collections;
    using System.Collections.Generic;
    using Scripts.GameTime;
    using UnityEngine;
    using UnityEngine.Serialization;

    public class SFXManager : MonoBehaviour
    {
        public static SFXManager Instance { get; private set; }
        
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private List<AudioClip> dayBackgroundMusicClips;
        [SerializeField] private List<AudioClip> nightBackgroundMusicClips;
        
        
        
        
        [SerializeField] private float fadeDuration = 2f;
        
        [SerializeField] private AudioClip placeBuildingSFX;
        [SerializeField] private AudioClip questCompletedSFX;
        [SerializeField] private AudioClip deathSFX;
        [SerializeField] private AudioClip achievementSFX;
        [SerializeField] private AudioClip nightClockSFX;
        
        
        private List<AudioClip> currentPlaylist;
        private int currentTrack = 0;
        private Coroutine musicCoroutine;
        private bool isNight = false;
    
        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
    
        private void Start()
        {
            currentPlaylist = dayBackgroundMusicClips;
            if (currentPlaylist != null && currentPlaylist.Count > 0)
                musicCoroutine = StartCoroutine(PlayMusicLoop());
        }
        public void SwitchToNightMusic()
        {
            if (!isNight)
            {
                isNight = true;
                sfxSource.PlayOneShot(nightClockSFX);
                SwitchPlaylist(nightBackgroundMusicClips);
            }
        }
        
        public void SwitchToDayMusic()
        {
            if (isNight)
            {
                isNight = false;
                SwitchPlaylist(dayBackgroundMusicClips);
            }
        }
        
        private void SwitchPlaylist(List<AudioClip> newPlaylist)
        {
            if (musicCoroutine != null)
                StopCoroutine(musicCoroutine);

            StartCoroutine(SwitchPlaylistCoroutine(newPlaylist));
        }

        private IEnumerator SwitchPlaylistCoroutine(List<AudioClip> newPlaylist)
        {
            yield return StartCoroutine(FadeOut(musicSource, fadeDuration));
            musicSource.Stop();
            currentPlaylist = newPlaylist;
            currentTrack = 0;
            musicCoroutine = StartCoroutine(PlayMusicLoop());
        }
    
        private IEnumerator PlayMusicLoop()
        {
            while (true)
            {
                if (currentPlaylist == null || currentPlaylist.Count == 0)
                    yield break;

                // Choix aléatoire d'une piste
                currentTrack = Random.Range(0, currentPlaylist.Count);
                musicSource.clip = currentPlaylist[currentTrack];
                yield return StartCoroutine(FadeIn(musicSource, fadeDuration));
                musicSource.Play();

                yield return new WaitForSeconds(musicSource.clip.length - fadeDuration);
                yield return StartCoroutine(FadeOut(musicSource, fadeDuration));
                musicSource.Stop();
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