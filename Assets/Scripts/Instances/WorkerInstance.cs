using System;
using System.Collections.Generic;
using ResourcesManagement;
using ScriptableObjects.Workers;
using Scripts.GameTime;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Processors;
using UnityEngine.Serialization;
using Worker;

namespace Scripts
{
    public enum WorkerState
    {
        Idle,
        Moving,
        Working,
        Cutting,
        Mining,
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
        
        [SerializeField] private Animator bodyAnimator;
        [SerializeField] private SpriteRenderer spriteRendererBody;
        [SerializeField] private Animator axeAnimator;
        [SerializeField] private SpriteRenderer spriteRendererAxe;
        [SerializeField] private Animator pickaxeAnimator;
        [SerializeField] private SpriteRenderer spriteRendererPickaxe;
        
        [Header("Worker Settings")]
        public string workerName;
        public int health;
        public int hunger;
        public int thirst;
        public int birthDay;
        public int birthHour;
        public int speed;
        public int happiness;
        public int capacityResource;
        public Dictionary<ResourceType, int> resourceStorage = new Dictionary<ResourceType, int>();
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
        public IJobBehaviour currentJobBehaviour;
        public bool isDead;
        public Sprite tombSprite;
        public BuildingInstance lastJob;
        
        [SerializeField] public Vector3 target;
        public NavMeshAgent agent;

        private void Start()
        {
            StartCoroutine(DecreaseStatOverTime());
            foreach (ResourceType resource in Enum.GetValues(typeof(ResourceType)))
            {
                resourceStorage[resource] = 0;
            }
            agent = GetComponent<NavMeshAgent>();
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
            worker = workerdata;
            gameTimeManager = FindObjectOfType<GameTimeManager>();
            worker.workerSprite = workerdata.workerSprite;
            health = workerdata.health;
            hunger = workerdata.hunger;
            thirst = workerdata.thirst;
            happiness = workerdata.happiness;
            stayDuration = workerdata.stayDuration;
            tombSprite = workerdata.tombSprite;
            birthDay = gameTimeManager.days;
            birthHour = gameTimeManager.hours;
            
            maxCapacityResource = workerdata.maxCapacityResource;
            isBusy = false;
            isArrived = false;
            position = gridPosition;
            assignedHouse = house;
            
            // spriteRenderer.sprite = worker.workerSprite[0];
            spriteRenderer.sortingLayerName = "Player";
            // Dans WorkerInstance.cs, méthode Init
            if (worker.workerSprite != null && worker.workerSprite.Length > 0 && spriteRendererBody != null)
                spriteRendererBody.sprite = worker.workerSprite[0];

        }
        
        public BuildingInstance GetAssignedHouse()
        {
            return assignedHouse;
        }

        public void Update()
        {
            if (isDead == false)
            {
                UpdateHapiness();
                UpdateSpeed();
                Death();
                if (target != Vector3.zero)
                {
                    
                    agent.SetDestination(target);
                    
                    // Met à jour l'animation en fonction de l'état du worker
                    if (bodyAnimator != null && agent != null)
                    {
                        float currentSpeed = agent.velocity.magnitude;
                        FlipSprite();
                        bodyAnimator.SetFloat("Speed", currentSpeed);
                    }

                    // Vérifie si le worker est arrivé
                    if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
                    {
                        if (!isArrived)
                        {
                            isArrived = true;
                            // Ne change pas l'état si Busy
                            // if (state != WorkerState.Busy)
                            //     state = WorkerState.Idle;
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
        

        public void UpdateHapiness()
        {
            if (hunger > 90 && thirst > 90)
            {
                happiness = 100;
            }
            else if (hunger > 80 && thirst > 80)
            {
                happiness = 90;
            }
            else if (hunger > 40 && thirst > 40)
            {
                happiness = 50;
            }
            else if (hunger > 10 || thirst > 10)
            {
                happiness = 10;
            }
            else if (hunger > 0 || thirst < 0)
            {
                happiness = 0;
            }
            else
            {
                happiness = (int)((hunger + thirst) / 2);
            }
        }

        public void UpdateSpeed()
        {
            if (happiness > 90)
            { SetSpeed(5f); }
            else if (happiness >50)
            { SetSpeed(3f);}
            else if (happiness > 20)
            { SetSpeed(1f); }
            else
            { SetSpeed(0f); }
        }
        
        public void Death()
        {
            if (happiness == 0)
            {
                isDead = true;
                SFXManager.Instance?.PlayDeathSFX();
                if (assignedHouse != null)
                {
                    assignedHouse.RemoveWorker(this);
                }
                if (assignedBuilding != null)
                {
                    assignedBuilding.currentPopulation -= 1;
                    assignedBuilding.assignedWorkers.Remove(this);
                }
                if (currentJobBehaviour != null)
                {
                    currentJobBehaviour.OnWorkerDeath(this);
                    
                }
                if (spriteRenderer != null && tombSprite != null)
                {
                    spriteRenderer.sprite = tombSprite;
                }
                ResetStats(); 
                StartCoroutine(DestroyAfterDelay());
                
                
            }
        }
        private System.Collections.IEnumerator DestroyAfterDelay()
        {
            yield return new WaitForSeconds(300f); // 5 minutes
            Destroy(gameObject);
        }
        
        // Ajoute cette méthode dans WorkerInstance
        public void ResetStats()
        {
            health = 0;
            hunger = 0;
            thirst = 0;
            happiness = 0;
            capacityResource = 0;
            maxCapacityResource = 0;
            resourceStorage.Clear();
            isBusy = false;
            isArrived = false;
            assignedBuilding = null;
            assignedHouse = null;
            job = null;
            stayDuration = 0f;
            // state = WorkerState.Idle;
            currentNaturalElementTarget = null;
            currentBuildingTarget = null;
            currentJobBehaviour = null;
            isTransporter = false;
            isWorker = false;
            target = Vector3.zero;
        }
        public void SetSpeed(float newSpeed)
        {
            if (agent != null)
            {
                agent.speed = newSpeed;
            }
        }
        
        private System.Collections.IEnumerator DecreaseStatOverTime()
        {
            while (true)
            {
                yield return new WaitForSeconds(60f); // toutes les minutes
                if (hunger > 0)
                    hunger -= 1;
                if (thirst > 0)
                    thirst -= 1;

                if (assignedHouse == null)
                {
                    hunger -= 5; 
                    thirst -= 5; 
                }
            }
        }

        private void FlipSprite()
        {
            if (agent.velocity.x > 0.1f)
            {
                spriteRendererBody.flipX = false;
            }
            else if (agent.velocity.x < -0.1f)
            {
                spriteRendererBody.flipX = true;
            }
                
        }

        
        
    }
}