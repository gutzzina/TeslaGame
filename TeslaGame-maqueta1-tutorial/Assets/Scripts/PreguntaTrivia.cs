using System.Collections.Generic;
using UnityEngine;

// [System.Serializable] permite que esta clase aparezca en el Inspector
[System.Serializable] 
public class PreguntaTrivia
{
    public string textoPregunta;
    
    // Lista de respuestas, donde la primera (índice 0) siempre será la correcta.
    public List<string> respuestas; 
}
