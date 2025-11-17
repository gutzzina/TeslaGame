using UnityEngine;

[ExecuteInEditMode]
public class FondoConImagen : MonoBehaviour
{
    public Texture2D imagenFondo;

    void OnGUI()
    {
        if (imagenFondo != null)
        {
            // Dibuja la imagen ocupando toda la pantalla
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), imagenFondo, ScaleMode.StretchToFill);
        }
    }
}