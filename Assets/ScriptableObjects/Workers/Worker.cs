using Scripts;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace ScriptableObjects.Workers
{
    [CreateAssetMenu(menuName = "Worker")]
    public class Worker : ScriptableObject
    {
        public string workerName;
        public string workerType;
        public int health;
        public int hunger;
        public int thirst;
        public int age;
        public int speed;
        public int happiness;
        public Sprite[] workerSprite;
        public int capacityResource;
        public int berryResource;
        public int woodResource;
        public int maxCapacityResource;
        public BuildingInstance job;
        public float stayDuration;
        public Sprite tombSprite;
    }
}