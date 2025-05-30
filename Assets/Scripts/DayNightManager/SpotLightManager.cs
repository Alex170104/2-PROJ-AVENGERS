using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
public class SpotLightManager : MonoBehaviour
{
    public Light2D[] spotLights;
    private int currentActiveIndex = 0;
    public GameObject GlobalLight2D; // GameObject en paramètre


    void Start()
    {
        for (int i = 0; i < spotLights.Length; i++)
        {
            spotLights[i].enabled = (i == 0);
        }
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SetAllLightsIntensity(0.2f);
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
    
    
    public void SetAllLightsIntensity(float targetIntensity, float duration = 2f)
    {
        StartCoroutine(LerpAllLightsIntensity(targetIntensity, duration));
    }

    private IEnumerator LerpAllLightsIntensity(float targetIntensity, float duration)
    {
        float time = 0f;
        float[] startIntensities = new float[spotLights.Length];
        for (int i = 0; i < spotLights.Length; i++)
            startIntensities[i] = spotLights[i] != null ? spotLights[i].intensity : 0f;

        Light2D globalLight = null;
        float globalStartIntensity = 0f;
        if (GlobalLight2D != null)
        {
            globalLight = GlobalLight2D.GetComponent<Light2D>();
            if (globalLight != null)
                globalStartIntensity = globalLight.intensity;
        }

        while (time < duration)
        {
            float t = time / duration;
            for (int i = 0; i < spotLights.Length; i++)
            {
                if (spotLights[i] != null)
                    spotLights[i].intensity = Mathf.Lerp(startIntensities[i], targetIntensity, t);
            }
            if (globalLight != null)
                globalLight.intensity = Mathf.Lerp(globalStartIntensity, targetIntensity, t);

            time += Time.deltaTime;
            yield return null;
        }

        // Valeur finale
        for (int i = 0; i < spotLights.Length; i++)
        {
            if (spotLights[i] != null)
                spotLights[i].intensity = targetIntensity;
        }
        if (globalLight != null)
            globalLight.intensity = targetIntensity;
    }
}