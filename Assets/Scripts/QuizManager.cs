using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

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
    
    // --- MÉTODOS DE INICIO DE QUIZ ---

    public void ShowQuestion(int id)
    {
        // Si el ID es válido, carga la pregunta correspondiente
        if (id >= 0 && id < allQuestions.Length)
        {
            currentQuestion = allQuestions[id];
            collectibleID = id; // Guarda el ID para futuras referencias

            Time.timeScale = 0f;
            questionPanel.SetActive(true);
            awaitingInput = true;

            // Cargar la pregunta
            questionDisplayImage.sprite = currentQuestion.questionImage;

            // Cargar las opciones y configurar listeners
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
            Debug.LogError("ID de coleccionable no válido: " + id);
            // Si el ID no es válido, reanuda el juego
            Time.timeScale = 1f; 
        }
    }

    // --- NAVEGACIÓN Y SELECCIÓN (el código Update() sigue igual) ---

    void Update()
    {
        if (awaitingInput)
        {
            // Lógica de navegación con flechas/WASD para seleccionar
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                selectedAnswerIndex = (selectedAnswerIndex - 1 + answerButtons.Length) % answerButtons.Length;
                UpdateAnswerSelection(selectedAnswerIndex);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                selectedAnswerIndex = (selectedAnswerIndex + 1) % answerButtons.Length;
                UpdateAnswerSelection(selectedAnswerIndex);
            }
            // Botón de selección/confirmación
            else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                SelectAnswer(selectedAnswerIndex);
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

        if (isCorrect)
        {
            feedbackImageDisplay.sprite = currentQuestion.correctFeedbackImage;
        }
        else
        {
            feedbackImageDisplay.sprite = currentQuestion.incorrectFeedbackImage;
        }

        // 1. INICIAR LA COROUTINE AQUÍ
        StartCoroutine(ResumeGameAfterDelay(3f)); 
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
        
        // El juego ahora se reanuda
        Debug.Log("Juego Reanudado."); 
    }
}