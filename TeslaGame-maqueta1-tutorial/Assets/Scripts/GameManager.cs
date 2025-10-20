using System.Collections;
using System.Collections.Generic;
using System.Linq; // Necesario para OrderBy y ToList

using UnityEngine;
using UnityEngine.UI; // Necesario para el array de Buttons
using TMPro; // Necesario para TMP_Text

public class GameManager : MonoBehaviour
{
    public GameObject panelTrivia; // El panel de UI que contiene la pregunta
    public TMP_Text textoPregunta;
    
    // Referencias a los botones y sus textos (asumiendo 3 botones A, B, C)
    public TMP_Text[] textosBotonesRespuestas; // Arrastra los 3 componentes TMP_Text aquí
    public Button[] botonesRespuestas; // Arrastra los 3 componentes Button aquí

    [Header("Base de Datos de Preguntas")]
    // Lista donde cargarás todas tus preguntas en el Inspector
    public List<PreguntaTrivia> poolDePreguntas; 

    // Guarda la lista original que configuras en el Inspector
    private List<PreguntaTrivia> poolOriginal;

    private int indiceRespuestaCorrectaActual; // Guarda la posición barajada de la respuesta correcta

    void Start()
    {
    // Copia el contenido configurado en el Inspector (poolDePreguntas) a una copia de seguridad (poolOriginal)
        if (poolDePreguntas != null)
        {
            poolOriginal = new List<PreguntaTrivia>(poolDePreguntas);
        }
        // Inicialmente, el panel de trivia está oculto
        if (panelTrivia != null)
        {
            panelTrivia.SetActive(false);
        }
        // Aseguramos que el juego arranca corriendo
        Time.timeScale = 1f;
    }

    void CargarNuevaPregunta()
    {
    // 1. CHEQUEO Y RECARGA (MOVIDO AL INICIO)
        if (poolDePreguntas == null || poolDePreguntas.Count == 0)
        {
            Debug.Log("Todas las preguntas respondidas. Recargando pool...");
            
            // RECUPERAR COPIA DE SEGURIDAD
            if (poolOriginal == null || poolOriginal.Count == 0)
            {
                Debug.LogError("Pool de preguntas original vacío y sin copia de seguridad.");
                return;
            }
            // Creamos una nueva lista a partir del original para seguir barajando sin repetir
            poolDePreguntas = new List<PreguntaTrivia>(poolOriginal); 
        }

        // 2. Seleccionar y remover la pregunta
        int indiceAleatorio = Random.Range(0, poolDePreguntas.Count);
        PreguntaTrivia preguntaSeleccionada = poolDePreguntas[indiceAleatorio];
        poolDePreguntas.RemoveAt(indiceAleatorio);

        // 3. Mostrar la pregunta
        textoPregunta.text = preguntaSeleccionada.textoPregunta;

        // 4. Crear una lista barajable (Shuffle) de las respuestas
        List<string> respuestasBarajadas = preguntaSeleccionada.respuestas.OrderBy(x => Random.value).ToList();

        // 5. Determinar la longitud segura para el bucle
        // Usamos el número más pequeño entre botones y respuestas disponibles
        int numBotones = textosBotonesRespuestas.Length;
        int numRespuestasDisponibles = respuestasBarajadas.Count;
        int longitudBucleSegura = Mathf.Min(numBotones, numRespuestasDisponibles); // <-- ¡LA CLAVE DE LA SOLUCIÓN!

        // 6. Asignar las respuestas a los botones y encontrar el índice correcto
        indiceRespuestaCorrectaActual = -1;

        for (int i = 0; i < numBotones; i++)
        {
            if (i < longitudBucleSegura)
            {
                // Asigna texto y activa el botón si hay respuesta
                botonesRespuestas[i].gameObject.SetActive(true);
                textosBotonesRespuestas[i].text = respuestasBarajadas[i];
                
                // Si la respuesta barajada coincide con la respuesta correcta original (índice 0)
                if (respuestasBarajadas[i] == preguntaSeleccionada.respuestas[0])
                {
                    indiceRespuestaCorrectaActual = i; 
                }
            }
            else
            {
                // Desactiva el botón si no hay más respuestas disponibles
                botonesRespuestas[i].gameObject.SetActive(false);
            }
        }
        if (indiceRespuestaCorrectaActual == -1)
        {
            Debug.LogError("ERROR DE CONFIGURACIÓN: No se pudo encontrar la respuesta correcta después del barajado. Revisa tu lista de respuestas en el Inspector.");
        }
    }
    
    // --- Lógica de Respuesta ---
    
    public void VerificarRespuesta(int indiceBotonPresionado)
    {
        if (indiceBotonPresionado == indiceRespuestaCorrectaActual)
        {
            Debug.Log("¡Respuesta Correcta!");
            ContinuarJuego();
        }
        else
        {
            Debug.Log("Respuesta Incorrecta. Inténtalo de nuevo.");
            // Lógica de penalización o reintento.
        }
    }

    public void ActivarTrivia()
    {
        // 1. Pausar el Juego
        Time.timeScale = 0f; 

        // 2. Mostrar la UI de Trivia
        panelTrivia.SetActive(true); 

        // 3. Cargar Pregunta
        CargarNuevaPregunta(); 
    }

    public void ContinuarJuego()
    {
        // 1. Ocultar la UI de Trivia
        panelTrivia.SetActive(false);

        // 2. Reanudar el Juego
        Time.timeScale = 1f; 
    }
    
}