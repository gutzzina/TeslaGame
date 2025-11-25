using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriviaSectionController : MonoBehaviour
{
    // El RoadGenerator asignará esto (0, 1, 2...)
    [HideInInspector] public int questionID; 

    // ¡Asigna el script CollectibleController del prefab aquí en el Inspector!
    public CollectibleController collectibleController; 

    // ¡ASIGNA ESTO EN EL INSPECTOR DEL PREFAB! Es el objeto que tiene el SpriteRenderer.
    public SpriteRenderer collectibleVisualRenderer; 
    
    // Referencia local al Manager
    private QuizManager quizManager;
    
    void Awake()
    {
        // 1. ENCONTRAR EL QUIZMANAGER EN TIEMPO DE EJECUCIÓN
        GameObject managerObject = GameObject.FindWithTag("GameManager");
        
        if (managerObject != null)
        {
            quizManager = managerObject.GetComponent<QuizManager>();
        }
        
        if (quizManager == null)
        {
            Debug.LogError("QuizManager no encontrado. Asegúrate de que el objeto GameManager tiene el Tag 'GameManager' y el componente QuizManager.");
        }
    }

    void Start()
    {
        // Pasamos el ID al CollectibleController
        if (collectibleController != null)
        {
            // Asumimos que CollectibleController tiene una variable pública 'triviaID'
            collectibleController.triviaID = questionID; 
        }
        // 2. Aplicar el Sprite correcto
        if (quizManager != null && collectibleVisualRenderer != null)
        {
            // Verificamos que el ID esté dentro del rango del array de sprites
            if (questionID >= 0 && questionID < quizManager.collectibleSprites.Length)
            {
                // Asignamos el sprite del array al componente local del prefab
                collectibleVisualRenderer.sprite = quizManager.collectibleSprites[questionID];
            }
            else
            {
                Debug.LogWarning("El ID de la pregunta (" + questionID + ") está fuera del rango de sprites asignados en QuizManager.");
            }
        }
        
        // Opcional: Destruir este controlador una vez que ha pasado el ID.
        Destroy(this);
    }
}
