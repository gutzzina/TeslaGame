using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement; 

public class PhaseSequence : MonoBehaviour
{
    // ---------------------------------------------------
    // *************** FASE 1 *****************************
    // ---------------------------------------------------
    [Header("Fase 1 - Elementos")]
    public GameObject imagenIntro;
    public GameObject iconoMensaje;
    public GameObject preguntaMensaje;
    public GameObject imagenCorrecto;
    public GameObject imagenIncorrecto;

    private bool puedeElegir = false;

    // ---------------------------------------------------
    // *************** FASE 2 *****************************
    // ---------------------------------------------------
    [Header("Fase 2 - Iconos Velocidad")]
    public GameObject iconoVelocidadNormal;
    public GameObject iconoVelocidadRojo;
    [Header("Fase 2 - Retraso")]
    public GameObject retrasoGrande;
    public GameObject retrasoPequeno;
    [Header("Fase 2 - Temporizador")]
    public GameObject[] temporizadorNumeros;
    [Header("Fase 2 - Resultados")]
    public GameObject fase2Correcto;
    public GameObject fase2Incorrecto;
    private bool fase2PuedeFallar = false;
    private bool fase2YaFallado = false;

    // ---------------------------------------------------
    // ******************** FASE 3 *************************
    // ---------------------------------------------------
    [Header("Fase 3 - Resultados")]
    public GameObject correctoF3;
    public GameObject incorrectoF3;
    [Header("Fase 3 - Lluvia")]
    public GameObject gifLluvia;
    public GameObject mascaraBlanca;
    [Header("Fase 3 - Modo lluvia activado")]
    public GameObject modoLluviaActivado;
    [Header("Parabrisas GIF")]
    public GameObject[] parabrisasFrames;
    public float velocidadParabrisas = 0.08f;
    [Header("Timer F3")]
    public GameObject[] timerNumerosF3;
    private float timerF3 = 5f;
    private bool timerActivoF3 = false;
    private bool parabrisasActivado = false;

    // ---------------------------------------------------
    // ******************** FASE 4 *************************
    // ---------------------------------------------------
    [Header("Fase 4")]
    public GameObject imgBarIcon;
    public GameObject imgPreguntaBar;
    public GameObject imgMascaraNegra;
    public GameObject imgPantallaNegra;
    public GameObject imgEfectoBorracho;
    public GameObject imgEscaner;
    public GameObject imgCorrectoF4;
    public GameObject imgIncorrectoF4;

    private bool fase4Activa = false;
    private bool fase4Respondio = false;
    private int respuestaF4 = 0; // 1 = A, 2 = D

    // ---------------------------------------------------
    // ******************** AUDIOS *************************
    // ---------------------------------------------------
    [Header("Audios Fase 1")]
    public AudioClip introAudio;
    public AudioClip preguntaAudio;
    public AudioClip correctoF1Audio;
    public AudioClip incorrectoF1Audio;
    public AudioClip incorrectoF1Audio2;
    public AudioClip incorrectoF1Audio3;

    [Header("Audios Fase 2")]
    public AudioClip fase2CronometroAudio;
    public AudioClip fase2CorrectoAudio;
    public AudioClip fase2IncorrectoAudio;
    public AudioClip fase2IncorrectoAudio2;
    public AudioClip fase2IncorrectoAudio3;
    public AudioClip sirenaPoliciaAudio;
    public AudioClip audioRevisaTablet; // cuando aparece el temporizador de 5s

    [Header("Audios Fase 3")]
    public AudioClip lluviaAudio;
    public AudioClip lluviaFuerteAudio;
    public AudioClip linkLluviaAudio;
    public AudioClip correctoF3Audio;
    public AudioClip incorrectoF3Audio;
    public AudioClip activacionModoLluviaAudio;
    public AudioClip activacionModoLluvia2; // protocolo activado

    [Header("Audios Fase 4")]
    public AudioClip genteAudio;
    public AudioClip linkChequeoAudio;
    public AudioClip correctoF4Audio;
    public AudioClip incorrectoF4Audio;

    private AudioSource audioSource;

    // ---------------------------------------------------
    // ******************** START *************************
    // ---------------------------------------------------
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        // ------------------- Fase 1 OFF -------------------
        SetActiveImmediate(iconoMensaje, false);
        SetActiveImmediate(preguntaMensaje, false);
        SetActiveImmediate(imagenCorrecto, false);
        SetActiveImmediate(imagenIncorrecto, false);
        SetActiveImmediate(imagenIntro, true);

        // ------------------- Fase 2 OFF -------------------
        SetActiveImmediate(iconoVelocidadNormal, false);
        SetActiveImmediate(iconoVelocidadRojo, false);
        SetActiveImmediate(retrasoGrande, false);
        SetActiveImmediate(retrasoPequeno, false);
        SetActiveImmediate(fase2Correcto, false);
        SetActiveImmediate(fase2Incorrecto, false);
        if (temporizadorNumeros != null)
            foreach (var t in temporizadorNumeros) SetActiveImmediate(t, false);

        // ------------------- Fase 3 OFF -------------------
        SetActiveImmediate(correctoF3, false);
        SetActiveImmediate(incorrectoF3, false);
        SetActiveImmediate(gifLluvia, false);
        SetActiveImmediate(mascaraBlanca, false);
        SetActiveImmediate(modoLluviaActivado, false);
        if (parabrisasFrames != null)
            foreach (var p in parabrisasFrames) SetActiveImmediate(p, false);
        if (timerNumerosF3 != null)
            foreach (var t in timerNumerosF3) SetActiveImmediate(t, false);

        // ------------------- Fase 4 OFF -------------------
        SetActiveImmediate(imgBarIcon, false);
        SetActiveImmediate(imgPreguntaBar, false);
        SetActiveImmediate(imgMascaraNegra, false);
        SetActiveImmediate(imgPantallaNegra, false);
        SetActiveImmediate(imgEfectoBorracho, false);
        SetActiveImmediate(imgEscaner, false);
        SetActiveImmediate(imgCorrectoF4, false);
        SetActiveImmediate(imgIncorrectoF4, false);

        StartCoroutine(IniciarConIntro());
    }

    // ------------------------------- FADE METHODS -------------------------------
    IEnumerator FadeIn(GameObject obj, float duration = 0.5f)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (!cg) cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = 0;
        obj.SetActive(true);
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }
        cg.alpha = 1;
    }

    IEnumerator FadeOut(GameObject obj, float duration = 0.5f)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (!cg) cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = 1;
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            cg.alpha = 1 - Mathf.Clamp01(t / duration);
            yield return null;
        }
        cg.alpha = 0;
        obj.SetActive(false);
    }

    void SetActiveImmediate(GameObject obj, bool active)
    {
        obj.SetActive(active);
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg != null)
            cg.alpha = active ? 1 : 0;
    }

    // ==================== FASE 1 ====================
    IEnumerator IniciarConIntro()
    {
        audioSource.clip = introAudio;
        audioSource.Play();
        yield return new WaitForSeconds(10f);
        yield return FadeOut(imagenIntro, 0.5f);
        IniciarSecuencia();
    }

    public void IniciarSecuencia()
    {
        StartCoroutine(SecuenciaMensaje());
    }

    IEnumerator SecuenciaMensaje()
    {
        yield return FadeIn(iconoMensaje, 0.5f);
        yield return new WaitForSeconds(4f);
        yield return FadeOut(iconoMensaje, 0.5f);

        preguntaMensaje.SetActive(true);
        audioSource.clip = preguntaAudio;
        audioSource.Play();
        puedeElegir = true;
    }

    void Update()
    {
        // FASE 1 INPUT
        if (puedeElegir)
        {
            if (Input.GetKeyDown(KeyCode.A))
                ElegirIncorrecto();
            else if (Input.GetKeyDown(KeyCode.D))
                ElegirCorrecto();
        }

        // FASE 2 INPUT
        if (fase2PuedeFallar && Input.GetKeyDown(KeyCode.W))
        {
            fase2YaFallado = true;
            MostrarFase2Incorrecto();
        }

        // FASE 3 INPUT
        if (timerActivoF3 && !parabrisasActivado && Input.GetKeyDown(KeyCode.C))
        {
            StartCoroutine(ActivarParabrisasConModo());
        }

        // FASE 4 INPUT
        if (fase4Activa && !fase4Respondio)
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                respuestaF4 = 1;
                fase4Respondio = true;
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                respuestaF4 = 2;
                fase4Respondio = true;
            }
        }

        // TIMER F3
        if (timerActivoF3)
        {
            timerF3 -= Time.deltaTime;
            UpdateTimerF3();
            // 
            if (timerF3 <= 0f && !parabrisasActivado)
            {
                timerActivoF3 = false;
                StartCoroutine(F3_Incorrecto());
            }
        }
    }

    // -------------------- Elegir respuestas FASE 1 --------------------
    void ElegirCorrecto()
    {
        puedeElegir = false;
        preguntaMensaje.SetActive(false);
        StartCoroutine(MostrarCorrectoF1());
    }

    IEnumerator MostrarCorrectoF1()
    {
        imagenCorrecto.SetActive(true);
        audioSource.PlayOneShot(correctoF1Audio);
        yield return new WaitForSeconds(3f);
        imagenCorrecto.SetActive(false);

        StartCoroutine(IniciarFase2DespuesDeCorrecto());
    }

    void ElegirIncorrecto()
    {
        puedeElegir = false;
        preguntaMensaje.SetActive(false);
        imagenIncorrecto.SetActive(true);
        audioSource.PlayOneShot(incorrectoF1Audio);
        audioSource.PlayOneShot(incorrectoF1Audio2);
        audioSource.PlayOneShot(incorrectoF1Audio3);
        
        // Carga la cinemática al fallar
        StartCoroutine(CargarCinematicaEnFallo(imagenIncorrecto, 2f));
    }

    // Eliminado ReiniciarEn2Segundos() que ya no se usa

    // ==================== FASE 2 ====================
    IEnumerator IniciarFase2DespuesDeCorrecto()
    {
        yield return new WaitForSeconds(10f);
        yield return FadeOut(imagenCorrecto, 0.5f);
        StartCoroutine(Fase2Secuencia());
    }

    IEnumerator Fase2Secuencia()
    {
        yield return FadeIn(iconoVelocidadNormal, 0.5f);
        yield return FadeIn(retrasoGrande, 0.5f);
        audioSource.PlayOneShot(fase2CronometroAudio);
        yield return new WaitForSeconds(10f);
        yield return FadeOut(retrasoGrande, 0.5f);
        yield return FadeIn(retrasoPequeno, 0.5f);

        StartCoroutine(Fase2Temporizador());
    }

    IEnumerator Fase2Temporizador()
    {
        SetActiveImmediate(iconoVelocidadNormal, false);
        yield return FadeIn(iconoVelocidadRojo, 0.5f);
        fase2PuedeFallar = true;
        fase2YaFallado = false;

        audioSource.PlayOneShot(audioRevisaTablet);

        for (int i = 0; i <= 10; i++)
        {
            ActivarNumero(i);

            if (i == 5 && !fase2YaFallado)
            {
                StartCoroutine(MostrarCorrectoF2());
                yield break;
            }

            yield return new WaitForSeconds(1f);
        }
    }

    void ActivarNumero(int n)
    {
        foreach (var img in temporizadorNumeros)
            SetActiveImmediate(img, false);
        SetActiveImmediate(temporizadorNumeros[n], true);
    }

    IEnumerator MostrarCorrectoF2()
    {
        StartCoroutine(FadeOut(iconoVelocidadRojo, 0.5f));
        StartCoroutine(FadeOut(retrasoPequeno, 0.5f));
        foreach (var t in temporizadorNumeros) SetActiveImmediate(t, false);

        fase2Correcto.SetActive(true);
        audioSource.PlayOneShot(fase2CorrectoAudio);
        yield return new WaitForSeconds(7f);
        fase2Correcto.SetActive(false);

        StartCoroutine(IniciarFase3DespuesDe2());
    }

    void MostrarFase2Incorrecto()
    {
        StartCoroutine(FadeOut(iconoVelocidadRojo, 0.5f));
        StartCoroutine(FadeOut(retrasoPequeno, 0.5f));
        foreach (var t in temporizadorNumeros) SetActiveImmediate(t, false);

        fase2Incorrecto.SetActive(true);
        audioSource.PlayOneShot(fase2IncorrectoAudio);
        audioSource.PlayOneShot(fase2IncorrectoAudio2);
        audioSource.PlayOneShot(fase2IncorrectoAudio3);
        audioSource.PlayOneShot(sirenaPoliciaAudio);
        
        // Carga la cinemática al fallar
        StartCoroutine(CargarCinematicaEnFallo(fase2Incorrecto, 2f));
    }

    // Eliminado ReiniciarFase2En2Segundos() que ya no se usa

    // ===================== FASE 3 ==========================
    IEnumerator IniciarFase3DespuesDe2()
    {
        yield return new WaitForSeconds(10f);
        fase2Correcto.SetActive(false);
        StartCoroutine(Fase3SecuenciaCompleta());
    }

    IEnumerator Fase3SecuenciaCompleta()
    {
        foreach (var p in parabrisasFrames) SetActiveImmediate(p, false);
        foreach (var t in timerNumerosF3) SetActiveImmediate(t, false);

        // Lluvia con voz de guiador
        yield return FadeIn(gifLluvia, 0.5f);
        audioSource.PlayOneShot(lluviaAudio);
        yield return new WaitForSeconds(5f);

        yield return FadeIn(mascaraBlanca, 0.5f);
        audioSource.PlayOneShot(lluviaFuerteAudio);
        audioSource.PlayOneShot(linkLluviaAudio);
        yield return new WaitForSeconds(4f);
        audioSource.PlayOneShot(activacionModoLluviaAudio);
        yield return new WaitForSeconds(4f);

        timerF3 = 5;
        timerActivoF3 = true;
        parabrisasActivado = false;
        UpdateTimerF3();
    }

    void UpdateTimerF3()
    {
        int valor = Mathf.Clamp(Mathf.CeilToInt(timerF3), 0, 5);
        int index = 5 - valor;

        for (int i = 0; i < timerNumerosF3.Length; i++)
            SetActiveImmediate(timerNumerosF3[i], i == index);
    }

    IEnumerator ActivarParabrisasConModo()
    {
        if (parabrisasActivado) yield break;

        parabrisasActivado = true;
        timerActivoF3 = false;
        foreach (var t in timerNumerosF3) SetActiveImmediate(t, false);

        // Activacion modo lluvia 1
        audioSource.PlayOneShot(activacionModoLluvia2);
        yield return FadeIn(modoLluviaActivado, 0.5f);
        yield return new WaitForSeconds(3f);
        yield return FadeOut(modoLluviaActivado, 0.5f);

        // Activacion modo lluvia 2 (protocolo activado)
       // audioSource.PlayOneShot(activacionModoLluvia2);
        

        foreach (var p in parabrisasFrames)
        {
            SetActiveImmediate(p, true);
            yield return new WaitForSeconds(velocidadParabrisas);
            SetActiveImmediate(p, false);
        }

        correctoF3.SetActive(true);
        audioSource.PlayOneShot(correctoF3Audio);
        gifLluvia.SetActive(false);
        mascaraBlanca.SetActive(false);
        yield return new WaitForSeconds(1.2f);
        correctoF3.SetActive(false);

        IniciarFase4();
    }

    IEnumerator F3_Incorrecto()
    {
        // Desactivar las imágenes de lluvia para que solo se vea el mensaje de error
        gifLluvia.SetActive(false);
        mascaraBlanca.SetActive(false);

        timerActivoF3 = false;
        foreach (var t in timerNumerosF3) SetActiveImmediate(t, false);

        incorrectoF3.SetActive(true);
        audioSource.PlayOneShot(incorrectoF3Audio);
        yield return new WaitForSeconds(1.2f);
        
        // Carga la cinemática al fallar
        incorrectoF3.SetActive(false);
        SceneManager.LoadScene("CinematicaPrueba");
    }

    // ===================== FASE 4 ==========================
    void IniciarFase4()
    {
        fase4Activa = true;
        fase4Respondio = false;
        respuestaF4 = 0;

        SetActiveImmediate(imgBarIcon, false);
        SetActiveImmediate(imgPreguntaBar, false);
        SetActiveImmediate(imgMascaraNegra, false);
        SetActiveImmediate(imgPantallaNegra, false);
        SetActiveImmediate(imgEfectoBorracho, false);
        SetActiveImmediate(imgEscaner, false);
        SetActiveImmediate(imgCorrectoF4, false);
        SetActiveImmediate(imgIncorrectoF4, false);

        StartCoroutine(Fase4Secuencia());
    }

    IEnumerator Fase4Secuencia()
    {
        yield return new WaitForSeconds(10f);

        yield return FadeIn(imgBarIcon, 0.5f);
        yield return new WaitForSeconds(3f);
        yield return FadeOut(imgBarIcon, 0.5f);

        imgPreguntaBar.SetActive(true);
        fase4Respondio = false;
        respuestaF4 = 0;
        while (!fase4Respondio)
            yield return null;

        imgPreguntaBar.SetActive(false);

        if (respuestaF4 == 1)
            yield return StartCoroutine(Fase4_SecuenciaIncorrecto());
        else
            yield return StartCoroutine(Fase4_SecuenciaCorrecto());
    }

    IEnumerator Fase4_SecuenciaIncorrecto()
    {
        yield return FadeIn(imgMascaraNegra, 2f);
        audioSource.PlayOneShot(genteAudio);
        yield return FadeIn(imgPantallaNegra, 5f);

        yield return FadeOut(imgPantallaNegra, 7f);
        yield return FadeIn(imgEscaner, 1f);
        audioSource.PlayOneShot(linkChequeoAudio);
        yield return new WaitForSeconds(2f);

        imgEscaner.SetActive(false);
        imgIncorrectoF4.SetActive(true);
        audioSource.PlayOneShot(incorrectoF4Audio);
        yield return new WaitForSeconds(4f);
        
        // Carga la cinemática al fallar
        imgIncorrectoF4.SetActive(false);
        SceneManager.LoadScene("CinematicaPrueba");
    }

    IEnumerator Fase4_SecuenciaCorrecto()
    {
        yield return FadeIn(imgEscaner, 4f);
        audioSource.PlayOneShot(linkChequeoAudio);
        yield return new WaitForSeconds(2f);

        imgEscaner.SetActive(false);
        imgCorrectoF4.SetActive(true);
        audioSource.PlayOneShot(correctoF4Audio);
    }
    
    // ==================== METODO DE FALLO GENERAL (Auxiliar) ====================
    IEnumerator CargarCinematicaEnFallo(GameObject imagenFallo, float duracion)
    {
        // Espera el tiempo especificado para que el usuario vea la imagen de fallo
        yield return new WaitForSeconds(duracion);
        
        // Desactiva la imagen y carga la escena
        imagenFallo.SetActive(false);
        SceneManager.LoadScene("CinematicaPrueba");
    }
}