using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriviaSectionController : MonoBehaviour
{
    // El RoadGenerator asignará esto (0, 1, 2...)
    [HideInInspector] public int questionID; 

    // ¡Asigna el script CollectibleController del prefab aquí en el Inspector!
    public CollectibleController collectibleController; 
    
    void Start()
    {
        // Pasamos el ID al CollectibleController
        if (collectibleController != null)
        {
            // Asumimos que CollectibleController tiene una variable pública 'triviaID'
            collectibleController.triviaID = questionID; 
        }
        else
        {
            Debug.LogError("CollectibleController no está asignado en TriviaSectionController.");
        }
        
        // Opcional: Destruir este controlador una vez que ha pasado el ID.
        Destroy(this);
    }
}
