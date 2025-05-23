using System;
using System.Collections;
using UnityEngine;

namespace Scripts.GameTime
{
    public class GameTimeManager : MonoBehaviour
    {
        public int hours = 10;
        public int minutes = 0;
        public int days = 1;
        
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
        
        private void UpdateTime()
        {
            minutes += 10;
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