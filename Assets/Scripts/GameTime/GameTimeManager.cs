using System;
using System.Collections;
using UnityEngine;

namespace Scripts.GameTime
{
    public class GameTimeManager : MonoBehaviour
    {
        public int hours = 8;
        public int minutes = 0;
        public int days = 1;

        public int dayEnd;
        public int dayBegin;
        public int lunchTime;

        public SpotLightManager spotLightManager;
        [SerializeField] private SFXManager sfxManager; // Ajout de la référence


        private int lastHour = -1;

        private void Start()
        {
            StartCoroutine(UpdateGameTime());
        }

        private IEnumerator UpdateGameTime()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                UpdateTime();
            }
        }

        public void Update()
        {
            Debug.Log(GetFormattedTime());
        }
        public string GetFormattedTime()
        {
            return $"{days} jours, {hours} heures, {minutes} minutes";
        }

        private void UpdateTime()
        {
            minutes += 5;
            if (minutes >= 60)
            {
                hours += 1;
                minutes = 0;
                if (hours >= 24)
                {
                    hours = 0;
                    days += 1;
                }
            }
            if (hours != lastHour)
            {
                if (hours == dayEnd && spotLightManager != null)
                {
                    spotLightManager.SetAllLightsIntensity(0.2f, 5f);
                    sfxManager.SwitchToNightMusic();
                }
                else if (hours == dayBegin && spotLightManager != null)
                {
                    spotLightManager.SetAllLightsIntensity(0.8f, 5f);
                    sfxManager.SwitchToDayMusic();
                }
                lastHour = hours;
            }
        }
        public void SetTimeToTripleSpeed()
        {
            Time.timeScale = 3;
        }
        public void SetTimeToDoubleSpeed()
        {
            Time.timeScale = 2;
        }
        public void SetTimeToNormalSpeed()
        {
            Time.timeScale = 1;
        }
        public void SetTimeToPause()
        {
            Time.timeScale = 0;
        }
    }
}