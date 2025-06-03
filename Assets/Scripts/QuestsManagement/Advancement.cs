using UnityEngine;

public class Advancement : MonoBehaviour
{
    public GameObject bridge;
    public SFXManager sfxManager;
    private AnimationCloud animationCloud;
    private SpotLightManager spotLightManager;
    
    public bool isFirstBridgeBuild;
    public bool isSecondBridgeBuild;
    public bool isFirstIlsandDiscoverd;
    public bool isSecondIslandDiscovered;

    private void Start()
    {
        animationCloud = FindObjectOfType<AnimationCloud>();
        spotLightManager = FindObjectOfType<SpotLightManager>();
    }



    public void buildFirstBridge()
    {
        if (sfxManager != null)
        {
            sfxManager.PlayAchievementSFX();
        }
        isFirstBridgeBuild = true;
        animationCloud.DestroyCloudIsle2();
        spotLightManager.UnlockNextSpotLight();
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
        animationCloud.DestroyCloudIsle3();
        spotLightManager.UnlockNextSpotLight();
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
                animationCloud.DestroyCloudIsle2();
                spotLightManager.UnlockNextSpotLight();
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
                animationCloud.DestroyCloudIsle3();
                spotLightManager.UnlockNextSpotLight();
            }
        }
    }

    public void reloadAllAdvancement()
    {
        buildFirstBridgeExecution();
        buildSecondBridgeExecution();
    }
}
