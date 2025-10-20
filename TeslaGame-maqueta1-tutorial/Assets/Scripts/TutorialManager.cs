using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Imágenes del Tutorial")]
    public GameObject pasoUno;
    public GameObject pasoDos;
    public GameObject pasoTres;

    [Header("Jugador")]
    public PlayerMovement playerMovement; // Arrastrar aquí tu cápsula

    private int pasoActual = 1;

    void Start()
    {
        // Bloquear movimiento al inicio
        if (playerMovement != null)
            playerMovement.canMove = false;

        // Mostrar solo el primer paso
        if (pasoUno != null) pasoUno.SetActive(true);
        if (pasoDos != null) pasoDos.SetActive(false);
        if (pasoTres != null) pasoTres.SetActive(false);
    }

    void Update()
    {
        // Paso 1: Volante -> tecla M
        if (Input.GetKeyDown(KeyCode.M) && pasoActual == 1)
        {
            if (pasoUno != null) pasoUno.SetActive(false);
            if (pasoDos != null) pasoDos.SetActive(true);
            pasoActual = 2;
        }
        // Paso 2: Frenos -> tecla F
        else if (Input.GetKeyDown(KeyCode.F) && pasoActual == 2)
        {
            if (pasoDos != null) pasoDos.SetActive(false);
            if (pasoTres != null) pasoTres.SetActive(true);
            pasoActual = 3;
        }
        // Paso 3: Panel -> tecla P
        else if (Input.GetKeyDown(KeyCode.P) && pasoActual == 3)
        {
            if (pasoTres != null) pasoTres.SetActive(false);
            pasoActual = 4; // Fin del tutorial
            Debug.Log("Tutorial completado 🎉");

            // Activar movimiento del jugador
            if (playerMovement != null)
            {
                playerMovement.canMove = true;
                Debug.Log("Movimiento activado");
            }
            else
            {
                Debug.LogWarning("playerMovement NO asignado en Inspector");
            }
        }
    }
}
