using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quests/New Quest", order = 1)]
public class Quest : ScriptableObject
{
    [Header("Quests Settings")]
    public string questName;
    public string description;
    public int age;
    
    [Header("Quests Conditions")]
    // public List<Objective> objectives;
    

    [Header("Quests Progression")]
    public int questType;
    public int questStatus;
    public int questProgress;

    [Header("Quests Rewards")]
    public int questReward;
    public int questRewardType;
}