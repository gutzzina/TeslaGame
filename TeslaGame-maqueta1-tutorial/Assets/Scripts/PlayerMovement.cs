using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;                
    public float horizontalMultiplier = 2f;
    public float acceleration = 10f;        
    public Rigidbody rb;

    [HideInInspector] public bool canMove = false; // Bloquea movimiento al inicio

    float horizontalInput;
    float forwardSpeed;

    private void Update()
    {
        if (!canMove) return; // Bloqueado si tutorial no terminado

        horizontalInput = Input.GetAxis("Horizontal");

        // Aceleración con W
        if (Input.GetKey(KeyCode.W))
        {
            forwardSpeed = speed + acceleration;
        }
        else
        {
            forwardSpeed = speed;
        }
    }

    private void FixedUpdate()
    {
        if (!canMove) return; // Bloqueado si tutorial no terminado

        Vector3 forwardMove = transform.forward * forwardSpeed;
        Vector3 horizontalMove = transform.right * horizontalInput * speed * horizontalMultiplier;

        rb.velocity = forwardMove + horizontalMove;
    }
}
