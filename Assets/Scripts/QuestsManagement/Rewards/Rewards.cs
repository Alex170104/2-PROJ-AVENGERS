using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewReward", menuName = "Quests/Reward")]
public class Reward : ScriptableObject
{
    [Header("Reward Settings")]
    public int resourceAmount;
    public rewardType rewardType;
    public ressourceType rewardRessourceType;

    private Dictionary<rewardType, Action<RessourceManager, GameObject>> rewardActions;

    private void OnEnable()
    {
        rewardActions = new Dictionary<rewardType, Action<RessourceManager, GameObject>>
        {
            { rewardType.Ressource, ApplyResourceReward },
            { rewardType.Upgrade, ApplyUpgradeReward },
            { rewardType.BridgeConstruction, ApplyBridgeConstructionReward }
        };
    }

    public void ApplyReward(RessourceManager ressourceManager, GameObject bridge)
    {
        if (rewardActions.TryGetValue(rewardType, out var action))
        {
            action.Invoke(ressourceManager, bridge);
        }
        else
        {
            Debug.LogError($"Aucune action définie pour le type de récompense : {rewardType}");
        }
    }

    private void ApplyResourceReward(RessourceManager ressourceManager, GameObject bridge)
    {
        if (ressourceManager != null)
        {
            Debug.Log($"Ajout de {resourceAmount} {rewardRessourceType}.");
        }
    }

    private void ApplyUpgradeReward(RessourceManager ressourceManager, GameObject bridge)
    {
        Debug.Log("Amélioration appliquée !");
    }

    private void ApplyBridgeConstructionReward(RessourceManager ressourceManager, GameObject bridge)
    { 
        Debug.Log("testeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeeee");
        if (bridge.TryGetComponent<Bridge>(out var bridgeComponent))
        {
            bridgeComponent.ConstructBridge2();
            Debug.Log("Construction du pont 1 terminée !");
        }
        else
        {
            Debug.LogError("Le GameObject bridge ne contient pas de composant Bridge !");
        }
    }
}