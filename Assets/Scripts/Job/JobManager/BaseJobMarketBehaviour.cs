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

    public void HandleJob(WorkerInstance worker)
    {
        if (worker == null) return;

        if (!workerStates.ContainsKey(worker))
            workerStates[worker] = false;

        if (workerStates[worker]) return;

        StartCoroutine(JobCycle(worker));
    }

    protected abstract IEnumerator JobCycle(WorkerInstance worker);
}