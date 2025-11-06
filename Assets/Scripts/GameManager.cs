using System.Collections;
using System.Collections.Generic;
using System.Linq; // Necesario para OrderBy y ToList

using UnityEngine;
using UnityEngine.UI; // Necesario para el array de Buttons
using TMPro; // Necesario para TMP_Text

// *************************************************************************
// NOTA IMPORTANTE: Asegúrate de que las clases PreguntaTrivia y OpcionRespuesta 
// tienen las propiedades EXACTAS que se usan aquí (ej. 'opciones', 'imagenResultadoCorrecto').
// *************************************************************************

public class GameManager : MonoBehaviour
{
    // --- Referencias UI ---
    public GameObject panelTrivia; 
    public Image imagenFondoPregunta; // El cartel grande de la pregunta
    public Button[] botonesRespuestas; // Los botones con sus Image para las opciones

    // --- Data de Preguntas ---
    [Header("Base de Datos de Preguntas")]
    public List<PreguntaTrivia> poolDePreguntas; 
    private List<PreguntaTrivia> poolOriginal;

    // --- Variables de Estado ---
    private List<OpcionRespuesta> opcionesActuales; // Guarda las opciones barajadas de la ronda
    private int indiceRespuestaCorrectaActual = -1; 
    private int indiceSeleccionadoPorTeclado = 0; 
        
    [Header("Secuencia Informativa")]
    public GameObject panelSecuencia; // Contenedor del slideshow
    public Image imagenSecuencia;     // Componente Image para mostrar los slides
    public float tiempoEntrePantallas = 5.0f; // Tiempo de espera (5 segundos)

    private PreguntaTrivia preguntaRespondida; // Guarda la pregunta removida del pool (con su secuencia)
    private List<Sprite> secuenciaActual;      // La lista de slides que se está mostrando actualmente
    private int indicePantallaActual = 0;      // Contador de slide actual


    // --- Variables de Resultado Visual (si usas color) ---
    // Si solo usas PNGs, puedes ignorar los colores y solo usar Color.white en el código
    public Color colorSeleccionado = Color.yellow; 

    void Start()
    {
        if (poolDePreguntas != null)
        {
            poolOriginal = new List<PreguntaTrivia>(poolDePreguntas);
        }
        if (panelTrivia != null)
        {
            panelTrivia.SetActive(false);
        }
        if (panelSecuencia != null)
        {
            panelSecuencia.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (panelTrivia != null && panelTrivia.activeSelf)
        {
            // Navegación con flechas
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                NavegarOpcion(1); 
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                NavegarOpcion(-1); 
            }
            
            // Confirmación con Enter o Espacio
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            {
                VerificarRespuesta(indiceSeleccionadoPorTeclado);
            }
        }
    }

    // --- LÓGICA DE TRIVIA ---

    void CargarNuevaPregunta()
    {
        // 1. CHEQUEO Y RECARGA
        if (poolDePreguntas == null || poolDePreguntas.Count == 0)
        {
            if (poolOriginal == null || poolOriginal.Count == 0)
            {
                Debug.LogError("Pool de preguntas original vacío y sin copia de seguridad.");
                return;
            }
            poolDePreguntas = new List<PreguntaTrivia>(poolOriginal); 
        }

       // 2. Seleccionar y remover la pregunta (Usamos una variable LOCAL para trabajar)
        int indiceAleatorio = Random.Range(0, poolDePreguntas.Count);
        PreguntaTrivia preguntaSeleccionada = poolDePreguntas[indiceAleatorio]; // <-- ¡Declaramos la variable local aquí!
        poolDePreguntas.RemoveAt(indiceAleatorio);

        // ¡ALMACENAMOS la pregunta completa en la variable de CLASE para la secuencia!
        preguntaRespondida = preguntaSeleccionada;

        // 3. Mostrar el cartel de fondo
        if (imagenFondoPregunta != null && preguntaSeleccionada.imagenCartelPregunta != null)
        {
            imagenFondoPregunta.sprite = preguntaSeleccionada.imagenCartelPregunta;
            imagenFondoPregunta.SetNativeSize(); 
        }

        // 4. BARAJAR OPCIONES
        List<OpcionRespuesta> opcionesBarajadas = preguntaSeleccionada.opciones.OrderBy(x => Random.value).ToList();
        opcionesActuales = opcionesBarajadas; // Guardamos la lista barajada

        // 5. Asignar Sprites a botones y encontrar la Correcta
        int numBotones = botonesRespuestas.Length;
        int numRespuestasDisponibles = opcionesActuales.Count;
        int longitudBucleSegura = Mathf.Min(numBotones, numRespuestasDisponibles); 
        
        indiceRespuestaCorrectaActual = -1; 

        for (int i = 0; i < numBotones; i++)
        {
            Image imagenBoton = botonesRespuestas[i].GetComponent<Image>();

            if (imagenBoton != null)
            {
                imagenBoton.color = Color.white; 
            }

            if (i < longitudBucleSegura)
            {
                // A. Asigna Sprite (Estado Normal) y activa
                botonesRespuestas[i].gameObject.SetActive(true);
                if (imagenBoton != null)
                {
                    // Usa imagenRespuestaNormal para el estado inicial
                    imagenBoton.sprite = opcionesActuales[i].imagenRespuestaNormal; 
                    imagenBoton.SetNativeSize(); 
                }

                // B. Encontrar la Correcta
                if (opcionesActuales[i].esCorrecta)
                {
                    indiceRespuestaCorrectaActual = i; 
                }
            }
            else
            {
                // Desactiva el botón
                botonesRespuestas[i].gameObject.SetActive(false);
            }
        }
        
        // C. Inicializar la selección por teclado
        indiceSeleccionadoPorTeclado = 0;
        ActualizarSeleccionVisual();
    }
    
    // --- LÓGICA DE NAVEGACIÓN ---

    void NavegarOpcion(int direccion)
    {
        if (opcionesActuales == null || opcionesActuales.Count == 0) return;
        
        // Mantenemos el índice dentro del rango de botones activos/disponibles
        int numBotonesActivos = opcionesActuales.Count;
        
        indiceSeleccionadoPorTeclado += direccion;
        
        if (indiceSeleccionadoPorTeclado < 0)
        {
            indiceSeleccionadoPorTeclado = numBotonesActivos - 1;
        }
        else if (indiceSeleccionadoPorTeclado >= numBotonesActivos)
        {
            indiceSeleccionadoPorTeclado = 0;
        }
        
        ActualizarSeleccionVisual();
    }

    void ActualizarSeleccionVisual()
    {
        if (opcionesActuales == null || opcionesActuales.Count == 0) return;

        for (int i = 0; i < botonesRespuestas.Length; i++)
        {
            Image imagenBoton = botonesRespuestas[i].GetComponent<Image>();

            // Solo actualizamos botones activos
            if (imagenBoton != null && i < opcionesActuales.Count)
            {
                imagenBoton.color = Color.white;
                if (i == indiceSeleccionadoPorTeclado)
                {
                    // Usa el PNG de selección
                    imagenBoton.sprite = opcionesActuales[i].imagenRespuestaSeleccionada; 
                }
                else
                {
                    // Vuelve al PNG normal
                    imagenBoton.sprite = opcionesActuales[i].imagenRespuestaNormal; 
                }
                imagenBoton.SetNativeSize();
            }
        }
    }

    // --- LÓGICA DE RESULTADO Y CONTINUACIÓN ---
    
    public void VerificarRespuesta(int indiceBotonPresionado)
    {
        if (indiceBotonPresionado >= opcionesActuales.Count) return; // Fuera de rango
        
        // Desactivar la interacción para evitar múltiples respuestas
        foreach (Button btn in botonesRespuestas)
        {
            btn.interactable = false;
        }

        MostrarResultadoVisualFinal(indiceBotonPresionado);

        // Almacenamos la secuencia de la pregunta respondida
        if (preguntaRespondida != null)
        {
            secuenciaActual = preguntaRespondida.secuenciaInformativa;
            // VERIFICACIÓN CLAVE: MIRA LA CONSOLA
            if (secuenciaActual == null || secuenciaActual.Count == 0)
            {
                Debug.LogError("ERROR: La lista 'secuenciaInformativa' está vacía para la pregunta actual en el Inspector.");
            }
        }

        // Inicia el flujo de la secuencia informativa
        StopAllCoroutines(); 
        StartCoroutine(EsperarRetrasoInicialYContinuar(2.0f));
    }

    IEnumerator EsperarRetrasoInicialYContinuar(float tiempoEspera)
    {
        // Esperamos el tiempo real, ignorando Time.timeScale = 0f.
        yield return new WaitForSecondsRealtime(tiempoEspera); 

        // Una vez que termina la espera, iniciamos el flujo.
        ContinuarDespuesDeTrivia();
    }

    void IniciarFlujoSecuencia()
    {
        // Esta función simplemente llama al flujo que estaba antes en VerificarRespuesta
        ContinuarDespuesDeTrivia();
    }

    void MostrarResultadoVisualFinal(int indiceRespuestaElegida)
    {
        if (opcionesActuales == null || opcionesActuales.Count == 0) return;

        for (int i = 0; i < opcionesActuales.Count; i++)
        {
            Image imagenBoton = botonesRespuestas[i].GetComponent<Image>();
            
            if (imagenBoton != null)
            {
                // Asigna la imagenResultadoFinal correspondiente
                imagenBoton.color = Color.white; 
                imagenBoton.sprite = opcionesActuales[i].imagenResultadoFinal;
                imagenBoton.SetNativeSize();
            }
        }
    }

    void ContinuarDespuesDeTrivia()
    {
        // 1. Ocultar la UI de Trivia
        panelTrivia.SetActive(false);
        Debug.Log("DEBUG2: Trivia Oculta. Chequeando Secuencia.");

        // Chequeo: ¿Hay una secuencia para mostrar?
        if (secuenciaActual != null && secuenciaActual.Count > 0)
        {
            Debug.Log("DEBUG3: Secuencia ENCONTRADA con " + secuenciaActual.Count + " slides.");
            // 2. Mostrar la UI de la secuencia informativa
            if (panelSecuencia != null)
            {
                panelSecuencia.SetActive(true);
                Debug.Log("DEBUG4: Panel Secuencia ACTIVADO.");
            }
            
            // 3. Iniciar el slideshow
            indicePantallaActual = 0;
            MostrarSiguientePantalla();
        }
        else
        {
            Debug.LogWarning("DEBUG: Secuencia NULA o VACÍA. Finalizando.");
            // Si no hay secuencia, saltamos directamente a reanudar el juego
            FinalizarSecuencia(); 
        }
    }

    void MostrarSiguientePantalla()
    {
        if (secuenciaActual == null)
        {
            FinalizarSecuencia();
            return;
        }

        if (indicePantallaActual < secuenciaActual.Count)
        {
            // 1. Asignar la imagen de la secuencia actual
            imagenSecuencia.sprite = secuenciaActual[indicePantallaActual];
            imagenSecuencia.SetNativeSize(); 
            
            indicePantallaActual++; // Avanza al siguiente slide
            
            // 2. Programar la siguiente llamada usando una Coroutine
            // ¡La clave! Usamos Time.realtimeSinceStartup, que ignora Time.timeScale = 0f.
            StartCoroutine(EsperarYMostrarSiguiente()); 
        }
        else
        {
            // Si la secuencia terminó
            FinalizarSecuencia();
        }
    }
    

    IEnumerator EsperarYMostrarSiguiente() // Renombrada para claridad
    {
        // Espera 'tiempoEntrePantallas' segundos de tiempo real.
        yield return new WaitForSecondsRealtime(tiempoEntrePantallas); 
        
        // Una vez que pasa el tiempo, pasamos a la siguiente pantalla
        MostrarSiguientePantalla();
    }

    void FinalizarSecuencia()
    {
        // Ocultar la UI de la secuencia
        if (panelSecuencia != null)
        {
            panelSecuencia.SetActive(false);
        }
        
        // Reanudar el juego
        ContinuarJuego(); // Esta función restablece Time.timeScale = 1f
        
        // Limpieza
        secuenciaActual = null; 
    }

    public void ActivarTrivia()
    {
        Time.timeScale = 0f; 
        panelTrivia.SetActive(true); 
        CargarNuevaPregunta(); 
    }

    public void ContinuarJuego()
    {
        panelTrivia.SetActive(false);
        Time.timeScale = 1f; 
    }
}