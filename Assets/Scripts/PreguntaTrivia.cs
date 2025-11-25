using System.Collections.Generic;
using UnityEngine;

// [System.Serializable] permite que esta clase aparezca en el Inspector
[System.Serializable] 
public class PreguntaTrivia
{
    // ¡NUEVA VARIABLE! El Sprite/PNG del cartel de la pregunta
    public Sprite imagenCartelPregunta;
    
    // Lista de respuestas, donde la primera (índice 0) siempre será la correcta.
    public List<OpcionRespuesta> opciones;

    // La lista de Sprites para la secuencia post-pregunta.
    [Header("Secuencia Post-Pregunta")]
    public List<Sprite> secuenciaInformativa;
}

[System.Serializable]
public class OpcionRespuesta
{
    public Sprite imagenRespuestaNormal; 
    public Sprite imagenRespuestaSeleccionada;     
    public Sprite imagenResultadoFinal; 

    // Necesitamos esta variable para que la primera opción sea la correcta.
    public bool esCorrecta; 
}