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

            // 2. Notificar al GameManager que active la Trivia
            // Usamos FindObjectOfType para simplificar, pero en un juego grande usarías un Singleton.
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.ActivarTrivia();
            }
        }
    }
}
