using UnityEngine;
/* using UnityEngine.InputSystem; */

public class PlayerMovement : MonoBehaviour
{
    // Variables de Movimiento Base
    public float baseSpeed = 200f;
    public float horizontalMultiplier = 2f;
    public Rigidbody rb;

    // Control de Velocidad (Volante / Teclas)
    public float speedIncrement = 3f;
    public float maxSpeedLimit = 100f;
    public float minSpeedLimit = 10f;

    // Variables internas
    [HideInInspector] public bool canMove = false;
    float horizontalInput;
    float currentSpeed;

    // ⭐ AGREGADO: persistencia correcta del input del volante
    private bool leverPressed = false;

    [Header("Detección de Esquiva")]
    public float distanciaSeguridad = 15f;
    public LayerMask obstaculoLayer;

    [Header("Movimiento de Esquiva")]
    public float velocidadEsquiva = 8f;
    private float targetX;
    private bool isDodging = false;

    private readonly float[] CarrilesX = { -3.2f, 0f, 3.4f };
    public float laneChangeCheckDistance = 10f;

    private void Start()
    {
        currentSpeed = baseSpeed;
    }

    private void Update()
    {
        ChequearObstaculoParaEsquivar();

        if (!canMove) return;

        horizontalInput = Input.GetAxis("Horizontal");

        // ⭐ LÓGICA DE VELOCIDAD CON VOLANTE (CORREGIDA)
        float leverInput = Input.GetAxis("Vertical");

        // Palanca hacia delante
        if (!leverPressed && leverInput > 0.9f)
        {
            leverPressed = true;
            currentSpeed = Mathf.Min(currentSpeed + speedIncrement, maxSpeedLimit);
        }

        // Palanca hacia atrás
        if (!leverPressed && leverInput < -0.9f)
        {
            leverPressed = true;
            currentSpeed = Mathf.Max(currentSpeed - speedIncrement, minSpeedLimit);
        }

        // Zona muerta: cuando vuelve al centro, permite otro pulso
        if (leverInput < 0.1f && leverInput > -0.1f)
        {
            leverPressed = false;
        }
    }

    private void FixedUpdate()
    {
        if (!canMove) return;

        Vector3 forwardMove = transform.forward * currentSpeed;
        Vector3 horizontalMove;

        if (isDodging)
        {
            float newX = Mathf.Lerp(transform.position.x, targetX, Time.fixedDeltaTime * velocidadEsquiva);
            transform.position = new Vector3(newX, transform.position.y, transform.position.z);
            horizontalMove = Vector3.zero;

            if (Mathf.Abs(transform.position.x - targetX) < 0.1f)
                isDodging = false;
        }
        else
        {
            horizontalMove = transform.right * horizontalInput * currentSpeed * horizontalMultiplier;
        }

        rb.velocity = new Vector3(0, rb.velocity.y, forwardMove.z);

        if (!isDodging)
            rb.velocity = forwardMove + horizontalMove;
    }

    void ChequearObstaculoParaEsquivar()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, distanciaSeguridad, obstaculoLayer))
        {
            if (hit.collider.CompareTag("Obstacle"))
                IniciarEsquivaAutomatica();
        }
    }

    void IniciarEsquivaAutomatica()
    {
        if (isDodging) return;

        float currentX = transform.position.x;
        float currentLaneX = CarrilesX[0];
        float minDiff = float.MaxValue;

        foreach (float lane in CarrilesX)
        {
            if (Mathf.Abs(currentX - lane) < minDiff)
            {
                minDiff = Mathf.Abs(currentX - lane);
                currentLaneX = lane;
            }
        }

        float targetLaneX = -999f;
        int currentIndex = System.Array.IndexOf(CarrilesX, currentLaneX);

        if (currentIndex > 0)
        {
            float leftLaneX = CarrilesX[currentIndex - 1];
            if (!Physics.Raycast(transform.position, transform.right * -1, laneChangeCheckDistance, obstaculoLayer))
                targetLaneX = leftLaneX;
        }

        if (targetLaneX == -999f && currentIndex < CarrilesX.Length - 1)
        {
            float rightLaneX = CarrilesX[currentIndex + 1];
            if (!Physics.Raycast(transform.position, transform.right, laneChangeCheckDistance, obstaculoLayer))
                targetLaneX = rightLaneX;
        }

        if (targetLaneX != -999f)
        {
            targetX = targetLaneX;
            isDodging = true;
        }
        else
        {
            Debug.LogWarning("No hay carril libre.");
        }
    }
}



