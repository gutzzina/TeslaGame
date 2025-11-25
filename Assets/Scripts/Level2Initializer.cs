using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level2Initializer : MonoBehaviour
{
    void Start()
    {
        // Asegúrate de que este script se ejecute al inicio del Nivel 2.
        
        // Desactivar la generación de trivia
        QuizManager.triviaGeneracionActivada = false;
        
        // Opcional: Destruir el QuizManager si no se necesita en el Nivel 2
        GameObject quizManager = GameObject.FindWithTag("GameManager");
        if (quizManager != null)
        {
            Destroy(quizManager);
        }
    }
}
