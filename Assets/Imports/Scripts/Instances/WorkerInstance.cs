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
        public BuildingInstance assignedHouse;
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.LogError("No SpriteRenderer found on the WorkerInstance!");
            }
        }
        
        private void Start()
        {
            if (workerManager != null)
            {
                // workerManager.MoveWorkerToPosition(this);
            }
        }

        public void Init(Worker workerdata, Vector3Int gridPosition, BuildingInstance house)
        {
            worker = ScriptableObject.CreateInstance<Worker>();
            
            worker.workerSprite = workerdata.workerSprite;
            
            worker.health = workerdata.health;
            worker.hunger = workerdata.hunger;
            worker.thirst = workerdata.thirst;
            worker.age = workerdata.age;
            worker.speed = workerdata.speed;
            
            position = gridPosition;
            assignedHouse = house;
            
            workerManager.MoveWorkerToPosition(gridPosition);
        }
        
        public BuildingInstance GetAssignedHouse()
        {
            return assignedHouse;
        }
    }
}