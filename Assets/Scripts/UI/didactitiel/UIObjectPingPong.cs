using UnityEngine;

public class UIObjectPingPong : MonoBehaviour
{
    public RectTransform target;      // L'image ou UI à déplacer
    public Vector2 direction = Vector2.right;  // Direction du mouvement
    public float distance = 100f;     // Distance du ping-pong
    public float speed = 1f;          // Vitesse du déplacement

    private Vector2 startPos;

    void Start()
    {
        if (target == null)
            target = GetComponent<RectTransform>();

        startPos = target.anchoredPosition;
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, distance);
        target.anchoredPosition = startPos + direction.normalized * offset;
    }
}