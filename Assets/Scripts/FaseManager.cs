using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FaseManager : MonoBehaviour
{
    [Header("🟢 Configuración General")]
    public PlayerMovement playerMovement;
    public Image introImage;

    [Header("🟣 Imágenes del Núcleo 3 (Fase 1)")]
    public Image fase1Cuidado;
    public Image fase1Error;
    public Image fase1Correcto;

    [Header("🔵 Fase 2")]
    public Image opcionIzquierda;   // 60 km/h
    public Image opcionDerecha;     // 130 km/h
    public Image barraCentral;
    public Image resultadoFase2Error;
    public Image resultadoFase2Correcto;

    [Header("🟡 Fase 3")]
    public Image opcion3Izquierda;  // MantenerVelocidad
    public Image opcion3Derecha;    // ReducirVelocidad
    public Image señalClimatica;
    public Image resultadoFase3Error;
    public Image resultadoFase3Correcto;

    [Header("🟠 Fase 4")]
    public Image cinturónDesabrochado;
    public Image cinturónCorrecto;

    [Header("🟣 Fase 5")]
    public Image imagenInicialF5;
    public Image señalF5;
    public Image resultadoFase5Error;
    public Image resultadoFase5Correcto;

    [HideInInspector]
    public bool fase1Activa = false;

    private bool errorPorProximidad = false;
    private bool fase1Finalizada = false;
    private bool fase2Activa = false;
    private bool fase3Activa = false;
    private bool fase4Activa = false;
    private bool fase5Activa = false;

    void Start()
    {
        OcultarTodas();
    }

    public void MostrarIntroDespuesDelTutorial(float delaySeconds, float displaySeconds)
    {
        StartCoroutine(FlujoIntro(delaySeconds, displaySeconds));
    }

    private IEnumerator FlujoIntro(float delaySeconds, float displaySeconds)
    {
        yield return new WaitForSeconds(delaySeconds);

        introImage.gameObject.SetActive(true);
        if (playerMovement != null) playerMovement.canMove = false;

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(displaySeconds);

        introImage.gameObject.SetActive(false);
        Time.timeScale = 1f;

        if (playerMovement != null) playerMovement.canMove = true;

        StartCoroutine(Fase1());
    }

    private IEnumerator Fase1()
    {
        Debug.Log("🟠 Fase 1 iniciada (distracción con celular)");
        fase1Activa = true;
        errorPorProximidad = false;
        fase1Finalizada = false;

        ProximidadAuto[] autos = FindObjectsOfType<ProximidadAuto>();
        foreach (var auto in autos) auto.yaNotificado = false;

        if (fase1Cuidado) fase1Cuidado.gameObject.SetActive(true);

        float duracionCuidado = 5f;
        float tiempoTranscurrido = 0f;
        while (tiempoTranscurrido < duracionCuidado)
        {
            tiempoTranscurrido += Time.deltaTime;
            yield return null;
        }

        if (fase1Cuidado) fase1Cuidado.gameObject.SetActive(false);

        if (errorPorProximidad)
            yield return MostrarErrorTemporal();
        else
            yield return MostrarFase1Correcto();

        fase1Activa = false;
        fase1Finalizada = true;
        Debug.Log("🟢 Fase 1 finalizada");

        yield return new WaitForSecondsRealtime(5f);
        StartCoroutine(Fase2());
    }

    private IEnumerator Fase2()
    {
        fase2Activa = true;
        if (playerMovement != null) playerMovement.canMove = false;
        Time.timeScale = 0f;

        if (opcionIzquierda) opcionIzquierda.gameObject.SetActive(true);
        if (opcionDerecha) opcionDerecha.gameObject.SetActive(true);
        if (barraCentral) barraCentral.gameObject.SetActive(true);

        bool opcionElegida = false;

        while (!opcionElegida)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                opcionElegida = true;
                OcultarOpcionesFase2();
                yield return MostrarResultadoFase2(true);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                opcionElegida = true;
                OcultarOpcionesFase2();
                yield return MostrarResultadoFase2(false);
            }
            yield return null;
        }

        if (playerMovement != null) playerMovement.canMove = true;
        Time.timeScale = 1f;
        fase2Activa = false;
        Debug.Log("🟢 Fase 2 finalizada");

        yield return new WaitForSecondsRealtime(5f);
        StartCoroutine(Fase3());
    }

    private IEnumerator Fase3()
    {
        fase3Activa = true;
        if (playerMovement != null) playerMovement.canMove = false;
        Time.timeScale = 0f;

        if (opcion3Izquierda) opcion3Izquierda.gameObject.SetActive(true);
        if (opcion3Derecha) opcion3Derecha.gameObject.SetActive(true);
        if (señalClimatica) señalClimatica.gameObject.SetActive(true);

        bool opcionElegida = false;

        while (!opcionElegida)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                opcionElegida = true;
                OcultarOpcionesFase3();
                yield return MostrarResultadoFase3(false);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                opcionElegida = true;
                OcultarOpcionesFase3();
                yield return MostrarResultadoFase3(true);
            }
            yield return null;
        }

        if (playerMovement != null) playerMovement.canMove = true;
        Time.timeScale = 1f;
        fase3Activa = false;
        Debug.Log("🟢 Fase 3 finalizada");

        yield return new WaitForSecondsRealtime(5f);
        StartCoroutine(Fase4());
    }

    private IEnumerator Fase4()
    {
        fase4Activa = true;
        if (playerMovement != null) playerMovement.canMove = false;
        Time.timeScale = 0f;

        if (cinturónDesabrochado) cinturónDesabrochado.gameObject.SetActive(true);

        bool opcionElegida = false;

        while (!opcionElegida)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                opcionElegida = true;
                if (cinturónDesabrochado) cinturónDesabrochado.gameObject.SetActive(false);
                if (cinturónCorrecto) cinturónCorrecto.gameObject.SetActive(true);
                Debug.Log("✅ Cinturón abrochado correctamente");

                yield return new WaitForSecondsRealtime(3f);

                if (cinturónCorrecto) cinturónCorrecto.gameObject.SetActive(false);
            }
            yield return null;
        }

        if (playerMovement != null) playerMovement.canMove = true;
        Time.timeScale = 1f;
        fase4Activa = false;
        Debug.Log("🟢 Fase 4 finalizada");

        yield return new WaitForSecondsRealtime(5f);
        StartCoroutine(Fase5());
    }

    private IEnumerator Fase5()
    {
        fase5Activa = true;
        if (playerMovement != null) playerMovement.canMove = false;
        Time.timeScale = 0f;

        if (imagenInicialF5) imagenInicialF5.gameObject.SetActive(true);

        bool opcionElegida = false;

        while (!opcionElegida)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                opcionElegida = true;
                if (imagenInicialF5) imagenInicialF5.gameObject.SetActive(false);
                if (señalF5) señalF5.gameObject.SetActive(true);

                yield return new WaitForSecondsRealtime(2f);

                if (señalF5) señalF5.gameObject.SetActive(false);
                if (resultadoFase5Error) resultadoFase5Error.gameObject.SetActive(true);
                Debug.Log("❌ Opción izquierda: error");

                yield return new WaitForSecondsRealtime(3f);
                if (resultadoFase5Error) resultadoFase5Error.gameObject.SetActive(false);
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                opcionElegida = true;
                if (imagenInicialF5) imagenInicialF5.gameObject.SetActive(false);
                if (resultadoFase5Correcto) resultadoFase5Correcto.gameObject.SetActive(true);
                Debug.Log("✅ Opción derecha: correcto");

                yield return new WaitForSecondsRealtime(3f);
                if (resultadoFase5Correcto) resultadoFase5Correcto.gameObject.SetActive(false);
            }
            yield return null;
        }

        if (playerMovement != null) playerMovement.canMove = true;
        Time.timeScale = 1f;
        fase5Activa = false;
        Debug.Log("🟢 Fase 5 finalizada");
    }

    private void OcultarOpcionesFase2()
    {
        if (opcionIzquierda) opcionIzquierda.gameObject.SetActive(false);
        if (opcionDerecha) opcionDerecha.gameObject.SetActive(false);
        if (barraCentral) barraCentral.gameObject.SetActive(false);
    }

    private void OcultarOpcionesFase3()
    {
        if (opcion3Izquierda) opcion3Izquierda.gameObject.SetActive(false);
        if (opcion3Derecha) opcion3Derecha.gameObject.SetActive(false);
        if (señalClimatica) señalClimatica.gameObject.SetActive(false);
    }

    private IEnumerator MostrarResultadoFase2(bool correcto)
    {
        if (correcto)
        {
            if (resultadoFase2Correcto) resultadoFase2Correcto.gameObject.SetActive(true);
            Debug.Log("✅ Elegiste 60 km/h, correcto");
        }
        else
        {
            if (resultadoFase2Error) resultadoFase2Error.gameObject.SetActive(true);
            Debug.Log("❌ Elegiste 130 km/h, límite excedido");
        }

        yield return new WaitForSecondsRealtime(3f);

        if (resultadoFase2Correcto) resultadoFase2Correcto.gameObject.SetActive(false);
        if (resultadoFase2Error) resultadoFase2Error.gameObject.SetActive(false);
    }

    private IEnumerator MostrarResultadoFase3(bool correcto)
    {
        if (correcto)
        {
            if (resultadoFase3Correcto) resultadoFase3Correcto.gameObject.SetActive(true);
            Debug.Log("✅ Reducción de velocidad correcta");
        }
        else
        {
            if (resultadoFase3Error) resultadoFase3Error.gameObject.SetActive(true);
            Debug.Log("❌ Mantener velocidad: error");
        }

        yield return new WaitForSecondsRealtime(3f);

        if (resultadoFase3Correcto) resultadoFase3Correcto.gameObject.SetActive(false);
        if (resultadoFase3Error) resultadoFase3Error.gameObject.SetActive(false);
    }

    private IEnumerator MostrarFase1Correcto()
    {
        // Freeze juego
        if (playerMovement != null) playerMovement.canMove = false;
        Time.timeScale = 0f;

        if (fase1Correcto) fase1Correcto.gameObject.SetActive(true);
        Debug.Log("✅ No hubo peligro de choque");

        yield return new WaitForSecondsRealtime(3f);

        if (fase1Correcto) fase1Correcto.gameObject.SetActive(false);

        // Reanudar juego
        if (playerMovement != null) playerMovement.canMove = true;
        Time.timeScale = 1f;
    }

    void OcultarTodas()
    {
        // Fase 1
        if (introImage) introImage.gameObject.SetActive(false);
        if (fase1Cuidado) fase1Cuidado.gameObject.SetActive(false);
        if (fase1Error) fase1Error.gameObject.SetActive(false);
        if (fase1Correcto) fase1Correcto.gameObject.SetActive(false);

        // Fase 2
        OcultarOpcionesFase2();
        if (resultadoFase2Correcto) resultadoFase2Correcto.gameObject.SetActive(false);
        if (resultadoFase2Error) resultadoFase2Error.gameObject.SetActive(false);

        // Fase 3
        OcultarOpcionesFase3();
        if (resultadoFase3Correcto) resultadoFase3Correcto.gameObject.SetActive(false);
        if (resultadoFase3Error) resultadoFase3Error.gameObject.SetActive(false);

        // Fase 4
        if (cinturónDesabrochado) cinturónDesabrochado.gameObject.SetActive(false);
        if (cinturónCorrecto) cinturónCorrecto.gameObject.SetActive(false);

        // Fase 5
        if (imagenInicialF5) imagenInicialF5.gameObject.SetActive(false);
        if (señalF5) señalF5.gameObject.SetActive(false);
        if (resultadoFase5Error) resultadoFase5Error.gameObject.SetActive(false);
        if (resultadoFase5Correcto) resultadoFase5Correcto.gameObject.SetActive(false);
    }

    public void RegistrarProximidadPeligrosa()
    {
        if (fase1Activa && !errorPorProximidad)
        {
            errorPorProximidad = true;
            Debug.Log("🚨 Proximidad peligrosa registrada durante la Fase 1");
            StartCoroutine(MostrarErrorTemporal());
        }
    }

    private IEnumerator MostrarErrorTemporal()
    {
        // Freeze juego
        if (playerMovement != null) playerMovement.canMove = false;
        Time.timeScale = 0f;

        if (fase1Cuidado) fase1Cuidado.gameObject.SetActive(false);
        if (fase1Error) fase1Error.gameObject.SetActive(true);
        Debug.Log("❌ Estuviste demasiado cerca de un auto");

        yield return new WaitForSecondsRealtime(3f);

        if (fase1Error) fase1Error.gameObject.SetActive(false);

        // Reanudar juego
        if (playerMovement != null) playerMovement.canMove = true;
        Time.timeScale = 1f;
    }
}
