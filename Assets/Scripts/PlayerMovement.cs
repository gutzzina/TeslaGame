using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Variables de Movimiento Base
    public float baseSpeed = 200f;            // Velocidad base inicial.
    public float horizontalMultiplier = 2f;
    public Rigidbody rb;

    // Variables de Control de Velocidad (Teclas 1 y 2)
    public float speedIncrement = 3f;        // Cuánto aumenta/disminuye la velocidad con cada pulsación de '1' o '2'
    public float maxSpeedLimit = 100f;       // Límite máximo de 'currentSpeed'
    public float minSpeedLimit = 10f;        // Límite mínimo de 'currentSpeed'

    // Variables internas
    [HideInInspector] public bool canMove = false; // Bloquea movimiento al inicio
    float horizontalInput;
    float currentSpeed; // La velocidad que varía con '1' y '2'

    [Header("Detección de Esquiva")]
    public float distanciaSeguridad = 15f; // Distancia para empezar a detectar
    public LayerMask obstaculoLayer;      // Layer solo para los autos/obstáculos

    [Header("Movimiento de Esquiva")]
    public float velocidadEsquiva = 8f; // Velocidad de Lerp
    private float targetX;               // La posición X del carril libre objetivo
    private bool isDodging = false;      // Bandera para saber si ya estamos esquivando

        // Definir las posiciones X de tus carriles
    private readonly float[] CarrilesX = { -3.2f, 0f, 3.4f };
    public float laneChangeCheckDistance = 10f; // Qué tan lejos chequea lateralmente

    private void Start()
    {
        currentSpeed = baseSpeed; // Inicializamos la velocidad actual con la base
    }

    private void Update()
    {
        ChequearObstaculoParaEsquivar();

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
        if (!canMove) return;

        // 1. Calcular el movimiento hacia adelante
        Vector3 forwardMove = transform.forward * currentSpeed;

        Vector3 horizontalMove;

        if (isDodging)
        {
            // 2a. Si está esquivando: Calcular la posición X deseada con Lerp
            float newX = Mathf.Lerp(transform.position.x, targetX, Time.fixedDeltaTime * velocidadEsquiva);
            
            // Calcular la VELOCIDAD lateral necesaria para alcanzar newX en el próximo frame
            float deltaX = newX - transform.position.x;
            
            // Mover la posición X directamente (Rompe la física, pero es efectivo para un carril)
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            
            // La velocidad horizontal del Rigidbody es cero o se ajusta al deltaX
            horizontalMove = Vector3.zero; // La posición X ya fue manejada por transform.position

            // Revisa si ya está en la posición
            if (Mathf.Abs(transform.position.x - targetX) < 0.1f)
            {
                isDodging = false;
            }
        }
        else 
        {
            // 2b. Si NO está esquivando: Usar la entrada del usuario
            horizontalMove = transform.right * horizontalInput * currentSpeed * horizontalMultiplier;
        }

        // 3. Aplicar la velocidad de avance (La velocidad horizontal ya fue manejada)
        // Nota: El movimiento horizontal del usuario se hace con rb.velocity, 
        // pero la esquiva se hace con transform.position para anular la física momentáneamente.
        
        // Si estás moviendo la posición X directamente con el Lerp, SÓLO aplica la velocidad Z aquí:
        rb.velocity = new Vector3(0, rb.velocity.y, forwardMove.z);
        
        // Si quieres que el usuario pueda seguir moviéndose después del Lerp, tendrás que reconciliar la posición X
        if (!isDodging)
        {
            rb.velocity = forwardMove + horizontalMove;
        }
    }

    void ChequearObstaculoParaEsquivar()
    {
        RaycastHit hit;
        // Dispara un rayo desde la posición actual del carro, en la dirección de avance (transform.forward)
        if (Physics.Raycast(transform.position, transform.forward, out hit, distanciaSeguridad, obstaculoLayer))
        {
            // Solo esquiva si el objeto golpeado es un obstáculo
            if (hit.collider.CompareTag("Obstacle")) 
            {
                // ¡Obstáculo detectado! Activa la lógica de movimiento.
                IniciarEsquivaAutomatica();
            }
        }
    }

    void IniciarEsquivaAutomatica()
    {
        if (isDodging) return;

        // 1. Obtener el carril actual del jugador
        float currentX = transform.position.x;
        float currentLaneX = CarrilesX[0]; // Inicializar con el primer carril
        float minDiff = float.MaxValue;

        // Encontrar el carril más cercano al jugador
        foreach (float lane in CarrilesX)
        {
            if (Mathf.Abs(currentX - lane) < minDiff)
            {
                minDiff = Mathf.Abs(currentX - lane);
                currentLaneX = lane;
            }
        }

        // 2. Intentar esquivar a un carril libre (izquierda primero)
        float targetLaneX = -999f; // Valor para indicar que no hay objetivo

        // Intentar carril izquierdo (si existe)
        int currentIndex = System.Array.IndexOf(CarrilesX, currentLaneX);
        if (currentIndex > 0) // El carril izquierdo existe
        {
            float leftLaneX = CarrilesX[currentIndex - 1];
            // Chequeo lateral: si el rayo lateral NO golpea un obstáculo
            if (!Physics.Raycast(transform.position, transform.right * -1, laneChangeCheckDistance, obstaculoLayer)) 
            {
                targetLaneX = leftLaneX;
            }
        }

        // Intentar carril derecho si el izquierdo no funciona o no existe
        if (targetLaneX == -999f && currentIndex < CarrilesX.Length - 1)
        {
            float rightLaneX = CarrilesX[currentIndex + 1];
            if (!Physics.Raycast(transform.position, transform.right * 1, laneChangeCheckDistance, obstaculoLayer))
            {
                targetLaneX = rightLaneX;
            }
        }
        
        // 3. Activar esquiva si se encontró un carril libre
        if (targetLaneX != -999f)
        {
            targetX = targetLaneX;
            isDodging = true;
            Debug.Log("Esquiva Activada. Objetivo X: " + targetX);
            // Aquí iría el código para mostrar el aviso de advertencia
        }
        else
        {
            // En un juego normal, esto sería un Game Over. Aquí puedes no hacer nada
            // o mostrar un aviso de "¡No había carril libre!"
            Debug.LogWarning("Obstáculo detectado, pero no hay carril libre para esquivar.");
        }
    }
}