
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SpotLightManager : MonoBehaviour
{
    public Light2D[] spotLights;
    private int currentActiveIndex = 0;

    void Start()
    {
        for (int i = 0; i < spotLights.Length; i++)
        {
            spotLights[i].enabled = (i == 0);
        }
    }

    public void UnlockNextSpotLight()
    {
        if (currentActiveIndex < spotLights.Length - 1)
        {
            currentActiveIndex++;
            spotLights[currentActiveIndex].enabled = true;
        }
    }
}