using UnityEngine;
using UnityEngine.Tilemaps;

namespace Imports.ScriptableObjects.Workers
{
    [CreateAssetMenu(menuName = "Worker")]
    public class Worker : ScriptableObject
    {
        public string workerName;
        public int health;
        public int hunger;
        public int thirst;
        public int age;
        public int speed;
        [SerializeField, HideInInspector] public TileBase[] workerSprite;
    }
}