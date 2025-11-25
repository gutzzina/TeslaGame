using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;



// Estructura de una Opción de Respuesta
[System.Serializable]
public class AnswerData
{
    public Sprite defaultSprite;
    public Sprite activeSprite;
}

// Estructura de una Pregunta Completa
[System.Serializable]
public class Question
{
    public Sprite questionImage;
    public AnswerData[] answers = new AnswerData[3];
    public int correctAnswerIndex = 0; // 0=A, 1=B, 2=C
    public Sprite correctFeedbackImage;
    public Sprite incorrectFeedbackImage;
}

public class QuizManager : MonoBehaviour
{
    // Referencia al altavoz de efectos de sonido
    public AudioSource sfxSource;

    // Clips de audio
    public AudioClip correctFX;
    public AudioClip incorrectFX;
    public AudioClip showQuestionFX;


    // NUEVO: Array para los Sprites de los coleccionables (asignados en el Inspector)
    public Sprite[] collectibleSprites; 

    public Image[] progressPins = new Image[3];
    public Sprite[] pinOnSprite = new Sprite[3];

    public static bool triviaGeneracionActivada = true;
    // NUEVA VARIABLE: Bandera global para RoadGenerator
    [HideInInspector] public bool isSequenceActive = false;

    private bool povInUse = false; 

    // Todas las preguntas se asignan aquí, en el Inspector
    public Question[] allQuestions; 
    private Question currentQuestion;

    // Referencias a UI
    public GameObject questionPanel;
    public Image questionDisplayImage;
    public Button[] answerButtons = new Button[3];
    public GameObject feedbackPanel;
    public Image feedbackImageDisplay;
    
    // Control de juego
    private int selectedAnswerIndex = 0;
    private bool awaitingInput = false;

    // El ID del coleccionable que acaba de chocar (0, 1, 2...)
    private int collectibleID = 0; 

    public PlayableDirector[] triviaSequences;

    // ESTA FUNCIÓN SERÁ LLAMADA POR EL SIGNAL DE TIMELINE
    public void ActivateQuizMode()
    {   
        // 1. Pausa el juego
        Time.timeScale = 0f; 

        // Reproducir sonido de mostrar pregunta
        sfxSource.PlayOneShot(showQuestionFX);
        
        // 2. Activa el panel de preguntas
        questionPanel.SetActive(true);
        awaitingInput = true;
        
        // El resto de la carga de UI ya se hizo en ShowQuestion
    }

    // FUNCIÓN LLAMADA POR EL SIGNAL EMITTER DEL TIMELINE DE LA PREGUNTA 1 (ID 0)
    public void SetPinOneOn()
    {
        UpdateProgressPin(0);
    }

    // FUNCIÓN LLAMADA POR EL SIGNAL EMITTER DEL TIMELINE DE LA PREGUNTA 2 (ID 1)
    public void SetPinTwoOn()
    {
        UpdateProgressPin(1);
    }

    // FUNCIÓN LLAMADA POR EL SIGNAL EMITTER DEL TIMELINE DE LA PREGUNTA 3 (ID 2)
    public void SetPinThreeOn()
    {
        UpdateProgressPin(2);
    }

    // Lógica central que cambia el sprite
    private void UpdateProgressPin(int pinIndex)
    {
        if (pinIndex >= 0 && pinIndex < progressPins.Length && progressPins[pinIndex] != null && pinOnSprite != null)
        {
            progressPins[pinIndex].sprite = pinOnSprite[pinIndex];
            Debug.Log($"Pin {pinIndex + 1} encendido por Signal.");
        }
    }
    
    // --- MÉTODOS DE INICIO DE QUIZ ---
    public void ShowQuestion(int id)
    {
        // 1. Verificar si el ID de la pregunta es válido
        if (id >= 0 && id < allQuestions.Length)
        {
            // 1.1. Iniciar la Secuencia del Timeline
            if (id < triviaSequences.Length && triviaSequences[id] != null)
            {
                // --- LÍNEA DE VERIFICACIÓN ---
                Debug.Log("QuizManager: Reproduciendo Timeline ID: " + id); 
                // ------------------------------
                
                triviaSequences[id].Play(); // Reproduce el Timeline correspondiente al ID
            }
            else
            {
                Debug.LogError("Timeline no asignado para la pregunta ID: " + id);
                // Si el Timeline falla, pausamos el juego aquí directamente
                Time.timeScale = 0f; 
            }

            // 2. Cargar datos de la pregunta
            currentQuestion = allQuestions[id];
            collectibleID = id;

            // 3. Activar el estado y preparar la UI
            isSequenceActive = true; // Indica al RoadGenerator que la secuencia está en curso
            
            // La pausa (Time.timeScale = 0f) y la activación de questionPanel
            // DEBEN ser llamadas por un SIGNAL del Timeline, no en esta función.
            


            // 4. Cargar la imagen y las opciones
            questionDisplayImage.sprite = currentQuestion.questionImage;
            
            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].GetComponent<Image>().sprite = currentQuestion.answers[i].defaultSprite;
                int index = i;
                answerButtons[i].onClick.RemoveAllListeners();
                answerButtons[i].onClick.AddListener(() => SelectAnswer(index));
            }
            
            UpdateAnswerSelection(selectedAnswerIndex);
        }
        else
        {
            Debug.LogError("ID de coleccionable no válido: " + id + ". Reanudando juego.");
            Time.timeScale = 1f; 
        }
    }

    // --- NAVEGACIÓN Y SELECCIÓN (el código Update() sigue igual) ---

    void Update()
    {
            if (awaitingInput)
    {
        
        float povX = Input.GetAxis("POV_H");

        // -------------------------
        //   CONTROL DE DEBOUNCE
        // -------------------------
        if (Mathf.Abs(povX) < 0.5f)
        {
            povInUse = false; // Se soltó → listo para siguiente pulsación
        }

        // -------------------------
        //   MOVER IZQUIERDA
        // -------------------------
        if (!povInUse && povX < -0.5f)
        {
            povInUse = true;

            selectedAnswerIndex = (selectedAnswerIndex - 1 + answerButtons.Length) % answerButtons.Length;
            UpdateAnswerSelection(selectedAnswerIndex);
        }

        // -------------------------
        //   MOVER DERECHA
        // -------------------------
        else if (!povInUse && povX > 0.5f)
        {
            povInUse = true;

            selectedAnswerIndex = (selectedAnswerIndex + 1) % answerButtons.Length;
            UpdateAnswerSelection(selectedAnswerIndex);
        }

        // -------------------------
        //   CONFIRMAR SELECCIÓN
        // -------------------------
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) ||
        Input.GetKeyDown(KeyCode.Joystick1Button0))
        {
            SelectAnswer(selectedAnswerIndex);
        }

        // -------------------------
        //   CONTROLES ORIGINALES CON TECLADO
        // -------------------------
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            selectedAnswerIndex = (selectedAnswerIndex - 1 + answerButtons.Length) % answerButtons.Length;
            UpdateAnswerSelection(selectedAnswerIndex);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            selectedAnswerIndex = (selectedAnswerIndex + 1) % answerButtons.Length;
            UpdateAnswerSelection(selectedAnswerIndex);
        }
    }
    }

    private void UpdateAnswerSelection(int newIndex)
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            Image buttonImage = answerButtons[i].GetComponent<Image>();
            buttonImage.sprite = (i == newIndex) ? currentQuestion.answers[i].activeSprite : currentQuestion.answers[i].defaultSprite;
        }
    }

    // --- LÓGICA DE RESPUESTA Y REANUDACIÓN ---
    public void SelectAnswer(int index)
    {
        if (!awaitingInput) return;

        awaitingInput = false;
        questionPanel.SetActive(false); 

        bool isCorrect = (index == currentQuestion.correctAnswerIndex);
        ShowFeedback(isCorrect);
    }

    private void ShowFeedback(bool isCorrect)
    {
        feedbackPanel.SetActive(true);
        float delay = 3f; // Tiempo que se mostrará el feedback.

        if (isCorrect)
        {
            feedbackImageDisplay.sprite = currentQuestion.correctFeedbackImage;
            // REPRODUCIR SONIDO CORRECTO
            sfxSource.PlayOneShot(correctFX);
        }
        else
        {
            feedbackImageDisplay.sprite = currentQuestion.incorrectFeedbackImage;
            // REPRODUCIR SONIDO INCORRECTO
            sfxSource.PlayOneShot(incorrectFX);
        }

        // --- VERIFICACIÓN CLAVE: ¿ES LA ÚLTIMA PREGUNTA? ---
        // allQuestions.Length - 1 es el índice de la última pregunta (ej. 3 preguntas -> índice 2).
        if (collectibleID == allQuestions.Length - 1)
        {
            Debug.Log("¡Última pregunta respondida! Preparando cambio de nivel.");
            StartCoroutine(EndLevelAfterDelay(delay));
        }
        else
        {
            // Si NO es la última pregunta, solo reanuda el juego
            StartCoroutine(ResumeGameAfterDelay(delay)); 
        }
    }

    // --- COROUTINA PARA CAMBIO DE NIVEL (ÚLTIMA PREGUNTA) ---
    private IEnumerator EndLevelAfterDelay(float delay)
    {
        // Espera 'delay' segundos (en tiempo real) para ver el feedback.
        yield return new WaitForSecondsRealtime(delay);

        // Limpia la UI antes de cargar la siguiente escena
        feedbackPanel.SetActive(false);

        // Llama a la función de cambio de escena
        LoadNextLevel(); 
    }

    // 2. NUEVA FUNCIÓN (Coroutine)
    private IEnumerator ResumeGameAfterDelay(float delay)
    {
        // Espera 'delay' segundos, ignorando el Time.timeScale = 0f
        yield return new WaitForSecondsRealtime(delay);

        // Una vez que el tiempo ha pasado, reanuda el juego
        ResumeGame();
    }

    public void ResumeGame()
    {
        feedbackPanel.SetActive(false);
        Time.timeScale = 1f; // Vuelve a la velocidad normal (1.0)
    
        // 2. DESACTIVA EL ESTADO GLOBAL
        isSequenceActive = false;

        // El juego ahora se reanuda
        Debug.Log("Juego Reanudado."); 
    }

    // --- FUNCIÓN DE CAMBIO DE ESCENA ---
    public void LoadNextLevel()
    {
        Debug.Log("Cambiando a Nivel 2.");
        
        // Asegúrate de que la velocidad del juego esté a 1.0 antes de cambiar
        Time.timeScale = 1f; 

        // 4. Carga la escena (¡Asegúrate que el nombre "Nivel 2" sea exacto!)
        SceneManager.LoadScene("Nucleo_02"); 
    }
}