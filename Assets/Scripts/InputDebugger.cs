using UnityEngine;



public class InputDebugger : MonoBehaviour
{
    void Update()
    {
        // Detectar botones 0–19 del joystick 1
        for (int i = 0; i < 20; i++)
        {
            KeyCode code = (KeyCode)((int)KeyCode.Joystick1Button0 + i);

            if (Input.GetKeyDown(code))
            {
                Debug.Log("BOTÓN DETECTADO: " + code);
            }
        }

        // Detectar ejes AXIS1..AXIS10
        for (int a = 1; a <= 10; a++)
        {
            float v = Input.GetAxis("Axis" + a);
            if (Mathf.Abs(v) > 0.2f)
            {
                Debug.Log("EJE DETECTADO: Axis" + a + " = " + v);
            }
        }

        float povX = Input.GetAxis("POV_H");
        float povY = Input.GetAxis("POV_V");


        if (povX > 0.5f)
            Debug.Log("POV → Derecha");

        if (povX < -0.5f)
            Debug.Log("POV ← Izquierda");

        if (povY > 0.5f)
            Debug.Log("POV ↑ Arriba");

        if (povY < -0.5f)
            Debug.Log("POV ↓ Abajo");
    }
}
