using UnityEngine;

public class DetectInvisibilityZone : MonoBehaviour
{
    private SpriteRenderer[] spriteRenderers;
    private Animator[] animators;

    void Start()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        animators = GetComponentsInChildren<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("InvisibilityZone"))
        {
            foreach (var sr in spriteRenderers)
                sr.enabled = false;
            foreach (var animator in animators)
                animator.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("InvisibilityZone"))
        {
            foreach (var sr in spriteRenderers)
                sr.enabled = true;
            foreach (var animator in animators)
                animator.enabled = true;
        }
    }
}