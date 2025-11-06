using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Variables de Movimiento Base
    public float baseSpeed = 5f;            // Velocidad base inicial.
    public float horizontalMultiplier = 2f;
    public Rigidbody rb;

    // Variables de Control de Velocidad (Teclas 1 y 2)
    public float speedIncrement = 5f;        // Cuánto aumenta/disminuye la velocidad con cada pulsación de '1' o '2'
    public float maxSpeedLimit = 30f;       // Límite máximo de 'currentSpeed'
    public float minSpeedLimit = 5f;        // Límite mínimo de 'currentSpeed'

    // Variables internas
    [HideInInspector] public bool canMove = false; // Bloquea movimiento al inicio
    float horizontalInput;
    float currentSpeed; // La velocidad que varía con '1' y '2'

    private void Start()
    {
        currentSpeed = baseSpeed; // Inicializamos la velocidad actual con la base
    }

    private void Update()
    {
        if (!canMove) return; // Bloqueado si tutorial no terminado

        horizontalInput = Input.GetAxis("Horizontal");

        // *** Lógica de Aumento de Velocidad (Tecla '2') ***
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            // Aumenta currentSpeed, sin exceder el límite máximo
            currentSpeed = Mathf.Min(currentSpeed + speedIncrement, maxSpeedLimit);
            Debug.Log("Velocidad Actual: " + currentSpeed); // Opcional: para ver la velocidad en la Consola
        }

        // *** Lógica de Disminución de Velocidad (Tecla '1') ***
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            // Disminuye currentSpeed, sin bajar del límite mínimo
            currentSpeed = Mathf.Max(currentSpeed - speedIncrement, minSpeedLimit);
            Debug.Log("Velocidad Actual: " + currentSpeed); // Opcional: para ver la velocidad en la Consola
        }
        
        // forwardSpeed ya no es necesaria, usaremos directamente currentSpeed en FixedUpdate
    }

    private void FixedUpdate()
    {
        if (!canMove) return; // Bloqueado si tutorial no terminado

        // El movimiento hacia adelante usa la velocidad actual (currentSpeed)
        Vector3 forwardMove = transform.forward * currentSpeed;
        
        // El movimiento horizontal usa la velocidad actual y el multiplicador lateral
        Vector3 horizontalMove = transform.right * horizontalInput * currentSpeed * horizontalMultiplier;

        rb.velocity = forwardMove + horizontalMove;
    }
}