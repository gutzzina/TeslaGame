using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BarrierTiler : MonoBehaviour
{
    [Tooltip("La longitud real del segmento de barrera en el eje Z.")]
    public float longitudBarrera = 50f; 

    [Tooltip("Cuántas copias de esta barrera hay en la escena (ej. 3 para 3 segmentos seguidos).")]
    public int numeroDeCopiasEnEscena = 3; 

    private Transform playerTransform; // Referencia al Transform de tu jugador

    void Start()
    {
        // Busca al jugador. Asegúrate de que tu carro tiene la etiqueta "Player".
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogError("BarrierTiler: No se encontró un objeto con la etiqueta 'Player'. " +
                           "¡Asegúrate de que tu carro tiene esta etiqueta!");
            enabled = false; // Desactiva el script si no encuentra al jugador
        }

        // Opcional: Para verificar que la longitud de la barrera está configurada
        if (longitudBarrera <= 0)
        {
            Debug.LogWarning("BarrierTiler: La longitudBarrera no está configurada o es cero en " + gameObject.name + ". " +
                             "Mide tu barrera y asigna el valor correcto.");
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Calcula la distancia desde el pivote de ESTA barrera hasta el jugador en el eje Z.
        // Si el pivote de la barrera está al inicio (como hemos configurado):
        float distanciaDesdeInicioBarreraAlJugador = playerTransform.position.z - transform.position.z;

        // Si el jugador ha pasado completamente esta barrera...
        if (distanciaDesdeInicioBarreraAlJugador >= longitudBarrera)
        {
            // Calcula el desplazamiento total necesario para mover la barrera al final del ciclo.
            // Esto es la longitud de TODAS las barreras que hay en el escenario.
            float desplazamientoTotal = longitudBarrera * numeroDeCopiasEnEscena;

            // Mueve la barrera a su nueva posición, justo después de la última barrera del ciclo.
            transform.position = new Vector3(
                transform.position.x,
                transform.position.y,
                transform.position.z + desplazamientoTotal
            );
        }
    }
}