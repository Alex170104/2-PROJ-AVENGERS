using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Scripts;
using ResourcesManagement;
using Scripts.PRODUCTION_Buildings;

public abstract class BaseJobMarketBehaviour : MonoBehaviour, IJobBehaviour
{
    protected BuildingManager buildingManager;
    protected Dictionary<WorkerInstance, bool> workerStates = new Dictionary<WorkerInstance, bool>();

    public virtual void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
    }

    // Dans BaseJobMarketBehaviour
    protected Dictionary<WorkerInstance, Coroutine> runningCoroutines = new();

    public void HandleJob(WorkerInstance worker)
    {
        if (worker == null) return;
        if (!workerStates.ContainsKey(worker))
            workerStates[worker] = false;
        if (workerStates[worker]) return;
        if (runningCoroutines.ContainsKey(worker) && runningCoroutines[worker] != null)
            StopCoroutine(runningCoroutines[worker]);

        runningCoroutines[worker] = StartCoroutine(JobCycle(worker));
    }

    protected abstract IEnumerator JobCycle(WorkerInstance worker);
}