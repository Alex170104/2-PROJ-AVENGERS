using UnityEngine;

public class PlayerTestMovements : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    float speedX;
    float speedY;
    Rigidbody2D rigidBody;
    
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        speedX = Input.GetAxis("Horizontal") * moveSpeed;
        speedY = Input.GetAxis("Vertical") * moveSpeed;
        rigidBody.linearVelocity = new Vector3(speedX, speedY);
    }
}
