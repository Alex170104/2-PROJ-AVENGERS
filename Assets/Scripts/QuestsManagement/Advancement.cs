using UnityEngine;

public class Advancement : MonoBehaviour
{
    public GameObject bridge;
    public SFXManager sfxManager;
    
    public bool isFirstBridgeBuild;
    public bool isSecondBridgeBuild;
    public bool isFirstIlsandDiscoverd;
    public bool isSecondIslandDiscovered;



    public void buildFirstBridge()
    {
        if (sfxManager != null)
        {
            sfxManager.PlayAchievementSFX();
        }
        isFirstBridgeBuild = true;
    }

    public void resetAllAdvancement()
    {
        isFirstBridgeBuild = false;
        isSecondBridgeBuild = false;
        isFirstIlsandDiscoverd = false;
        isSecondIslandDiscovered = false;
    }
    public void buildSecondBridge()
    {
        isSecondBridgeBuild = true;
    }
    public void discoverFirstIsland()
    {
        isFirstIlsandDiscoverd = true;
    }
    public void discoverSecondIsland()
    {
        isSecondIslandDiscovered = true;
    }
    public bool isFirstBridgeBuildCompleted()
    {
        return isFirstBridgeBuild;
    }
    public bool isSecondBridgeBuildCompleted()
    {
        return isSecondBridgeBuild;
    }

    public void buildFirstBridgeExecution()
    {
        if (isFirstBridgeBuild)
        {
            if (bridge.TryGetComponent<Bridge>(out var bridgeComponent))
            {
                bridgeComponent.ConstructBridge1();
            }
        }
    }
    
    public void buildSecondBridgeExecution()
    {
        if (isSecondBridgeBuild)
        {
            if (bridge.TryGetComponent<Bridge>(out var bridgeComponent))
            {
                bridgeComponent.ConstructBridge2();
            }
        }
    }

    public void reloadAllAdvancement()
    {
        buildFirstBridgeExecution();
    }
}
