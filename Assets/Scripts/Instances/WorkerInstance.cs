using System;
using System.Collections.Generic;
using ResourcesManagement;
using ScriptableObjects.Workers;
using Scripts.GameTime;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Worker;

namespace Scripts
{
    public enum WorkerState
    {
        Idle,
        Moving,
        Working,
        Pending,
        Returning,
        Busy,
        Transporting
    }
    
    public class WorkerInstance : MonoBehaviour
    {
        public ScriptableObjects.Workers.Worker worker;
        [FormerlySerializedAs("workerMove")] public WorkerManager workerManager;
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
        public Dictionary<ResourceType, int> resourceStorage = new Dictionary<ResourceType, int>();
        public Dictionary<ToolType, int> ToolStorage = new Dictionary<ToolType, int>();
        public int maxCapacityResource;
        public BuildingInstance assignedBuilding;
        public BuildingInstance assignedHouse;
        public BuildingInstance job;
        public float stayDuration;
        public bool isBusy;
        public bool isTransporter;
        public bool isWorker;
        public WorkerState state;
        public Action<WorkerInstance> OnArrivalAction;
        public NaturalElementInstance currentNaturalElementTarget;
        public BuildingInstance currentBuildingTarget;
        public bool isArrived;
        
        public Vector3 targetPosition;
        public float moveSpeed;
        
        [SerializeField] public Transform target;
        NavMeshAgent agent;

        private void Start()
        {
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                resourceStorage[resource] = 0;
            }
            agent = GetComponent<NavMeshAgent>();
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
            agent.updateRotation = false;
            agent.updateUpAxis = false;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
            agent.stoppingDistance = 1f;
        }
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                Debug.LogError("No SpriteRenderer found on the WorkerInstance!");
            }
            else
            {
                spriteRenderer.sortingOrder = 0;
            }
        }

        public void Init(ScriptableObjects.Workers.Worker workerdata, Vector3Int gridPosition, BuildingInstance house)
        {
            worker = ScriptableObject.CreateInstance<ScriptableObjects.Workers.Worker>();
            gameTimeManager = FindObjectOfType<GameTimeManager>();
            worker.workerSprite = workerdata.workerSprite;
            health = workerdata.health;
            hunger = workerdata.hunger;
            thirst = workerdata.thirst;
            stayDuration = workerdata.stayDuration;
            birthDay = gameTimeManager.days;
            birthHour = gameTimeManager.hours;
            Debug.Log("DAY " + birthDay + ": HOUR " + birthHour);
            maxCapacityResource = workerdata.maxCapacityResource;
            speed = workerdata.speed;
            moveSpeed = speed * 2;
            isBusy = false;
            isArrived = false;
            
            
            position = gridPosition;
            assignedHouse = house;
            
            spriteRenderer.sprite = worker.workerSprite[0];
            spriteRenderer.sortingLayerName = "Player";
        }
        
        public BuildingInstance GetAssignedHouse()
        {
            return assignedHouse;
        }

        public void Update()
        {
            if (target != null)
            {
                agent.SetDestination(target.position);
        
                // Vérifie si le worker est arrivé
                if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
                {
                    if (!isArrived)
                    {
                        isArrived = true;
                        state = WorkerState.Idle; // ou autre état selon ton système

                        // Exécute une action à l’arrivée s’il y en a une
                        OnArrivalAction?.Invoke(this);
                    }
                }
                else
                {
                    isArrived = false;
                }
            }
        }

        
        
    }
}