using System;
using System.Collections.Generic;
using Mono.Cecil;
using UnityEngine;
using ResourceType = ResourcesManagement.ResourceType;

[CreateAssetMenu(fileName = "NewReward", menuName = "Quests/Reward")]
public class Reward : ScriptableObject
{
    [Header("Reward Settings")]
    public int resourceAmount;
    public rewardType rewardType;
    public ResourceType rewardRessourceType;
    

    private Dictionary<rewardType, Action<RessourceManager, GameObject, Camera, Advancement>> rewardActions;

    private void OnEnable()
    {
        rewardActions = new Dictionary<rewardType, Action<RessourceManager, GameObject, Camera, Advancement>>
        {
            { rewardType.Ressource, ApplyResourceReward },
            { rewardType.Upgrade, ApplyUpgradeReward },
            { rewardType.FirstBridgeConstruction, ApplyBridgeConstructionReward },
            { rewardType.SecondBridgeConstruction, ApplyBridgeConstructionReward }
        };
    }

    public void ApplyReward(RessourceManager ressourceManager, GameObject bridge, Camera camera, Advancement advancement)
    {
        if (rewardActions.TryGetValue(rewardType, out var action))
        {
            action.Invoke(ressourceManager, bridge, camera, advancement);
        }
        else
        {
            Debug.LogError($"Aucune action définie pour le type de récompense : {rewardType}");
        }
    }

    private void ApplyResourceReward(RessourceManager ressourceManager, GameObject bridge, Camera camera,Advancement advancement)
    {
        if (ressourceManager != null)
        {
            Debug.Log($"Ajout de {resourceAmount} {rewardRessourceType}.");
        }
    }

    private void ApplyUpgradeReward(RessourceManager ressourceManager, GameObject bridge, Camera camera,Advancement advancement)
    {
        Debug.Log("Amélioration appliquée !");
    }

    private void ApplyBridgeConstructionReward(RessourceManager ressourceManager, GameObject bridge, Camera camera, Advancement advancement)
    {
        advancement.buildFirstBridge();
        if (bridge.TryGetComponent<Bridge>(out var bridgeComponent))
        {
            Debug.Log("Construction du pont 1 terminée !");
            if (camera != null)
            {
                Vector3 bridgePos = bridge.transform.position;
                Vector3 camPos = camera.transform.position;
                Vector3 target = new Vector3(bridgePos.x, bridgePos.y, camPos.z);
                var mover = camera.GetComponent<CameraMover>();
                if (mover == null) mover = camera.gameObject.AddComponent<CameraMover>();
                mover.MoveTo(target);
                bridgeComponent.ConstructBridge1();
            }
            else
            {
                Debug.LogError("Caméra non fournie !");
            }
        }
        else
        {
            Debug.LogError("Le GameObject bridge ne contient pas de composant Bridge !");
        }
    }
    
    private void ApplySecondBridgeConstructionReward(RessourceManager ressourceManager, GameObject bridge, Camera camera, Advancement advancement)
    {
        advancement.buildSecondBridge();
        if (bridge.TryGetComponent<Bridge>(out var bridgeComponent))
        {
            Debug.Log("Construction du pont 2 terminée !");
            if (camera != null)
            {
                Vector3 bridgePos = bridge.transform.position;
                Vector3 camPos = camera.transform.position;
                Vector3 target = new Vector3(bridgePos.x, bridgePos.y, camPos.z);
                var mover = camera.GetComponent<CameraMover>();
                if (mover == null) mover = camera.gameObject.AddComponent<CameraMover>();
                mover.MoveTo(target);
                bridgeComponent.ConstructBridge2();
            }
            else
            {
                Debug.LogError("Caméra non fournie !");
            }
        }
        else
        {
            Debug.LogError("Le GameObject bridge ne contient pas de composant Bridge !");
        }
    }
}