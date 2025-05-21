using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quests/Quest")]
public class Quest : ScriptableObject
{
    [Header("Quest Settings")]
    public string questName;
    public string description;
    public int age;

    [Header("Quest Conditions")]
    public List<Objective> objectives; 
    public List<Quest> prerequisites;


    [Header("Quest Rewards")]
    public List<Reward> rewards;

    
    public void ApplyRewards(RessourceManager ressourceManager, GameObject Bridge, Camera camera)
    {
        foreach (var reward in rewards)
        {
            reward.ApplyReward(ressourceManager, Bridge, camera);
        }
    }
   
    
}