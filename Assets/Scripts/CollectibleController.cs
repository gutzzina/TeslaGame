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

    public int triviaID;

    private QuizManager quizManager;

    public static event System.Action<int> OnCollectibleCollected;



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

        GameObject managerObject = GameObject.FindWithTag("GameManager");
        if (managerObject != null)
        {
            quizManager = managerObject.GetComponent<QuizManager>();
        }
        
        if (quizManager == null)
        {
            Debug.LogError("CollectibleController: No se encontró el componente QuizManager en la escena. Asegúrate de que el objeto GameManager tenga el Tag 'GameManager'.");
        }
    
    }

    private void OnTriggerEnter(Collider other)
    {
    if (other.gameObject.CompareTag("Player"))
        {
            // AÑADE ESTA LÍNEA TEMPORALMENTE
            Debug.Log("Coleccionable ID: " + triviaID + " chocado. Activando pregunta."); 
            
            if (quizManager != null)
            {
                quizManager.ShowQuestion(triviaID); 
            }

            gameObject.SetActive(false); 
        }
    }
}
