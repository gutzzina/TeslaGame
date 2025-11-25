using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables; // Necesario para usar PlayableDirector

public class TimelineKeyActivator : MonoBehaviour
{
    // Asigna el componente PlayableDirector en el Inspector
    public PlayableDirector myTimeline; 

    // Elige la tecla que deseas usar (ej: KeyCode.Space, KeyCode.Return, KeyCode.T)
    public KeyCode activationKey = KeyCode.T; 

    void Update()
    {
        // La función Update() se ejecuta una vez por frame.
        
        // Verifica si la tecla ha sido presionada EN ESTE FRAME
        if (Input.GetKeyDown(KeyCode.T))
        {
            // 1. Verifica que el director exista y no esté ya reproduciéndose
            if (myTimeline != null)
            {
                // 2. Ejecuta la Timeline
                myTimeline.Play();
            }
        }
    }
}
