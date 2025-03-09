using System;
using Imports.ScriptableObjects.Workers;
using UnityEngine;

namespace Imports.Scripts
{
    public class WorkerInstance : MonoBehaviour
    {
        public Worker worker;
        public WorkerManager workerManager;
        public Vector3Int position;
        private SpriteRenderer spriteRenderer;
        
        [Header("Worker Settings")]
        public int health;
        public int hunger;
        public int thirst;
        public int age;
        public int speed;
        public int capacityResource;
        public int maxCapacityResource;
        public WorkerType workerType;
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
            
            worker.workerSprite = workerdata.workerSprite;
            worker.workerType = workerdata.workerType;
            health = workerdata.health;
            hunger = workerdata.hunger;
            thirst = workerdata.thirst;
            maxCapacityResource = workerdata.maxCapacityResource;
            age = workerdata.age;
            speed = workerdata.speed;
            moveSpeed = speed * 2;
            
            position = gridPosition;
            assignedHouse = house;
            
            spriteRenderer.sprite = worker.workerSprite[0];
        }
        
        public BuildingInstance GetAssignedHouse()
        {
            return assignedHouse;
        }
    }
}