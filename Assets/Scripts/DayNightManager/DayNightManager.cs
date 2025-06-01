//
// using UnityEngine;
// using UnityEngine.UI;
//
// public class DayNightManager : MonoBehaviour
// {
//     public Image nightOverlay; // UI Image noire avec alpha faible
//     public float dayDuration = 60f; // Durée totale d’un cycle jour/nuit
//     private float timer;
//     
//     void Update()
//     {
//         timer += Time.deltaTime;
//         float normalizedTime = (timer / dayDuration) % 1f;
//         float t = Mathf.Clamp01((Mathf.Sin((normalizedTime - 0.25f) * Mathf.PI * 2f) + 1f) / 2f);
//         float alpha = Mathf.Lerp(0f, 0.9f, 1 - t); // 0.5 pour la nuit
//         Color c = nightOverlay.color;
//         c.a = alpha;
//         nightOverlay.color = c;
//     }
//
// }

using UnityEngine;
using UnityEngine.UI;

public class DayNightManager : MonoBehaviour
{
    
}