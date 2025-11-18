using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Playables; // Necesario para Signals

public class GameTimeManager : MonoBehaviour
{
    // Función para pausar el juego
    public void PauseGame()
    {
        // Establece la escala de tiempo a 0, deteniendo efectivamente todo el juego.
        Time.timeScale = 0f;
        Debug.Log("Juego Pausado por Timeline.");
    }

    // Función para reanudar el juego (se llamará al final de la secuencia/después de la pregunta)
    public void ResumeGame()
    {
        // Establece la escala de tiempo a 1, reanudando la velocidad normal.
        Time.timeScale = 1f;
        Debug.Log("Juego Reanudado.");
    }

    // Opcional: Para usar con PlayableDirector si quieres asegurarte que no se reinicie
    public void SetPlayableDirectorAsTimeSource(PlayableDirector director)
    {
        // En este caso, el director ya tiene su propio control de tiempo.
        // Pero es útil tener estas funciones de control de tiempo del juego globales.
    }
}
