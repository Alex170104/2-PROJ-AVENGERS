using System.Collections;
using UnityEngine;

public class AnimationCloud : MonoBehaviour
{
    private Advancement advancement;
    
    
    private void Start() {
        advancement = FindObjectOfType<Advancement>();
    }
    
    private void Update() {
        transform.position += new Vector3(Mathf.Sin(Time.time) * 0.02f * Time.deltaTime * 60f, 0, 0);

    }
    
    public void DestroyCloudIsle2() {
        GameObject parentObject = GameObject.Find("CloudIle2");
        foreach (Transform child in parentObject.transform)
        {
            StartCoroutine(FadeAndDestroy(child.gameObject));
        }
    }
    
    public void DestroyCloudIsle3() {
        GameObject parentObject = GameObject.Find("CloudIle3");
        foreach (Transform child in parentObject.transform)
        {
            StartCoroutine(FadeAndDestroy(child.gameObject));
        }
    }
    
    private IEnumerator FadeAndDestroy(GameObject obj) {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null) {
            Material material = renderer.material;
            Color color = material.color;

            for (float t = 1f; t >= 0; t -= Time.deltaTime) {
                color.a = t; // Réduit l'opacité
                material.color = color;
                yield return null;
            }
        }

        Destroy(obj);
    }
}