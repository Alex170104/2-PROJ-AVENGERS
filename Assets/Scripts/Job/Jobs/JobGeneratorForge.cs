using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

using UnityEngine;



public class JobGeneratorForge : MonoBehaviour, IJobBehaviour
{
    private BuildingManager buildingManager;
    
    [Header("Ressources nécessaires par niveau")]
    public List<Building.ResourceRequirement> level1Requirements;
    public List<Building.ResourceRequirement> level2Requirements;
    public List<Building.ResourceRequirement> level3Requirements;
    public List<Building.ResourceRequirement> level4Requirements;
    public List<Building.ResourceRequirement> level5Requirements;

    [Header("Temps de production (en secondes)")]
    public float productionTime = 5f;

    private bool isProducing = false;
    private void Start()
    {
        buildingManager = FindObjectOfType<BuildingManager>();
    }

    public void HandleJob(WorkerInstance worker)
    {
        var inventories = buildingManager.buildings
            .Where(b => b.building.type == BuildingType.Inventory)
            .ToList();
        
        var marketPlace = buildingManager.buildings
            .FirstOrDefault(b => b.building.type == BuildingType.MarketPlace);

        switch (worker.state)
        {
            case WorkerState.Working:
                ForgeTools(worker);
                
                break;
            
            case WorkerState.Transporting:
                if (worker.assignedBuilding.HasTool(GetToolTypeForLevel(worker.assignedBuilding.level), 1))
                {
                    // Trouver le bâtiment de production le plus proche sans outil
                    var targetBuilding = buildingManager.buildings
                        .Where(b => b.building.type != BuildingType.MarketPlace && b.building.type != BuildingType.Inventory && b.building.type != BuildingType.House && b.building.type != BuildingType.Forgery)
                        .Where(b => !b.HasTool(GetToolTypeForLevel(worker.assignedBuilding.level), 1))
                        .OrderBy(b => Vector3.Distance(worker.assignedBuilding.transform.position, b.transform.position))
                        .FirstOrDefault();

                    BringTool(worker, targetBuilding);
                }
                else if (marketPlace != null)
                {
                    var requirements = GetRequirementsForCurrentLevel(worker);
                    BringResources(marketPlace, worker, requirements);
                }

                break;
            
            case WorkerState.Pending:
                if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isWorker)
                    worker.state = WorkerState.Working;
                else if (worker.targetPosition == worker.assignedBuilding.transform.position && worker.isTransporter)
                    worker.state = WorkerState.Transporting;
                break;
            
            case WorkerState.Returning:
                worker.targetPosition = worker.assignedBuilding.positions[0];
                worker.state = WorkerState.Moving;
                worker.OnArrivalAction = (w =>
                {
                    if (worker.isTransporter)
                    {
                        w.state = WorkerState.Transporting;
                    }
                });
                
                break;
        }
        
        if (worker.state == WorkerState.Working)
        {
            
        }
        
        else if (worker.state == WorkerState.Transporting)
        {
            
        }
        
    }

    private void BringResources(BuildingInstance marketPlace, WorkerInstance worker, List<Building.ResourceRequirement> requirements)
    {
        if (requirements.All(req => marketPlace.HasResource(req.resourceType, req.amount)))
        {
            worker.targetPosition = marketPlace.positions[0];
            worker.state = WorkerState.Moving;
            worker.OnArrivalAction = (w) =>
            {
                foreach (var req in requirements)
                {
                    marketPlace.RemoveResource(req.resourceType, req.amount);
                    w.resourceStorage[req.resourceType] += req.amount;
                }

                // Retourner à la forge
                w.targetPosition = w.assignedBuilding.positions[0];
                w.state = WorkerState.Moving;
                w.OnArrivalAction = (workerAtForge) =>
                {
                    foreach (var req in requirements)
                    {
                        workerAtForge.assignedBuilding.AddResource(req.resourceType, req.amount);
                        workerAtForge.resourceStorage[req.resourceType] -= req.amount;
                    }

                    workerAtForge.state = WorkerState.Transporting;
                };
            };
        }
    }
    
    private void BringTool(WorkerInstance worker, BuildingInstance targetBuilding)
    {
        if (targetBuilding != null)
        {
            if (!worker.ToolStorage.ContainsKey(GetToolTypeForLevel(worker.assignedBuilding.level)))
            {
                worker.ToolStorage[GetToolTypeForLevel(worker.assignedBuilding.level)] = 0; // Initialisation
            }
            
            if (worker.ToolStorage[GetToolTypeForLevel(worker.assignedBuilding.level)] > 1)
            {
                Debug.Log("Le worker ne peut transporter qu'un seul outil à la fois !");
                return;
            }
            
            // Transporter l'outil vers le bâtiment cible
            worker.targetPosition = targetBuilding.positions[0];
            worker.state = WorkerState.Moving;
            worker.assignedBuilding.RemoveTool(GetToolTypeForLevel(worker.assignedBuilding.level), 1);
            worker.ToolStorage[GetToolTypeForLevel(worker.assignedBuilding.level)] += 1;
            worker.OnArrivalAction = (w) =>
            {
                targetBuilding.AddTool(GetToolTypeForLevel(worker.assignedBuilding.level), 1);
                w.ToolStorage[GetToolTypeForLevel(worker.assignedBuilding.level)] -= 1;
                w.state = WorkerState.Returning;
            };
        }
    }
    
    private void ForgeTools(WorkerInstance worker)
    {
        if (!isProducing && CanProduce(worker))
        {
            isProducing = true;
            StartCoroutine(ProduceTool(worker));
        }
    }
    
    private IEnumerator ProduceTool(WorkerInstance worker)
    {
        yield return new WaitForSeconds(productionTime);

        var toolType = GetToolTypeForLevel(worker.assignedBuilding.level);
        worker.assignedBuilding.ToolStorage[toolType] += 1;

        Debug.Log($"Un outil de type {toolType} a été produit et stocké dans {worker.assignedBuilding.name}.");

        isProducing = false;

        // Vérifie si une autre production peut être lancée immédiatement
        if (CanProduce(worker))
        {
            StartCoroutine(ProduceTool(worker));
        }
    }

    public bool CanProduce(WorkerInstance w)
    {
        if (w.assignedBuilding.ToolStorage.Count < w.assignedBuilding.maxToolStorage)
        {
            var requirements = GetRequirementsForCurrentLevel(w);
            foreach (var req in requirements)
            {
                if (!w.assignedBuilding.HasResource(req.resourceType, req.amount))
                    return false;
            }
            return true;
        }
        return false;
    }

    

    private List<Building.ResourceRequirement> GetRequirementsForCurrentLevel(WorkerInstance w)
    {
        return w.assignedBuilding.level switch
        {
            1 => level1Requirements?.Select(req => new Building.ResourceRequirement { resourceType = req.resourceType, amount = req.amount }).ToList() ?? new List<Building.ResourceRequirement>(),
            2 => level2Requirements?.Select(req => new Building.ResourceRequirement { resourceType = req.resourceType, amount = req.amount }).ToList() ?? new List<Building.ResourceRequirement>(),
            3 => level3Requirements?.Select(req => new Building.ResourceRequirement { resourceType = req.resourceType, amount = req.amount }).ToList() ?? new List<Building.ResourceRequirement>(),
            4 => level4Requirements?.Select(req => new Building.ResourceRequirement { resourceType = req.resourceType, amount = req.amount }).ToList() ?? new List<Building.ResourceRequirement>(),
            5 => level5Requirements?.Select(req => new Building.ResourceRequirement { resourceType = req.resourceType, amount = req.amount }).ToList() ?? new List<Building.ResourceRequirement>(),
            _ => new List<Building.ResourceRequirement>()
        };
    }
    
    private ToolType GetToolTypeForLevel(int level)
    {
        return level switch
        {
            1 => ToolType.Wood,
            2 => ToolType.Stone,
            3 => ToolType.Iron,
            4 => ToolType.Gold,
            5 => ToolType.Diamond,
            _ => ToolType.Wood // Par défaut
        };
    }
}