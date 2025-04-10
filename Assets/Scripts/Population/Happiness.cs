using System.Collections.Generic;
using UnityEngine;

namespace Scripts.Population
{
    public class Happiness : MonoBehaviour
    {
        [Range(0, 100)] public float hungerImpact = 50f; // Impact de la faim (0-100)
        [Range(0, 100)] public float unemploymentImpact = 30f; // Impact du chômage (0-100)

        private Worker.WorkerManager workerManager;
        
        // private float hungerLevel; // Niveau de faim (0-100)
        // private float unemploymentRate; // Taux de chômage (0-100)

        public float CurrentHappiness { get; private set; } // Score de bonheur actuel (0-100)

        private void Awake()
        {
            workerManager = FindObjectOfType<Worker.WorkerManager>();
        }
        
        private void Start()
        {
            UpdateHappiness();
        }
        
        private float CalculateAverageHunger()
        {
            if (workerManager == null || workerManager.workers.Count == 0) return 0;

            float totalHunger = 0;
            foreach (var worker in workerManager.workers)
            {
                totalHunger += worker.hunger;
            }

            return totalHunger / workerManager.workers.Count;
        }
        
        private float CalculateUnemploymentRate()
        {
            if (workerManager == null || workerManager.workers.Count == 0) return 0;

            int unemployedWorkers = 0;
            foreach (var worker in workerManager.workers)
            {
                if (worker.job == null) // Vérifie si le worker n'a pas de travail
                {
                    unemployedWorkers++;
                }
            }
            return (float)unemployedWorkers / workerManager.workers.Count * 100;
        }

        public void UpdateHappiness()
        {
            float averageHunger = CalculateAverageHunger();
            float unemploymentRate = CalculateUnemploymentRate();

            float hungerScore = (100 - averageHunger) * (hungerImpact / 100);
            float unemploymentScore = (100 - unemploymentRate) * (unemploymentImpact / 100);

            CurrentHappiness = Mathf.Clamp(hungerScore + unemploymentScore, 0, 100);
            Debug.Log($"Bonheur mis à jour : {CurrentHappiness}");
        }
    }
}