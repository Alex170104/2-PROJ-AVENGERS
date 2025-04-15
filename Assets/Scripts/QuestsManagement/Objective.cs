using System;
using System.Collections.Generic;
using Scripts;
using UnityEngine;

[CreateAssetMenu(fileName = "NewObjective", menuName = "Quests/Objective")]
public class Objective : ScriptableObject
{
    [Header("Objective Settings")]
    public ObjectiveType objectiveType;
    public int target;
}