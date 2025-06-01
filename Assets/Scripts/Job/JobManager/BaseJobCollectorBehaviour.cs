using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Scripts;
using ResourcesManagement;
using Scripts.Natural_Element;
using Scripts.PRODUCTION_Buildings;

public abstract class BaseJobCollectorBehaviour : MonoBehaviour, IJobBehaviour
{
    protected abstract NaturalElementType TargetResourceType { get; }
    protected abstract ResourceType HarvestedResourceType { get; }
    protected abstract int GetResourceYield(NaturalElementInstance instance, WorkerInstance worker);

    protected NaturalElementManager naturalElementManager;
    protected BuildingManager buildingManager;
    protected NaturalElementInstance naturalElementInstance;
    private List<WorkerInstance> assignedWorkers = new List<WorkerInstance>();
    
    private Dictionary<WorkerInstance, bool> workerStates = new Dictionary<WorkerInstance, bool>();
    private Dictionary<NaturalElementInstance, bool> resourceLocks = new Dictionary<NaturalElementInstance, bool>();

    private bool isWorking = false;

    public virtual void Start()
    {
        naturalElementManager = FindObjectOfType<NaturalElementManager>();
        buildingManager = FindObjectOfType<BuildingManager>();
        naturalElementInstance = FindObjectOfType<NaturalElementInstance>();
    }
    
    private NaturalElementType GetTargetResourceTypeForWorker(BuildingInstance building, int workerIndex)
    {
        int level = building.level;

        if (level <= 2)
            return NaturalElementType.Iron;

        if (level <= 4)
            return workerIndex == 0 ? NaturalElementType.Gold : NaturalElementType.Iron;

        // Level 5-6
        switch (workerIndex)
        {
            case 0: return NaturalElementType.Iron;
            case 1: return NaturalElementType.Gold;
            case 2: return NaturalElementType.Diamond;
            default: return NaturalElementType.Iron;
        }
    }
    
    private string GetStrongestToolFromBuilding(BuildingInstance building)
    {
        if (building == null || building.InventoryStorage == null)
        {
            Debug.LogWarning("Le bâtiment ou son inventaire est null.");
            return "Aucun outil disponible";
        }

        string[] toolHierarchy = { "ToolWood", "ToolStone", "ToolIron", "ToolGold", "ToolDiamond", "ToolAdamantium" };

        foreach (string tool in toolHierarchy.Reverse())
        {
            if (building.InventoryStorage.Any(kvp => kvp.Key.ToString().Contains(tool) && kvp.Value > 0))
            {
                return tool;
            }
        }

        return "Aucun outil disponible";
    }
    
    private float GetMultiplicatorByTool(BuildingInstance building)
    {
        string strongestTool = GetStrongestToolFromBuilding(building);

        // Définir les multiplicateurs pour chaque outil
        Dictionary<string, float> toolMultipliers = new Dictionary<string, float>
        {
            { "ToolWood", 1.2f },
            { "ToolStone", 1.5f },
            { "ToolIron", 2f },
            { "ToolGold", 2.5f },
            { "ToolDiamond", 3.5f },
            { "ToolAdamantium", 5f }
        };

        // Appliquer le multiplicateur
        float multiplier = toolMultipliers.ContainsKey(strongestTool) ? toolMultipliers[strongestTool] : 1.0f;
        return multiplier;
        // return Mathf.RoundToInt(baseYield * multiplier);
    }
    
    private bool IsValidResource(NaturalElementInstance e)
    {
        return e != null && e.naturalElement != null && e.transform != null && e.positions != null && e.positions.Count > 0;
    }

    public void HandleJob(WorkerInstance worker)
    {
        if (worker == null) return;
        
        // Vérifie l'heure de travail AVANT de lancer un job
        var gameTime = Worker.WorkerManager.Instance?.gameTimeManager;
        if (gameTime == null || gameTime.hours < gameTime.dayBegin || gameTime.hours >= gameTime.dayEnd)
        {
            workerStates[worker] = false;
            return;
        }
        
        if (worker.assignedBuilding == null)
        {
            Debug.LogWarning("Worker has no assigned building.");
            return;
        }
        
        if (!workerStates.ContainsKey(worker))
        {
            workerStates[worker] = false;
        }
    
        if (workerStates[worker]) return;
        
        var resources = naturalElementManager.naturalElements
            .Where(e => IsValidResource(e))
            .Where(e => e.naturalElement.Type == TargetResourceType &&
                        Vector3.Distance(worker.assignedBuilding.positions[0], e.transform.position) <= 100f &&
                        (!resourceLocks.ContainsKey(e) || !resourceLocks[e]))
            .ToList();
    
        if (resources.Count == 0)
        {
            Debug.LogWarning("No resource found nearby.");
            return;
        }
    
        var target = resources.OrderBy(t => Vector3.Distance(worker.assignedBuilding.positions[0], t.transform.position)).First();
        
        resourceLocks[target] = true;
        StartCoroutine(JobCycle(worker, target));
    }
    
    public int GetWorkerIndex(WorkerInstance worker)
    {
        if (!worker.assignedBuilding) return 0;
        return worker.assignedBuilding.assignedWorkers.IndexOf(worker);
    }


    protected virtual IEnumerator JobCycle(WorkerInstance worker, NaturalElementInstance resource)
    {
        workerStates[worker] = true;
        yield return new WaitForSeconds(worker.stayDuration);
        

        // Aller au resource
        worker.target = resource.positions[0];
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
        if (Worker.WorkerManager.Instance != null && Worker.WorkerManager.Instance.gameTimeManager != null)
        {
            int hour = Worker.WorkerManager.Instance.gameTimeManager.hours;
            int workStart = Worker.WorkerManager.Instance.gameTimeManager.dayBegin;
            int workEnd = Worker.WorkerManager.Instance.gameTimeManager.dayEnd;
            if (hour < workStart || hour >= workEnd)
            {
                workerStates[worker] = false;
                yield break;
            }
        }
        
        yield return new WaitForSeconds(worker.stayDuration);

        if (resource == null || resource.naturalElement == null || resource.positions == null || resource.positions.Count == 0)
        {
            Debug.LogError("Resource or its properties are null or destroyed.");
            if (resourceLocks.ContainsKey(resource))
            {
                resourceLocks.Remove(resource);
            }
            workerStates[worker] = false;
            yield break;
        }

        int yieldAmount = GetResourceYield(resource, worker);
        int yieldAmountWithTool = Mathf.RoundToInt(yieldAmount * GetMultiplicatorByTool(worker.assignedBuilding));
        worker.resourceStorage[HarvestedResourceType] += yieldAmountWithTool;
        
        if (resourceLocks.ContainsKey(resource))
        {
            resourceLocks.Remove(resource);
        }

        // Sauvegarder les infos AVANT destruction
        var gridPos = resource.positions[0];
        var elementData = resource.naturalElement;
        var resourceGO = resource.gameObject;

        // Effectuer la destruction (tiles + visuel)
        if (resource.naturalElement.Type != NaturalElementType.Iron &&
            resource.naturalElement.Type != NaturalElementType.Gold &&
            resource.naturalElement.Type != NaturalElementType.Diamond)
        {
            resource.DestroyNaturalElement(gridPos, elementData);
            resource.PlaceDeadTree(gridPos, elementData);
            // Destroy(resourceGO);
        }

        // Trouver le bâtiment d'inventaire
        var inventory = buildingManager.buildings
            .FirstOrDefault(b => b.building.type == BuildingType.Inventory) ?? worker.assignedBuilding;

        worker.target = inventory.positions[0];
        // worker.state = WorkerState.Moving;
        worker.isArrived = false;
        
        worker.OnArrivalAction = (w) =>
        {
            w.OnArrivalAction = null;
            inventory.InventoryStorage[HarvestedResourceType] += w.resourceStorage[HarvestedResourceType];
            buildingManager.AddXP(worker.assignedBuilding, w.resourceStorage[HarvestedResourceType]);
            
            // w.resourceStorage[HarvestedResourceType]
            w.resourceStorage[HarvestedResourceType] = 0;

            workerStates[w] = false;

            // Vérifie si c'est encore l'heure de travail avant de relancer le job
            var gameTime = Worker.WorkerManager.Instance?.gameTimeManager;
            if (gameTime != null && gameTime.hours >= gameTime.dayBegin && gameTime.hours < gameTime.dayEnd)
            {
                HandleJob(w);
            }
        };
    }

}
