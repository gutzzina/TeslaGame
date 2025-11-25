using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollowAndRoll : MonoBehaviour
{
    [Header("Referencias")]
    public Transform targetCarTransform; // El Transform de tu carro/jugador

    [Header("Inclinación de Cámara (Roll)")]
    [Tooltip("Grados máximos de inclinación lateral de la cámara.")]
    public float maxRollAngle = 10f; 

    [Tooltip("Velocidad a la que la cámara se inclina hacia los lados.")]
    public float rollSpeed = 5f; 

    [Tooltip("Velocidad a la que la cámara regresa a la posición vertical.")]
    public float returnRollSpeed = 3f; 

    private Quaternion initialLocalRotation; // La rotación local inicial de la cámara

    void Start()
    {
        // Al inicio, guardamos la rotación local original de la cámara.
        // Asumimos que la cámara es hija del carro o de un objeto contenedor.
        initialLocalRotation = transform.localRotation; 

        if (targetCarTransform == null)
        {
            Debug.LogError("CameraFollowAndRoll: ¡Asigna el Transform del carro en el Inspector!");
            enabled = false;
        }
    }

    void LateUpdate() // Usar LateUpdate para asegurar que el carro ya se movió
    {
        if (targetCarTransform == null) return;

        // --- Paso 1: Obtener la entrada de giro del jugador ---
        // Asumiendo que usas el input horizontal para girar (ej: A/D o flechas izquierda/derecha)
        float horizontalInput = Input.GetAxis("Horizontal"); 

        // --- Paso 2: Calcular el ángulo de inclinación deseado ---
        float targetRollAngle = 0f;

        if (horizontalInput != 0)
        {
            // Si hay input, inclinamos la cámara en la dirección del input
            // Multiplicamos por -1 para que el roll sea natural (girar a la derecha, inclinar a la derecha)
            targetRollAngle = -horizontalInput * maxRollAngle; 
        }
        // Si horizontalInput es 0, targetRollAngle ya es 0, lo que hará que vuelva al centro.

        // --- Paso 3 y 4: Interpolar Suavemente la Inclinación ---
        // Queremos mantener la rotación X e Y (pitch y yaw) y solo afectar la Z (roll).
        // Por eso trabajamos con Euler Angles para la Z y luego lo convertimos a Quaternion.

        // Obtener la rotación local actual de la cámara
        Vector3 currentEulerAngles = transform.localRotation.eulerAngles;

        // Calcular la nueva inclinación Z (roll) usando Lerp
        float currentRoll = currentEulerAngles.z;
        // Normalizar los ángulos para que Lerp funcione bien con valores negativos y positivos cruzando 360/0
        if (currentRoll > 180) currentRoll -= 360; 

        float lerpSpeed = (horizontalInput != 0) ? rollSpeed : returnRollSpeed;
        float newRoll = Mathf.Lerp(currentRoll, targetRollAngle, Time.deltaTime * lerpSpeed);

        // Aplicar la nueva rotación (solo en el eje Z)
        transform.localRotation = Quaternion.Euler(initialLocalRotation.eulerAngles.x, initialLocalRotation.eulerAngles.y, newRoll);
    }
}
