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
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.LogError("No SpriteRenderer found on the WorkerInstance!");
            }
        }

        public void Init(Worker workerdata, Vector3Int gridPosition)
        {
            worker = ScriptableObject.CreateInstance<Worker>();
            
            worker.workerSprite = workerdata.workerSprite;
            
            worker.health = workerdata.health;
            worker.hunger = workerdata.hunger;
            worker.thirst = workerdata.thirst;
            worker.age = workerdata.age;
            worker.speed = workerdata.speed;
            
            position = gridPosition;
        }
    }
}