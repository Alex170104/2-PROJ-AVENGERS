using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quests/Quest")]
public class Quest : ScriptableObject
{
    [Header("Quest Settings")]
    public string questName;
    public string description;


    [Header("Quest Conditions")]
    public List<Objective> objectives; 
    public List<Quest> prerequisites;


    [Header("Quest Rewards")]
    public List<Reward> rewards;

    
    // Dans Quest.cs
    public void ApplyRewards(RessourceManager ressourceManager, GameObject bridge, Camera camera, Advancement advancement)
    {
        foreach (var reward in rewards)
        {
            Debug.LogError($"Apply REWARDS   RessourceManager: {ressourceManager}, Bridge: {bridge}, Camera: {camera}, Advancement: {advancement}");
            reward.ApplyReward(ressourceManager, bridge, camera, advancement);
        }
    }
   
    
}