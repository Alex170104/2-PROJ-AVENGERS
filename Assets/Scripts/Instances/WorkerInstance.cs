using System;
using ScriptableObjects.Workers;
using Scripts.GameTime;
using UnityEngine;

namespace Scripts
{
    public class WorkerInstance : MonoBehaviour
    {
        public Worker worker;
        public WorkerManager workerManager;
        public Vector3Int position;
        private SpriteRenderer spriteRenderer;
        
        private GameTimeManager gameTimeManager;
        
        [Header("Worker Settings")]
        public int health;
        public int hunger;
        public int thirst;
        public int birthDay;
        public int birthHour;
        public int speed;
        public int capacityResource;
        public int berryResource;
        public int woodResource;
        public int maxCapacityResource;
        public BuildingInstance assignedBuilding;
        public BuildingInstance assignedHouse;
        public BuildingInstance job;
        
        public Vector3 targetPosition;
        public float moveSpeed;
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.LogError("No SpriteRenderer found on the WorkerInstance!");
            }
            else
            {
                spriteRenderer.sortingOrder = 10;
            }
        }

        public void Init(Worker workerdata, Vector3Int gridPosition, BuildingInstance house)
        {
            worker = ScriptableObject.CreateInstance<Worker>();
            gameTimeManager = FindObjectOfType<GameTimeManager>();
            worker.workerSprite = workerdata.workerSprite;
            health = workerdata.health;
            hunger = workerdata.hunger;
            thirst = workerdata.thirst;
            birthDay = gameTimeManager.days;
            birthHour = gameTimeManager.hours;
            Debug.Log("DAY " + birthDay + ": HOUR " + birthHour);
            maxCapacityResource = workerdata.maxCapacityResource;
            speed = workerdata.speed;
            moveSpeed = speed * 2;
            
            position = gridPosition;
            assignedHouse = house;
            
            spriteRenderer.sprite = worker.workerSprite[0];
            spriteRenderer.sortingLayerName = "Player";
        }
        
        public BuildingInstance GetAssignedHouse()
        {
            return assignedHouse;
        }
    }
}