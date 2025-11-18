using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Imágenes del Tutorial (GameObjects en Canvas)")]
    public GameObject pasoUno;
    public GameObject pasoDos; // Ahora contendrá la imagen que antes era pasoTres

    [Header("Jugador")]
    public PlayerMovement playerMovement;

    private int pasoActual = 1;

    void Start()
    {
        if (playerMovement != null)
            playerMovement.canMove = false;

        pasoUno?.SetActive(true);
        pasoDos?.SetActive(false); // Paso 2 oculto al inicio
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && pasoActual == 1)
        {
            pasoUno?.SetActive(false);
            pasoDos?.SetActive(true); // Mostramos la imagen del antiguo paso 3
            pasoActual = 2;
        }
        else if (Input.GetKeyDown(KeyCode.P) && pasoActual == 2)
        {
            pasoDos?.SetActive(false);
            pasoActual = 3;
            Debug.Log("✅ Tutorial completado");

            if (playerMovement != null)
                playerMovement.canMove = true;

            FaseManager faseManager = FindObjectOfType<FaseManager>();
            if (faseManager != null)
                faseManager.MostrarIntroDespuesDelTutorial(2f, 4f);
        }
    }
}
