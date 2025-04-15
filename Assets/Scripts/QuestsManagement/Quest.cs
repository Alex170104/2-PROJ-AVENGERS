using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quests/Quest")]
public class Quest : ScriptableObject
{
    [Header("Quest Settings")]
    public string questName;
    public string description;
    public int age;
    public string questType;

    [Header("Quest Conditions")]
    public List<Objective> objectives; 
    public List<Quest> prerequisites;
    public int requiredLevel;

    [Header("Quest Rewards")]
    public int questReward;
    public int questRewardType;
}