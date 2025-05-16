using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Scripts;
using ResourcesManagement;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;

public abstract class BaseJobBehaviour : MonoBehaviour, IJobBehaviour
{
    protected abstract NaturalElementType TargetResourceType { get; }
    protected abstract ResourceType HarvestedResourceType { get; }
    private NaturalElementInstance naturalElementInstance;
    protected abstract int GetResourceYield(NaturalElementInstance instance);

    protected NaturalElementManager naturalElementManager;
    protected BuildingManager buildingManager;
    
    private Dictionary<WorkerInstance, bool> workerStates = new Dictionary<WorkerInstance, bool>();
    private Dictionary<NaturalElementInstance, bool> resourceLocks = new Dictionary<NaturalElementInstance, bool>();

    private bool isWorking = false;

    public virtual void Start()
    {
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        buildingManager = FindObjectOfType<BuildingManager>();
    }

    public void HandleJob(WorkerInstance worker)
    {
        if (worker == null) return;
        
        if (!workerStates.ContainsKey(worker))
        {
            workerStates[worker] = false;
        }

        if (workerStates[worker]) return;

        var resources = naturalElementManager.naturalElements
            .Where(e => e.naturalElement.Type == TargetResourceType &&
                        Vector3.Distance(worker.assignedBuilding.positions[0], e.transform.position) <= 10f && 
                        (!resourceLocks.ContainsKey(e) || !resourceLocks[e]))
                        
            .ToList();

        if (resources.Count == 0)
        {
            Debug.LogWarning("No resource found nearby.");
            return;
        }

        var target = resources.OrderBy(t => Vector3.Distance(worker.transform.position, t.transform.position)).First();
        
        resourceLocks[target] = true;
        StartCoroutine(JobCycle(worker, target));
    }

    protected virtual IEnumerator JobCycle(WorkerInstance worker, NaturalElementInstance resource)
    {
        workerStates[worker] = true;

        // Aller au resource
        worker.target = resource.transform;
        worker.isArrived = false;

        worker.OnArrivalAction = (w) =>
        {
            w.OnArrivalAction = null;
            StartCoroutine(HarvestCoroutine(w, resource));
        };

        yield return null;
    }

    protected virtual IEnumerator HarvestCoroutine(WorkerInstance worker, NaturalElementInstance resource)
    {
        yield return new WaitForSeconds(worker.stayDuration);

        int yield = GetResourceYield(resource);
        worker.resourceStorage[HarvestedResourceType] += yield;
        naturalElementInstance.DestroyNaturalElement(resource.positions[0], resource.naturalElement);
        

        // Aller au bâtiment d’inventaire
        var inventory = buildingManager.buildings
            .FirstOrDefault(b => b.building.type == BuildingType.Inventory) ?? worker.assignedBuilding;

        worker.target = inventory.transform;
        worker.isArrived = false;

        worker.OnArrivalAction = (w) =>
        {
            w.OnArrivalAction = null;
            inventory.InventoryStorage[HarvestedResourceType] += w.resourceStorage[HarvestedResourceType];
            w.resourceStorage[HarvestedResourceType] = 0;

            workerStates[w] = false;
            
            // resourceLocks[resource] = false;

            // Redémarre le cycle
            HandleJob(w);
        };
    }
}
