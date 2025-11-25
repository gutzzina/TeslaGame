using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Imágenes del Tutorial (GameObjects en Canvas)")]
    public GameObject pasoUno;
    public GameObject pasoDos; // Ahora contendrá la imagen que antes era pasoTres

    [Header("Jugador")]
    public PlayerMovement playerMovement;

    private int pasoActual = 1;

    [Header("Audio")]
    public AudioSource sfxSource;

    public AudioClip audioInicio;

    void Start()
    {
        if (playerMovement != null)
            playerMovement.canMove = false;

        pasoUno?.SetActive(true);
        pasoDos?.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && pasoActual == 1)
        {
            pasoUno?.SetActive(false);
            pasoDos?.SetActive(true);
            pasoActual = 2;
        }
        else if (Input.GetKeyDown(KeyCode.P) && pasoActual == 2)
        {
            pasoDos?.SetActive(false);
            pasoActual = 3;
            Debug.Log("✅ Tutorial completado");

            if (playerMovement != null)
                playerMovement.canMove = true;
            // Reproducir sonido de inicio
            sfxSource.PlayOneShot(audioInicio);

            // ❌ Se elimina la llamada al FaseManager porque no existe en esta escena
            // FaseManager faseManager = FindObjectOfType<FaseManager>();
            // if (faseManager != null)
            //     faseManager.MostrarIntroDespuesDelTutorial(2f, 4f);
        }
    }
}
