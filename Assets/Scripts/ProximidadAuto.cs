using UnityEngine;

public class ProximidadAuto : MonoBehaviour
{
    public float distanciaFrontal = 10f;  // distancia mínima para activar proximidad
    public float margenLateral = 2f;     // margen X para estar “en el mismo carril”
    private Transform player;
    [HideInInspector] public bool yaNotificado = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null || yaNotificado) return;

        // Diferencias de posición
        float deltaX = Mathf.Abs(player.position.x - transform.position.x);
        float deltaZ = transform.position.z - player.position.z; // positivo si el auto está adelante del jugador

        // Activar solo si el jugador está frente al auto dentro del margen lateral y a distancia frontal
        if (deltaX <= margenLateral && deltaZ >= 0f && deltaZ <= distanciaFrontal)
        {
            FaseManager faseManager = FindObjectOfType<FaseManager>();
            if (faseManager != null && faseManager.fase1Activa)
            {
                faseManager.RegistrarProximidadPeligrosa();
                yaNotificado = true;
            }
        }
    }
}
