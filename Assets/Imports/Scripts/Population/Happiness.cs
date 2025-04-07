using System.Collections.Generic;
using UnityEngine;

namespace Imports.Scripts.Population
{
    public class Happiness : MonoBehaviour
    {
        private float globalHappiness;
        private List<float> happinessFactors;
        
        private void Start()
        {
            globalHappiness = 100.0f;
            happinessFactors = new List<float>();
        }

        public void AddHappinessFactor(float factor)
        {
            happinessFactors.Add(factor);
            UpdateGlobalHappiness();
        }
        
        public void RemoveHappinessFactor(float factor)
        {
            happinessFactors.Remove(factor);
            UpdateGlobalHappiness();
        }

        private void UpdateGlobalHappiness()
        {
            float totalFactors = 0.0f;
            foreach (var factor in happinessFactors)
            {
                totalFactors += factor;
            }

            globalHappiness = Mathf.Clamp(totalFactors / happinessFactors.Count, 0, 100);
            Debug.Log($"Global Happiness updated to: {globalHappiness}");
        }
        
        public float GetGlobalHappiness()
        {
            return globalHappiness;
        }
        
        
    }
}