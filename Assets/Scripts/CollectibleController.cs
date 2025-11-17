using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Playables;

public class CollectibleController : MonoBehaviour
{
    // Define un evento que se activará cuando se recoja el coleccionable
    // Esto es útil para que otros scripts (como el que controla la UI) puedan "escuchar"
    private PlayableDirector collectibleSequence;

    public string directorTag = "TimelineHandler";

    void Start()
    {
        // 2. Encuentra el objeto en la escena por su Tag y obtiene el componente.
        GameObject directorObject = GameObject.FindWithTag(directorTag);

        if (directorObject != null)
        {
            collectibleSequence = directorObject.GetComponent<PlayableDirector>();
        }

        if (collectibleSequence == null)
        {
            Debug.LogError("CollectibleController: No se encontró el componente PlayableDirector en la escena o el Tag es incorrecto.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("COLISIÓN DETECTADA. El objeto que chocó fue: " + other.gameObject.name);
        // Verifica si el objeto que colisionó es el jugador (asumiendo que tiene el tag "Player")
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("¡JUGADOR DETECTADO! Activando Timeline.");
            // 3. Activa la secuencia si se encontró la referencia.
            if (collectibleSequence != null)
            {
                collectibleSequence.Play();
            }
            
            // Desactiva o destruye el coleccionable
            gameObject.SetActive(false); 
        }
    }
}
