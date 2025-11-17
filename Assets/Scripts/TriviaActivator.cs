using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriviaActivator : MonoBehaviour
{
    // Etiqueta (Tag) que debe tener tu coche (Player)
    private const string PlayerTag = "Player"; 

    void OnTriggerEnter(Collider other)
    {
        // Comprueba si el objeto que colisionó es el jugador
        if (other.CompareTag(PlayerTag))
        {
            // 1. Destruir el coleccionable para que no se active de nuevo
            Destroy(gameObject);

            // --- Ya no llama a la trivia ---
            // Acá podés poner lo que quieras que pase al tocar el trigger
            // Por ejemplo, mostrar un mensaje, imagen, o pasar de fase:
            // MostrarImagenFase1();
            // CargarSiguienteEscena();
        }
    }
}
