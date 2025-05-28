using System;
using System.Collections.Generic;
using ResourcesManagement;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

[CreateAssetMenu(fileName = "NewObjective", menuName = "Quests/Objective")]
public class Objective : ScriptableObject
{
    [Header("Objective Settings")]
    public ObjectiveType objectiveType;
    public BuildingType buildingType;
    public ResourceType ressourceType;
    public int target;
    public int lvlToGo;
    
}