using UnityEngine;
using System.Collections;

public class CameraMover : MonoBehaviour
{
    public float duration = 1f;

    public void MoveTo(Vector3 targetPosition)
    {
        StopAllCoroutines();
        StartCoroutine(SmoothMove(targetPosition));
    }

    private IEnumerator SmoothMove(Vector3 target)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            t = Mathf.SmoothStep(0, 1, t); // interpolation douce
            transform.position = Vector3.Lerp(start, target, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = target;
    }
}